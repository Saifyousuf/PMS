using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace PMS
{
    internal static class CatalogPresentationData
    {
        public static void Save(int productId, string packSize, decimal percent, bool active)
        {
            if (productId <= 0 || percent < 0 || percent >= 100 || (active && percent <= 0))
                throw new ArgumentException("Check the product and discount percentage.");
            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    using (var command = new SqlCommand(@"
IF NOT EXISTS (SELECT 1 FROM dbo.mProduct WHERE pID=@id)
    THROW 50001, 'Product not found.', 1;
UPDATE dbo.CatalogPresentation SET PackSize=@size, DiscountPercent=@percent, OfferActive=@active WHERE ProductId=@id;
IF @@ROWCOUNT=0
    INSERT dbo.CatalogPresentation (ProductId,PackSize,DiscountPercent,OfferActive) VALUES (@id,@size,@percent,@active);", connection, transaction))
                    {
                        command.Parameters.Add("@id", SqlDbType.Int).Value = productId;
                        command.Parameters.Add("@size", SqlDbType.NVarChar, 50).Value = String.IsNullOrWhiteSpace(packSize) ? (object)DBNull.Value : packSize.Trim();
                        var amount = command.Parameters.Add("@percent", SqlDbType.Decimal);
                        amount.Precision = 5; amount.Scale = 2;
                        amount.Value = percent > 0 ? (object)percent : DBNull.Value;
                        command.Parameters.Add("@active", SqlDbType.Bit).Value = active;
                        command.ExecuteNonQuery();
                    }
                    transaction.Commit();
                }
            }
        }

        public static DataTable Read(int id)
        {
            using (var connection = new SqlConnection(Database.ConnectionString))
            using (var command = new SqlCommand("SELECT PackSize,DiscountPercent,OfferActive FROM dbo.CatalogPresentation WHERE ProductId=@id", connection))
            using (var adapter = new SqlDataAdapter(command))
            {
                command.Parameters.Add("@id", SqlDbType.Int).Value = id;
                var table = new DataTable(); adapter.Fill(table); return table;
            }
        }
    }
}
