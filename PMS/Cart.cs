using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Xml.Linq;
using System.Text.RegularExpressions;

namespace PMS
{
    public partial class Cart : ModernForm
    {
        //FUnctions from Functions class where I define the database
        Functions con;
        private string selectedProductId;
        public Cart()
        {
            InitializeComponent();
            ConfigureDataGridView();
            deleteBtn.Text = "Remove one unit";
            con = new Functions();
            showData();
        }

        string currentUsername = sessionManager.Username;
        private void ConfigureDataGridView()
        {
            BusinessGridStyle.Apply(cartList);
        }
        private void showData()
        {
            string Query = "SELECT MIN(pID) AS pID, pName AS [Product], CAST(price AS decimal(12,2)) AS [Unit price (BDT)], COUNT(*) AS [Qty], CAST(price AS decimal(12,2))*COUNT(*) AS [Subtotal (BDT)] FROM dbo.ProductTable WHERE username = @username AND pStatus = N'Cart' GROUP BY pName,price ORDER BY pName";
            var parameters = new Dictionary<string, object>
            {
                {"@username", currentUsername }
            };
            cartList.DataSource = con.GetData(Query, parameters);
        }
        private void cartList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < cartList.Rows.Count)
            {
                var selectedRow = cartList.Rows[e.RowIndex];
                if (!selectedRow.IsNewRow && selectedRow.Cells["pID"].Value != null)
                    selectedProductId = Convert.ToString(selectedRow.Cells["pID"].Value);
            }
        }

        private void SumPrices()
        {
            decimal sum = 0;
            foreach (DataGridViewRow row in cartList.Rows)
            {
                if (row.IsNewRow) continue;
                object subtotal = row.Cells["Subtotal (BDT)"].Value;
                if (subtotal == null || subtotal == DBNull.Value) continue;
                sum += Convert.ToDecimal(subtotal);
            }
            MessageBox.Show("Cart total: BDT " + sum.ToString("0.00"), "Cart total", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void deleteBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (String.IsNullOrWhiteSpace(selectedProductId))
                {
                    MessageBox.Show("No item selected for deletion.", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string Query = "DELETE FROM dbo.ProductTable WHERE pID = @pID AND username = @username AND pStatus = N'Cart'";
                var parameters = new Dictionary<string, object>
                {
                    { "@pID", selectedProductId },
                    { "@username", currentUsername }
                };

                if (con.setData(Query, parameters) != 1)
                    throw new InvalidOperationException("The selected unit could not be removed.");
                showData();
                MessageBox.Show("One unit removed from the cart.", "Cart updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                selectedProductId = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void label26_Click(object sender, EventArgs e)
        {
            Home.ReturnToPrevious(this);
        }

        private void orderBtn_Click(object sender, EventArgs e)
        {
            if (cartList.Rows.Cast<DataGridViewRow>().All(row => row.IsNewRow))
            {
                MessageBox.Show("Your cart is empty.", "Cart", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            SumPrices();
            payment payment = new payment();
            this.Hide();
            payment.ShowDialog();
        }

        private void categoriesBtn_Click(object sender, EventArgs e)
        {
            ddMenu.Visible = !ddMenu.Visible;   
        }

        private void button15_Click(object sender, EventArgs e)
        {
            prescriptionMedicine pm = new prescriptionMedicine();
            Home.stack.Push(this);
            this.Hide();
            pm.ShowDialog();
        }

        private void button14_Click(object sender, EventArgs e)
        {
            surgicalProduct sp = new surgicalProduct();
            Home.stack.Push(this);
            this.Hide();
            sp.ShowDialog();
        }

        private void button13_Click(object sender, EventArgs e)
        {
            otcMedicine om = new otcMedicine();
            Home.stack.Push(this);
            this.Hide();
            om.ShowDialog();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            babyCare bc = new babyCare();
            Home.stack.Push(this);
            this.Hide();
            bc.ShowDialog();
        }

    }
}
