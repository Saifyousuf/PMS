using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PMS
{
    public partial class manageProduct : ModernForm
    {
        public manageProduct()
        {
            InitializeComponent();
            if (!AccessControl.GuardAdminForm(this)) return;
            ConfigureDataGridView();
            showProducts();
            Button printCatalogButton = new Button
            {
                Text = "Print product catalog",
                Size = new Size(190, 42),
                Location = new Point(ClientSize.Width - 220, 104),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            printCatalogButton.Click += delegate
            {
                DataTable table = productList.DataSource as DataTable;
                ReportPrinter.PreviewTable(this, "Product catalog", "Administrator inventory list", table);
            };
            Controls.Add(printCatalogButton);
            printCatalogButton.BringToFront();
            var presentationButton = new Button
            {
                Text = "Pack size & offer", UseMnemonic = false, Size = new Size(175, 42),
                Location = new Point(ClientSize.Width - 410, 104), Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            presentationButton.Click += delegate
            {
                var row = productList.CurrentRow;
                if (row == null || row.IsNewRow || row.Cells[0].Value == null)
                { MessageBox.Show(this, "Select a product in the table first."); return; }
                int selectedId = Convert.ToInt32(row.Cells[0].Value);
                using (var editor = new ProductPresentationEditor(selectedId, Convert.ToString(row.Cells[1].Value)))
                    editor.ShowDialog(this);
            };
            Controls.Add(presentationButton);
            presentationButton.BringToFront();
        }

        private void label26_Click(object sender, EventArgs e)
        {
            Home.ReturnToPrevious(this);
        }

        private void homeBtn_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            Home.stack.Push(this);
            this.Hide();
            home.ShowDialog();
        }

        private void rewuestOrderBtn_Click(object sender, EventArgs e)
        {
            requestOrder ro = new requestOrder();
            Home.stack.Push(this);
            this.Hide();
            ro.ShowDialog();
        }

        private void offersBtn_Click(object sender, EventArgs e)
        {
            offer offer = new offer();
            Home.stack.Push(this);
            this.Hide();
            offer.ShowDialog();
        }

        private void locationBtn_Click(object sender, EventArgs e)
        {
            location location = new location();
            Home.stack.Push(this);
            this.Hide();
            location.ShowDialog();
        }


        private void contactsBtn_Click(object sender, EventArgs e)
        {
            Contacts contacts = new Contacts();
            Home.stack.Push(this);
            this.Hide();
            contacts.ShowDialog();
        }

        private void cartBtn_Click(object sender, EventArgs e)
        {
            Cart cart = new Cart();
            Home.stack.Push(this);
            this.Hide();
            cart.ShowDialog();
        }
        private void button11_Click(object sender, EventArgs e)
        {
            adminDashboard adminDashboard = new adminDashboard();
            Home.stack.Push(this);
            this.Hide();
            adminDashboard.ShowDialog();
        }

        private void button16_Click(object sender, EventArgs e)
        {
            Employee employee = new Employee();
            Home.stack.Push(this);
            this.Hide();
            employee.ShowDialog();
        }

        private void button14_Click(object sender, EventArgs e)
        {
            Department department = new Department();
            Home.stack.Push(this);
            this.Hide();
            department.ShowDialog();
        }

        private void button15_Click(object sender, EventArgs e)
        {
            salary salary = new salary();
            Home.stack.Push(this);
            this.Hide();
            salary.ShowDialog();
        }

        private void ConfigureDataGridView()
        {
            BusinessGridStyle.Apply(productList);
            txtproductId.ReadOnly = true;
            txtproductId.TabStop = false;
            txtproductId.Text = "Auto-generated";
        }


        int key = 0;
        private void productList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= productList.Rows.Count)
                return;

            DataGridViewRow row = productList.Rows[e.RowIndex];
            if (row.IsNewRow || row.Cells[0].Value == null || row.Cells[0].Value == DBNull.Value)
                return;

            key = Convert.ToInt32(row.Cells[0].Value);
            txtproductId.Text = key.ToString(CultureInfo.InvariantCulture);
            txtProductName.Text = Convert.ToString(row.Cells[1].Value);
            txtProductPrice.Text = Convert.ToDecimal(row.Cells[2].Value).ToString("0.00", CultureInfo.CurrentCulture);
        }
        public void ClearFields()
        {
            key = 0;
            txtproductId.Text = "Auto-generated";
            txtProductName.Text = "";
            txtProductPrice.Text = "";
        }
        private void addBtn_Click(object sender, EventArgs e)
        {
            try
            {
                string productName = txtProductName.Text.Trim();
                decimal productPrice;
                if (productName.Length == 0 || productName.Length > 50 ||
                    !decimal.TryParse(txtProductPrice.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out productPrice) || productPrice < 0)
                {
                    MessageBox.Show("Enter a product name (up to 50 characters) and a valid non-negative price.", "Check product details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int productId;
                using (SqlConnection connection = new SqlConnection(Database.ConnectionString))
                {
                    connection.Open();
                    using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                    {
                        using (SqlCommand nextId = new SqlCommand("SELECT ISNULL(MAX(pID), 0) + 1 FROM dbo.mProduct WITH (UPDLOCK, HOLDLOCK)", connection, transaction))
                            productId = Convert.ToInt32(nextId.ExecuteScalar());

                        using (SqlCommand insert = new SqlCommand("INSERT INTO dbo.mProduct (pID, pName, Price) VALUES (@id, @name, @price)", connection, transaction))
                        {
                            insert.Parameters.Add("@id", SqlDbType.Int).Value = productId;
                            insert.Parameters.Add("@name", SqlDbType.VarChar, 50).Value = productName;
                            insert.Parameters.Add("@price", SqlDbType.Float).Value = productPrice;
                            insert.ExecuteNonQuery();
                        }
                        transaction.Commit();
                    }
                }

                showProducts();
                MessageBox.Show("Product added to the administrator catalog with ID " + productId + ".", "Product added", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
            }
            catch (Exception)
            {
                MessageBox.Show("Could not add the product. Check the database connection and product table, then try again.", "Product not added", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void showProducts()
        {
            using (SqlConnection connection = new SqlConnection(Database.ConnectionString))
            using (SqlDataAdapter adapter = new SqlDataAdapter("SELECT pID AS [Product ID], pName AS [Product name], Price AS [Price (BDT)] FROM dbo.mProduct ORDER BY pID", connection))
            {
                DataTable products = new DataTable();
                adapter.Fill(products);
                productList.DataSource = products;
            }
        }

        private bool TryGetProductDetails(out string productName, out decimal productPrice)
        {
            productName = txtProductName.Text.Trim();
            productPrice = 0;
            if (key <= 0 || productName.Length == 0 || productName.Length > 50 ||
                !decimal.TryParse(txtProductPrice.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out productPrice) || productPrice < 0)
            {
                MessageBox.Show("Select a product, then enter a name (up to 50 characters) and a valid non-negative price.", "Check product details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void updateBtn_Click(object sender, EventArgs e)
        {
            string productName;
            decimal productPrice;
            if (!TryGetProductDetails(out productName, out productPrice))
                return;

            try
            {
                using (SqlConnection connection = new SqlConnection(Database.ConnectionString))
                {
                    connection.Open();
                    using (SqlCommand update = new SqlCommand("UPDATE dbo.mProduct SET pName=@name, Price=@price WHERE pID=@id", connection))
                    {
                        update.Parameters.Add("@id", SqlDbType.Int).Value = key;
                        update.Parameters.Add("@name", SqlDbType.VarChar, 50).Value = productName;
                        update.Parameters.Add("@price", SqlDbType.Float).Value = productPrice;
                        if (update.ExecuteNonQuery() == 0)
                            throw new InvalidOperationException("The selected product no longer exists.");
                    }
                }
                showProducts();
                MessageBox.Show("Product details updated.", "Product updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
            }
            catch (Exception)
            {
                MessageBox.Show("Could not update the product. Check the database connection and try again.", "Product not updated", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void deleteBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (key <= 0)
                {
                    MessageBox.Show("Select a product from the catalog first.", "No product selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                DialogResult confirm = MessageBox.Show("Remove this product and its pack-size and offer settings from the catalog?", "Remove product", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm != DialogResult.Yes)
                    return;

                using (SqlConnection connection = new SqlConnection(Database.ConnectionString))
                {
                    connection.Open();
                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        using (SqlCommand delete = new SqlCommand(@"DELETE FROM dbo.CatalogPresentation WHERE ProductId=@id;
                            DELETE FROM dbo.mProduct WHERE pID=@id; SELECT @@ROWCOUNT;", connection, transaction))
                        {
                            delete.Parameters.Add("@id", SqlDbType.Int).Value = key;
                            if (Convert.ToInt32(delete.ExecuteScalar()) != 1)
                                throw new InvalidOperationException("The selected product is missing or duplicated.");
                        }
                        transaction.Commit();
                    }
                }
                showProducts();
                MessageBox.Show("Product removed from the administrator catalog.", "Product removed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
            }
            catch (Exception)
            {
                MessageBox.Show("Could not remove the product. Check the database connection and try again.", "Product not removed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
