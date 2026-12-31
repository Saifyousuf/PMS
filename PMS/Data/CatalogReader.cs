using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace PMS
{
    internal static class CatalogReader
    {
        public static List<CatalogProduct> Load()
        {
            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.Open();
                const string sql = @"SELECT p.pID,p.pName,CAST(p.Price AS decimal(12,2)),p.CatalogCategory,p.ImageKey,
                    d.PackSize,CASE WHEN d.OfferActive=1 THEN d.DiscountPercent ELSE NULL END
                    FROM dbo.mProduct p LEFT JOIN dbo.CatalogPresentation d ON d.ProductId=p.pID
                    WHERE p.pName IS NOT NULL AND p.Price IS NOT NULL AND p.pID IS NOT NULL
                    ORDER BY CASE WHEN p.ImageKey IS NULL THEN 1 ELSE 0 END,p.pName";
                try { return Read(connection, sql); }
                catch (SqlException ex)
                {
                    if (ex.Number != 208) throw;
                    return Read(connection, @"SELECT pID,pName,CAST(Price AS decimal(12,2)),CatalogCategory,ImageKey,
                        CAST(NULL AS nvarchar(50)),CAST(NULL AS decimal(5,2)) FROM dbo.mProduct
                        WHERE pName IS NOT NULL AND Price IS NOT NULL AND pID IS NOT NULL ORDER BY pName");
                }
            }
        }

        private static List<CatalogProduct> Read(SqlConnection connection, string sql)
        {
            var products = new List<CatalogProduct>();
            using (var command = new SqlCommand(sql, connection))
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                    products.Add(new CatalogProduct
                    {
                        Id = Convert.ToInt32(reader[0]), Name = Convert.ToString(reader[1]), Price = Convert.ToDecimal(reader[2]),
                        Category = reader[3] == DBNull.Value ? "General products" : Convert.ToString(reader[3]),
                        ImageKey = reader[4] == DBNull.Value ? null : Convert.ToString(reader[4]),
                        PackSize = reader[5] == DBNull.Value ? null : Convert.ToString(reader[5]),
                        Discount = reader[6] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(reader[6])
                    });
            }
            return products;
        }
    }
}
