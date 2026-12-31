using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace PMS
{
    internal sealed class CheckoutRepository : ICheckoutRepository
    {
        public CheckoutReceipt PlaceOrder(string username)
        {
            var items = new DataTable();
            using (var connection = new SqlConnection(Database.ConnectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    using (var select = new SqlCommand("SELECT pName AS [Product], CAST(price AS decimal(12,2)) AS [Unit price (BDT)] FROM dbo.ProductTable WHERE username=@username AND pStatus=N'Cart' ORDER BY pName", connection, transaction))
                    {
                        select.Parameters.Add("@username", SqlDbType.VarChar, 50).Value = username;
                        using (var reader = select.ExecuteReader()) items.Load(reader);
                    }
                    if (items.Rows.Count == 0)
                    {
                        transaction.Rollback();
                        return null;
                    }
                    var orderItems = new List<OrderItem>();
                    foreach (DataRow row in items.Rows)
                        orderItems.Add(new OrderItem(Convert.ToString(row["Product"]), Convert.ToDecimal(row["Unit price (BDT)"])));
                    var summary = new OrderSummary(orderItems);
                    InventoryData.DecrementForOrder(items, connection, transaction);
                    using (var update = new SqlCommand("UPDATE dbo.ProductTable SET pStatus=@status WHERE username=@username AND pStatus=N'Cart'", connection, transaction))
                    {
                        update.Parameters.Add("@status", SqlDbType.VarChar, 50).Value = "Order placed";
                        update.Parameters.Add("@username", SqlDbType.VarChar, 50).Value = username;
                        if (update.ExecuteNonQuery() < 1)
                        {
                            transaction.Rollback();
                            return null;
                        }
                    }
                    transaction.Commit();
                    return new CheckoutReceipt(items, summary.Total);
                }
            }
        }
    }
}
