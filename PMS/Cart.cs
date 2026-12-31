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
        private string selectedProductId;
        private int loadVersion;
        public Cart()
        {
            InitializeComponent();
            ConfigureDataGridView();
            deleteBtn.Text = "Remove one unit";
            cartList.SelectionChanged += delegate { UpdateSelection(); };
            Shown += delegate { showData(); };
        }

        string currentUsername = sessionManager.Username;
        private void ConfigureDataGridView()
        {
            BusinessGridStyle.Apply(cartList);
        }
        private async void showData()
        {
            int version = ++loadVersion;
            string username = currentUsername;
            orderBtn.Enabled = false;
            deleteBtn.Enabled = false;
            try
            {
                DataTable items = await Task.Run(() => CartRepository.Load(username));
                if (IsDisposed || version != loadVersion) return;
                cartList.DataSource = items;
                orderBtn.Enabled = items.Rows.Count > 0;
                deleteBtn.Enabled = items.Rows.Count > 0;
            }
            catch (Exception)
            {
                if (!IsDisposed && version == loadVersion)
                    MessageBox.Show(this, "The cart could not be loaded. Reopen it and try again.", "Cart unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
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

        private void UpdateSelection()
        {
            selectedProductId = null;
            if (cartList.CurrentRow != null && !cartList.CurrentRow.IsNewRow && cartList.CurrentRow.Cells["pID"].Value != null)
                selectedProductId = Convert.ToString(cartList.CurrentRow.Cells["pID"].Value);
        }

        private bool SumPrices()
        {
            try
            {
                var lines = new List<OrderItem>();
                foreach (DataGridViewRow row in cartList.Rows)
                {
                    if (row.IsNewRow) continue;
                    lines.Add(new OrderItem(Convert.ToString(row.Cells["Product"].Value),
                        Convert.ToDecimal(row.Cells["Unit price (BDT)"].Value), Convert.ToInt32(row.Cells["Qty"].Value)));
                }
                var summary = new OrderSummary(lines);
                MessageBox.Show("Cart total: BDT " + summary.Total.ToString("0.00"), "Cart total", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return true;
            }
            catch (Exception)
            {
                MessageBox.Show("Cart totals could not be calculated. Refresh the cart and try again.", "Cart unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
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

                if (CartRepository.RemoveOne(selectedProductId, currentUsername) != 1)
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
            if (!SumPrices()) return;
            using (payment checkout = new payment())
            {
                Hide();
                try { checkout.ShowDialog(); }
                finally
                {
                    if (!IsDisposed)
                    {
                        showData();
                        Show();
                    }
                }
            }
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
