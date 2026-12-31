using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace PMS
{
    public partial class payment : ModernForm
    {
        Functions con;
        private Button printReceiptButton;
        private Button demoOrderButton;
        private DataTable lastOrderItems;
        private string lastOrderReference;
        private decimal lastOrderTotal;
        private bool orderInProgress;
        private readonly ICheckoutRepository checkoutRepository;
        public payment() : this(new CheckoutRepository()) { }

        internal payment(ICheckoutRepository checkoutRepository)
        {
            if (checkoutRepository == null) throw new ArgumentNullException("checkoutRepository");
            this.checkoutRepository = checkoutRepository;
            InitializeComponent();
            FormClosing += delegate(object sender, FormClosingEventArgs e) { if (orderInProgress) e.Cancel = true; };
            con = new Functions();
            panelCard.Visible = false;
            mobileBankingPanel.Visible = false;

            Label paymentNotice = new Label();
            paymentNotice.AutoSize = false;
            paymentNotice.TextAlign = ContentAlignment.MiddleCenter;
            paymentNotice.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold);
            paymentNotice.ForeColor = Color.DarkSlateGray;
            paymentNotice.Text = "Demo checkout only. Payment gateways are not connected; do not enter real payment details.";
            paymentNotice.Location = new Point(420, 380);
            paymentNotice.Size = new Size(1080, 60);
            Controls.Add(paymentNotice);
            paymentNotice.BringToFront();

            demoOrderButton = new System.Windows.Forms.Button();
            demoOrderButton.Text = "Place demo order";
            demoOrderButton.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            demoOrderButton.Size = new Size(230, 56);
            demoOrderButton.Location = new Point(845, 465);
            demoOrderButton.Click += (sender, args) => PlaceOrder();
            Controls.Add(demoOrderButton);
            demoOrderButton.BringToFront();

            printReceiptButton = new System.Windows.Forms.Button
            {
                Text = "Print demo receipt",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Size = new Size(230, 48),
                Location = new Point(845, 530),
                Visible = false
            };
            printReceiptButton.Click += delegate
            {
                if (lastOrderItems != null)
                    ReportPrinter.PreviewTable(this, "Purchase receipt", "" + lastOrderReference + "  |  DEMO ORDER — PAYMENT NOT PROCESSED", lastOrderItems, "Unit price (BDT)");
            };
            Controls.Add(printReceiptButton);
            printReceiptButton.BringToFront();
        }

        private void cartBtn_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void bkashBtn_Click(object sender, EventArgs e)
        {
            ShowDemoPaymentNotice();
        }

        private void nagadBtn_Click(object sender, EventArgs e)
        {
            ShowDemoPaymentNotice();
        }

        private void rocketBtn_Click(object sender, EventArgs e)
        {
            ShowDemoPaymentNotice();
        }

        private void cardBtn_Click(object sender, EventArgs e)
        {
            ShowDemoPaymentNotice();
        }

        private static void ShowDemoPaymentNotice()
        {
            MessageBox.Show("Real card and mobile payments are not connected. Use the demo order button without entering payment credentials.", "Demo checkout", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void backBtn_Click(object sender, EventArgs e)
        {
            Close();
        }
        private void cardMakePaymentbtn_Click(object sender, EventArgs e)
        {
            try
            {
                PlaceOrder();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void mobileBankingBtn_Click(object sender, EventArgs e)
        {
            try
            {
                PlaceOrder();
            }
            catch (Exception ex) 
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void PlaceOrder()
        {
            if (orderInProgress) return;
            orderInProgress = true;
            demoOrderButton.Enabled = false;
            demoOrderButton.Text = "Placing order...";
            try
            {
                await PlaceOrderCore();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(this, ex.Message, "Order not placed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception)
            {
                MessageBox.Show(this, "The order could not be confirmed. Check your order history before trying again.", "Order unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                orderInProgress = false;
                if (!IsDisposed && lastOrderItems == null)
                {
                    demoOrderButton.Text = "Place demo order";
                    demoOrderButton.Enabled = true;
                }
            }
        }

        private async Task PlaceOrderCore()
        {
            if (!sessionManager.IsCustomer || String.IsNullOrWhiteSpace(sessionManager.Username))
            {
                MessageBox.Show("Please sign in before placing an order.", "Sign-in required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string username = sessionManager.Username;
            CheckoutReceipt receipt = await Task.Run(() => checkoutRepository.PlaceOrder(username));
            if (IsDisposed) return;
            if (receipt == null)
            {
                MessageBox.Show("Your cart is empty or the order could not be saved.", "Order not placed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            lastOrderItems = receipt.Items;
            lastOrderTotal = receipt.Total;
            lastOrderReference = "Demo receipt " + DateTime.Now.ToString("yyyyMMdd-HHmmss");
            demoOrderButton.Enabled = false;
            demoOrderButton.Text = "Order placed";
            printReceiptButton.Visible = true;
            MessageBox.Show("Order placed. Total: BDT " + lastOrderTotal.ToString("0.00") + ". This demo does not process real payments.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
