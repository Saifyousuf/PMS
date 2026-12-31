using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace PMS
{
    internal static class CartRepository
    {
        public static DataTable Load(string username)
        {
            const string query = "SELECT MIN(pID) AS pID, pName AS [Product], CAST(price AS decimal(12,2)) AS [Unit price (BDT)], COUNT(*) AS [Qty], CAST(price AS decimal(12,2))*COUNT(*) AS [Subtotal (BDT)] FROM dbo.ProductTable WHERE username = @username AND pStatus = N'Cart' GROUP BY pName,price ORDER BY pName";
            return new Functions().GetData(query, new Dictionary<string, object> { { "@username", username } });
        }

        public static int RemoveOne(string itemId, string username)
        {
            const string query = "DELETE FROM dbo.ProductTable WHERE pID = @pID AND username = @username AND pStatus = N'Cart'";
            return new Functions().setData(query, new Dictionary<string, object>
            {
                { "@pID", itemId },
                { "@username", username }
            });
        }

        // False means the catalog price changed and the view should refresh.
        public static bool Add(CatalogProduct product, int quantity, string username)
        {
            if (product == null) throw new ArgumentNullException("product");
            if (quantity < 1 || quantity > 99) throw new ArgumentOutOfRangeException("quantity");
            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    decimal currentPrice;
                    using (var read = new SqlCommand(@"SELECT CAST(p.Price AS decimal(12,2)),
                        CASE WHEN d.OfferActive=1 THEN d.DiscountPercent ELSE NULL END
                        FROM dbo.mProduct p LEFT JOIN dbo.CatalogPresentation d ON d.ProductId=p.pID WHERE p.pID=@id", connection, transaction))
                    {
                        read.Parameters.Add("@id", SqlDbType.Int).Value = product.Id;
                        using (var reader = read.ExecuteReader())
                        {
                            if (!reader.Read()) throw new InvalidOperationException("Product no longer exists.");
                            currentPrice = OfferPricing.Calculate(Convert.ToDecimal(reader[0]), reader[1] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(reader[1]));
                            if (reader.Read()) throw new InvalidOperationException("Product ID is duplicated.");
                        }
                    }
                    if (currentPrice != product.SalePrice)
                    {
                        transaction.Rollback();
                        return false;
                    }
                    using (var command = new SqlCommand("INSERT INTO dbo.ProductTable (pID,pName,price,pStatus,username) VALUES (@id,@name,@price,N'Cart',@username)", connection, transaction))
                    {
                        command.Parameters.Add("@id", SqlDbType.VarChar, 50);
                        command.Parameters.Add("@name", SqlDbType.VarChar, 50).Value = product.Name;
                        command.Parameters.Add("@price", SqlDbType.Float).Value = (double)currentPrice;
                        command.Parameters.Add("@username", SqlDbType.VarChar, 50).Value = username;
                        for (int i = 0; i < quantity; i++)
                        {
                            command.Parameters["@id"].Value = "SINDROM-" + Guid.NewGuid().ToString("N");
                            command.ExecuteNonQuery();
                        }
                    }
                    transaction.Commit();
                    return true;
                }
            }
        }
    }
}
