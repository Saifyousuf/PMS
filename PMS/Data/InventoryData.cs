using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace PMS
{
    internal static class InventoryData
    {
        public static List<StockItem> Load()
        {
            var items = new List<StockItem>();
            using (var connection = new SqlConnection(Database.ConnectionString))
            using (var command = new SqlCommand("SELECT pID, pName, StockQuantity, ReorderLevel FROM dbo.mProduct WHERE pID IS NOT NULL ORDER BY pName", connection))
            {
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                        items.Add(new StockItem
                        {
                            Id = Convert.ToInt32(reader[0]),
                            Name = reader[1] == DBNull.Value ? "Unnamed product" : Convert.ToString(reader[1]),
                            Quantity = reader[2] == DBNull.Value ? (int?)null : Convert.ToInt32(reader[2]),
                            ReorderLevel = Convert.ToInt32(reader[3])
                        });
                }
            }
            return items;
        }

        public static void Save(int id, int quantity, int reorderLevel)
        {
            if (quantity < 0) throw new ArgumentOutOfRangeException("quantity");
            if (reorderLevel < 0) throw new ArgumentOutOfRangeException("reorderLevel");
            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                using (var command = new SqlCommand("UPDATE dbo.mProduct SET StockQuantity=@quantity, ReorderLevel=@level WHERE pID=@id", connection, transaction))
                {
                    command.Parameters.Add("@quantity", SqlDbType.Int).Value = quantity;
                    command.Parameters.Add("@level", SqlDbType.Int).Value = reorderLevel;
                    command.Parameters.Add("@id", SqlDbType.Int).Value = id;
                    if (command.ExecuteNonQuery() != 1)
                        throw new InvalidOperationException("The product ID is missing or duplicated.");
                    transaction.Commit();
                }
            }
        }

        public static void DecrementForOrder(DataTable order, SqlConnection connection, SqlTransaction transaction)
        {
            var counts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (DataRow row in order.Rows)
            {
                string name = Convert.ToString(row["Product"]);
                if (String.IsNullOrWhiteSpace(name))
                    throw new InvalidOperationException("A cart item has no product name. Remove it and try again.");
                int count;
                counts.TryGetValue(name, out count);
                counts[name] = count + 1;
            }

            foreach (var entry in counts)
            {
                int? id = null;
                int? quantity = null;
                using (var select = new SqlCommand("SELECT pID, StockQuantity FROM dbo.mProduct WITH (UPDLOCK, HOLDLOCK) WHERE pName=@name", connection, transaction))
                {
                    select.Parameters.Add("@name", SqlDbType.VarChar, 50).Value = entry.Key;
                    using (var reader = select.ExecuteReader())
                    {
                        if (!reader.Read())
                            throw new InvalidOperationException("A cart product is no longer in the catalog. Remove it and try again.");
                        if (reader[0] != DBNull.Value) id = Convert.ToInt32(reader[0]);
                        if (reader[1] != DBNull.Value) quantity = Convert.ToInt32(reader[1]);
                        if (reader.Read())
                            throw new InvalidOperationException("Multiple catalog products match " + entry.Key + ". Ask an administrator to review the catalog.");
                    }
                }
                if (!id.HasValue || !quantity.HasValue)
                    throw new InvalidOperationException("Stock has not been set for " + entry.Key + ". Ask an administrator to enter its stock before ordering.");
                var stock = new StockItem { Id = id.Value, Name = entry.Key, Quantity = quantity };
                if (!stock.CanFulfill(entry.Value))
                    throw new InvalidOperationException("Not enough stock for " + entry.Key + ". Update your cart and try again.");
                using (var update = new SqlCommand("UPDATE dbo.mProduct SET StockQuantity=StockQuantity-@count WHERE pID=@id", connection, transaction))
                {
                    update.Parameters.Add("@count", SqlDbType.Int).Value = entry.Value;
                    update.Parameters.Add("@id", SqlDbType.Int).Value = id.Value;
                    if (update.ExecuteNonQuery() != 1)
                        throw new InvalidOperationException("The catalog product could not be updated.");
                }
            }
        }

        public static string ErrorMessage(Exception error)
        {
            var sql = error as SqlException;
            if (sql != null && sql.Number == 207)
                return "Run Database/Migration_20261208_ProductStock.sql on the project database first.";
            return "Stock data could not be loaded or saved. Check the database connection and try again.";
        }
    }

}
