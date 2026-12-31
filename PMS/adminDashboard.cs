using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace PMS
{
    public partial class adminDashboard : ModernForm
    {
        private System.Windows.Forms.Button accountAccessButton;
        private Button overviewButton;
        private Button inventoryButton;
        private Panel workspaceHost;
        private AdminOverview overview;
        private AdminWorkspaceView modernWorkspace;
        private Button returnToWorkspace;

        public adminDashboard()
        {
            InitializeComponent();
            if (!AccessControl.GuardAdminForm(this)) return;
            ConfigureAdminMenu();
        }

        private string name;
        private string email;
        private string contactno;
        private string dateofbirth;
        private string gender;
        private string address;

        public adminDashboard(string name, string email, string contactno, string dateofbirth, string gender, string adress)
        {
            InitializeComponent();
            if (!AccessControl.GuardAdminForm(this)) return;
            ConfigureAdminMenu();
            this.name = name;
            this.email = email;
            this.contactno = contactno;
            this.dateofbirth = dateofbirth;
            this.gender = gender;
            this.address = adress;
        }

        private void ConfigureAdminMenu()
        {
            UpdatePassBtn.Click += UpdateAdminPassword_Click;
            accountAccessButton = new Button { Name = "accountAccessButton", Text = "User access", FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            accountAccessButton.Click += accountAccessButton_Click;
            panel5.Controls.Add(accountAccessButton);

            overviewButton = new Button { Text = "Overview", Cursor = Cursors.Hand };
            inventoryButton = new Button { Text = "Stock & analytics", UseMnemonic = false, Cursor = Cursors.Hand };
            overviewButton.Click += delegate { ShowOverview(); };
            inventoryButton.Click += delegate { OpenInventory(); };
            button9.Click += delegate { ShowProfile(); };
            label13.Click += delegate { OpenAdminPage(new Contacts()); };
            label15.Click += delegate { OpenAdminPage(new location()); };
            button12.Text = "Search catalog";
            button12.Click += delegate { OpenAdminPage(new ProductSearch()); };
            button10.Text = "Diabetic accessories";
            button10.Click += delegate { OpenAdminPage(new bloodGlucoseMetter()); };
            button2.Text = "Dental and oral care";
            button2.Click += delegate { OpenAdminPage(new toothPaste()); };
            button4.Text = "Personal care";
            button4.Click += delegate { OpenAdminPage(new NeocareToiletries()); };
            button6.Text = "Baby hair care";
            button6.Click += delegate { OpenAdminPage(new babyHair()); };
            panel5.Controls.Add(overviewButton);
            panel5.Controls.Add(inventoryButton);
            var reviewsButton = new Button { Text = "Review management", Cursor = Cursors.Hand };
            var profileButton = new Button { Text = "Store profile", Cursor = Cursors.Hand };
            reviewsButton.Click += delegate
            {
                using (var page = new ReviewManager()) page.ShowDialog(this);
            };
            profileButton.Click += delegate
            {
                using (var page = new StoreProfileEditor()) page.ShowDialog(this);
            };
            var inboxButton = new Button { Text = "Contact inbox", Cursor = Cursors.Hand };
            inboxButton.Click += delegate { using (var page = new ContactInbox()) page.ShowDialog(this); };
            Action refreshReviews = delegate
            {
                try
                {
                    int count = Convert.ToInt32(InformationData.Read("SELECT COUNT(*) AS Total FROM dbo.SiteReviews WHERE IsApproved=0").Rows[0][0]);
                    reviewsButton.Text = "Review management  (" + count + " pending)";
                }
                catch (Exception) { reviewsButton.Text = "Review management"; }
            };
            Shown += delegate { refreshReviews(); };
            reviewsButton.Click += delegate { refreshReviews(); };
            panel5.Controls.Add(inboxButton);
            panel5.Controls.Add(reviewsButton);
            panel5.Controls.Add(profileButton);
            label2.Text = "Admin workspace";
            button9.Text = "Profile";
            manageProductBtn.Text = "Manage products";
            manageEmpBtn.Text = "Manage employees";
            manageDeptBtn.Text = "Manage departments";
            button7.Text = "Manage payroll";
            button5.Text = "Change password";
            button8.Text = "Log out";
            panel5.Location = new Point(18, 223);
            panel5.Size = new Size(406, 655);
            panel2.Location = new Point(440, 735);
            panel14.Location = new Point(440, 223);
            panel2.Visible = false;
            panel4.Visible = false;

            Button[] menu = { overviewButton, inventoryButton, reviewsButton, profileButton, inboxButton, manageProductBtn, manageEmpBtn, manageDeptBtn, button7, accountAccessButton, button9, button5, button8 };
            for (int i = 0; i < menu.Length; i++)
            {
                menu[i].SetBounds(4, 4 + (i * 49), 394, 43);
                menu[i].Font = new Font("Segoe UI", 10.5f, FontStyle.Bold, GraphicsUnit.Point);
                menu[i].TextAlign = ContentAlignment.MiddleLeft;
                menu[i].Padding = new Padding(14, 0, 0, 0);
            }

            workspaceHost = new Panel
            {
                Location = new Point(440, 223), Size = new Size(1438, 790),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            Controls.Add(workspaceHost);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (workspaceHost == null) return;
            overview = new AdminOverview();
            overview.OpenInventory += delegate { OpenInventory(); };
            workspaceHost.Controls.Add(overview);
            ShowOverview();
            CreateModernWorkspace();
        }

        private void CreateModernWorkspace()
        {
            var actions = new System.Collections.Generic.Dictionary<string, Action>
            {
                { "Stock & analytics", delegate { OpenInventory(); } },
                { "Products", delegate { OpenAdminPage(new manageProduct()); } },
                { "Employees", delegate { OpenAdminPage(new Employee()); } },
                { "Departments", delegate { OpenAdminPage(new Department()); } },
                { "Payroll", delegate { OpenAdminPage(new salary()); } },
                { "Reviews", delegate { using (var page = new ReviewManager()) page.ShowDialog(this); } },
                { "Contact inbox", delegate { using (var page = new ContactInbox()) page.ShowDialog(this); } },
                { "Store profile", delegate { using (var page = new StoreProfileEditor()) page.ShowDialog(this); } }
            };
            returnToWorkspace = new Button
            {
                Text = "Modern workspace", Size = new Size(160, 36), Visible = false,
                Anchor = AnchorStyles.Top | AnchorStyles.Right, FlatStyle = FlatStyle.Flat,
                BackColor = AdminWorkspaceView.Accent, ForeColor = Color.White, Cursor = Cursors.Hand
            };
            returnToWorkspace.Location = new Point(ClientSize.Width - 180, 12);
            returnToWorkspace.Click += delegate
            {
                returnToWorkspace.Visible = false;
                modernWorkspace.Visible = true;
                modernWorkspace.BringToFront();
                modernWorkspace.RefreshSummary();
            };
            Controls.Add(returnToWorkspace);
            modernWorkspace = new AdminWorkspaceView(actions, delegate
            {
                modernWorkspace.Visible = false;
                ShowOverview();
                returnToWorkspace.Visible = true;
                returnToWorkspace.BringToFront();
            }, delegate { Home.ReturnToPrevious(this); });
            Controls.Add(modernWorkspace);
            modernWorkspace.BringToFront();
            WindowState = FormWindowState.Maximized;
            modernWorkspace.RefreshSummary();
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            if (modernWorkspace != null && modernWorkspace.Visible)
                modernWorkspace.RefreshSummary();
            else if (overview != null && workspaceHost != null && workspaceHost.Visible)
                overview.RefreshData();
        }

        private void ShowOverview()
        {
            if (workspaceHost == null || overview == null) return;
            panel2.Visible = false;
            panel4.Visible = false;
            panel14.Visible = false;
            workspaceHost.Visible = true;
            workspaceHost.BringToFront();
            overview.RefreshData();
            overviewButton.BackColor = StockUi.Blue;
            overviewButton.ForeColor = Color.White;
        }

        private void ShowProfile()
        {
            workspaceHost.Visible = false;
            panel14.Visible = false;
            panel4.Visible = true;
            panel2.Visible = true;
            panel4.BringToFront();
            panel2.BringToFront();
            overviewButton.BackColor = ModernTheme.Surface;
            overviewButton.ForeColor = ModernTheme.Ink;
        }

        private void OpenInventory()
        {
            using (var inventory = new AdminInventoryForm())
                inventory.ShowDialog(this);
            if (overview != null) overview.RefreshData();
        }

        private void OpenAdminPage(Form page)
        {
            ddMenu.Visible = false;
            Home.stack.Push(this);
            Hide();
            try
            {
                using (page) page.ShowDialog();
            }
            finally
            {
                if (Home.stack.Count > 0 && Home.stack.Peek() == this) Home.stack.Pop();
                if (!IsDisposed) Show();
            }
        }

        private void adminDashboard_Load(object sender, EventArgs e)
        {
            // Display all of the information according to database
            
            lblfullNameMain.Text = name;
            lbladminFullName.Text = name;
            lblPhoneNo.Text = contactno;
            lblphoneNumberMain.Text = contactno;
            lblEmailAdd.Text = email;
            lblemailMain.Text = email;
            lblGender.Text = gender;
            lblDoB.Text = dateofbirth;
            lblAdress.Text = address;
            txtUsername.Text = sessionManager.Username;
         }
        

        private void button5_Click(object sender, EventArgs e)
        {
            workspaceHost.Visible = false;
            panel2.Visible = false;
            panel4.Visible = false;
            panel14.Visible = true;
            panel14.BringToFront();
            overviewButton.BackColor = ModernTheme.Surface;
            overviewButton.ForeColor = ModernTheme.Ink;
        }

        private void label26_Click(object sender, EventArgs e)
        {
            Home.ReturnToPrevious(this);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            sessionManager.Clear();
            Home frm = new Home();
            this.Hide();
            frm.ShowDialog();
            this.Show();
        }
        private void button3_Click(object sender, EventArgs e)
        {
            Employee employee = new Employee();
            Home.stack.Push(this);
            this.Hide();
            employee.ShowDialog();
            this.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Department dpt = new Department();
            Home.stack.Push(this);
            this.Hide();
            dpt.ShowDialog();
            this.Show();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            salary sal = new salary();
            Home.stack.Push(this);
            this.Hide();
            sal.ShowDialog();
            this.Show();
        }

        private void label18_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            Home.stack.Push(this);
            this.Hide();
            home.ShowDialog();
            this.Show();
        }

        private void label17_Click(object sender, EventArgs e)
        {
            requestOrder ro = new requestOrder();
            Home.stack.Push(this);
            this.Hide();
            ro.ShowDialog();
        }

        private void label16_Click(object sender, EventArgs e)
        {
            offer of = new offer();
            Home.stack.Push(this);
            this.Hide();
            of.ShowDialog();
        }

        private void categoriesBtn_Click(object sender, EventArgs e)
        {
            ddMenu.Visible = !ddMenu.Visible;
            if (ddMenu.Visible) ddMenu.BringToFront();
        }

        private void button13_Click(object sender, EventArgs e)
        {
            otcMedicine otc = new otcMedicine();
            Home.stack.Push(this);
            this.Hide();
            otc.ShowDialog();
        }

        private void button15_Click(object sender, EventArgs e)
        {
            prescriptionMedicine p = new prescriptionMedicine();
            Home.stack.Push(this);
            this.Hide();
            p.ShowDialog();
        }

        private void button14_Click(object sender, EventArgs e)
        {
            surgicalProduct o = new surgicalProduct();
            Home.stack.Push(this);
            this.Hide();
            o.ShowDialog();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            babyCare bc = new babyCare();
            Home.stack.Push(this);
            this.Hide();
            bc.ShowDialog();
        }


        private void manageProductBtn_Click(object sender, EventArgs e)
        {
            manageProduct manageProduct = new manageProduct();
            Home.stack.Push(this);
            this.Hide();
            manageProduct.ShowDialog();
        }

        private void accountAccessButton_Click(object sender, EventArgs e)
        {
            using (AccountManagement accounts = new AccountManagement())
                accounts.ShowDialog(this);
        }

        private void UpdateAdminPassword_Click(object sender, EventArgs e)
        {
            string identifier = txtUsername.Text.Trim();
            if (!String.Equals(identifier, sessionManager.Username, StringComparison.OrdinalIgnoreCase) &&
                !String.Equals(identifier, sessionManager.Email, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Enter your own username or email.", "Check account", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (txtCurPass.Text.Length == 0 || txtNewPass.Text.Length < 8 || txtNewPass.Text != txtConPass.Text)
            {
                MessageBox.Show("Enter your current password, then matching new passwords of at least 8 characters.", "Check password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection connection = new SqlConnection(Database.ConnectionString))
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                using (SqlCommand read = new SqlCommand("SELECT PasswordHash FROM dbo.Users WHERE UserId=@id AND UPPER(Role)=N'ADMIN' AND IsActive=1", connection, transaction))
                {
                    read.Parameters.AddWithValue("@id", sessionManager.UserId);
                    object stored = read.ExecuteScalar();
                    if (stored == null || stored == DBNull.Value || !PasswordHasher.Verify(txtCurPass.Text, stored.ToString()))
                    {
                        transaction.Rollback();
                        MessageBox.Show("Current password is incorrect.", "Password not changed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    using (SqlCommand update = new SqlCommand("UPDATE dbo.Users SET PasswordHash=@hash WHERE UserId=@id", connection, transaction))
                    {
                        update.Parameters.AddWithValue("@hash", PasswordHasher.Hash(txtNewPass.Text));
                        update.Parameters.AddWithValue("@id", sessionManager.UserId);
                        update.ExecuteNonQuery();
                    }
                    transaction.Commit();
                }
            }

            txtCurPass.Clear(); txtNewPass.Clear(); txtConPass.Clear();
            MessageBox.Show("Password changed successfully.", "Password updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
