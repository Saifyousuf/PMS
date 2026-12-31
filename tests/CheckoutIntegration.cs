using System;
using System.Data.SqlClient;

namespace PMS
{
    // The runner substitutes only the two table names in temporary source copies.
    internal static class Database
    {
        public static string ConnectionString { get; set; }
    }

    internal static class CheckoutIntegration
    {
        private static int checks;

        private static void Check(bool condition, string message)
        {
            if (!condition) throw new Exception(message);
            checks++;
        }

        private static void Execute(SqlConnection connection, string sql)
        {
            using (var command = new SqlCommand(sql, connection)) command.ExecuteNonQuery();
        }

        private static object Scalar(SqlConnection connection, string sql)
        {
            using (var command = new SqlCommand(sql, connection)) return command.ExecuteScalar();
        }

        private static void ExpectFailure(CheckoutRepository repository, string user)
        {
            try { repository.PlaceOrder(user); }
            catch (InvalidOperationException) { checks++; return; }
            throw new Exception("Expected checkout to reject invalid stock.");
        }

        public static int Main(string[] args)
        {
            Database.ConnectionString = "Server=localhost\\SQLEXPRESS;Initial Catalog=tempdb;Integrated Security=True;Pooling=False;Connect Timeout=5";
            string products = args[0], cart = args[1];
            try
            {
                using (var owner = new SqlConnection(Database.ConnectionString))
                {
                    owner.Open();
                    Execute(owner, "CREATE TABLE " + products + " (pID int NOT NULL, pName varchar(50), StockQuantity int NULL, ReorderLevel int NOT NULL)");
                    Execute(owner, "CREATE TABLE " + cart + " (pID varchar(50), pName varchar(50), price decimal(12,2), pStatus varchar(50), username varchar(50))");
                    var repository = new CheckoutRepository();
                    Check(repository.PlaceOrder("empty") == null, "Empty cart should not create an order.");
                    Execute(owner, "INSERT " + products + " VALUES (1,'A',5,2),(2,'Z',NULL,2)");
                    Execute(owner, "INSERT " + cart + " VALUES ('1','A',12.50,'Cart','test'),('2','A',12.50,'Cart','test'),('3','A',12.50,'Cart','other')");
                    CheckoutReceipt receipt = repository.PlaceOrder("test");
                    Check(receipt != null && receipt.Total == 25m && receipt.Items.Rows.Count == 2, "Receipt total or lines incorrect.");
                    Check(Convert.ToInt32(Scalar(owner, "SELECT StockQuantity FROM " + products + " WHERE pID=1")) == 3, "Stock did not decrease by two.");
                    Check(Convert.ToInt32(Scalar(owner, "SELECT COUNT(*) FROM " + cart + " WHERE username='test' AND pStatus='Order placed'")) == 2, "Placed rows incorrect.");
                    Check(Convert.ToInt32(Scalar(owner, "SELECT COUNT(*) FROM " + cart + " WHERE username='other' AND pStatus='Cart'")) == 1, "Another cart changed.");
                    Check(repository.PlaceOrder("test") == null, "Repeated checkout should find an empty cart.");
                    Execute(owner, "INSERT " + cart + " VALUES ('4','A',12.50,'Cart','short'),('5','A',12.50,'Cart','short'),('6','A',12.50,'Cart','short'),('7','A',12.50,'Cart','short')");
                    ExpectFailure(repository, "short");
                    Check(Convert.ToInt32(Scalar(owner, "SELECT StockQuantity FROM " + products + " WHERE pID=1")) == 3, "Insufficient stock changed inventory.");
                    Execute(owner, "INSERT " + cart + " VALUES ('8','A',12.50,'Cart','mixed'),('9','Z',1,'Cart','mixed')");
                    ExpectFailure(repository, "mixed");
                    Check(Convert.ToInt32(Scalar(owner, "SELECT StockQuantity FROM " + products + " WHERE pID=1")) == 3, "Failed order did not roll back stock.");
                    Check(Convert.ToInt32(Scalar(owner, "SELECT COUNT(*) FROM " + cart + " WHERE username='mixed' AND pStatus='Cart'")) == 2, "Failed order changed cart.");
                }
                Console.WriteLine(checks + " SQL checkout integration checks passed.");
                return 0;
            }
            catch (Exception error)
            {
                Console.Error.WriteLine(error.Message);
                return 1;
            }
        }
    }
}
