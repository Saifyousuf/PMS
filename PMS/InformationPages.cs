using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PMS
{
    internal sealed class StoreDetails
    {
        public string Address = "", Phone1 = "01871726244", Phone2 = "01805624266", Email = "sailhasan546em@gmail.com";
        public byte[] Photo;
    }

    internal static class InformationData
    {
        public static DataTable Read(string sql)
        {
            using (var connection = new SqlConnection(Database.ConnectionString))
            using (var adapter = new SqlDataAdapter(sql, connection))
            {
                var table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public static int Write(string sql, params SqlParameter[] parameters)
        {
            using (var connection = new SqlConnection(Database.ConnectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddRange(parameters);
                connection.Open();
                return command.ExecuteNonQuery();
            }
        }

        public static SqlParameter Text(string name, string value, int size)
        {
            return new SqlParameter(name, SqlDbType.NVarChar, size) { Value = (object)value ?? DBNull.Value };
        }

        public static StoreDetails Profile()
        {
            var profile = new StoreDetails();
            var rows = Read("SELECT Address,PhonePrimary,PhoneSecondary,Email,Photo FROM dbo.StoreProfile WHERE Id=1");
            if (rows.Rows.Count == 0) return profile;
            var row = rows.Rows[0];
            profile.Address = Convert.ToString(row["Address"]);
            profile.Phone1 = Convert.ToString(row["PhonePrimary"]);
            profile.Phone2 = Convert.ToString(row["PhoneSecondary"]);
            profile.Email = Convert.ToString(row["Email"]);
            profile.Photo = row["Photo"] as byte[];
            return profile;
        }

        public static Image PhotoImage(byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0) return null;
            using (var stream = new MemoryStream(bytes))
            using (var image = Image.FromStream(stream))
                return new Bitmap(image);
        }

        public static void Error(IWin32Window owner, Exception ex)
        {
            MessageBox.Show(owner, "Could not complete the operation. Check the database connection and try again.\n\n" + ex.Message,
                "SINDROM", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    public abstract class InformationPage : Form
    {
        protected static readonly Color Silver = Color.FromArgb(226, 230, 234);
        protected static readonly Color Surface = Color.FromArgb(244, 247, 249);
        protected static readonly Color Navy = Color.FromArgb(18, 37, 58);
        protected static readonly Color Blue = Color.FromArgb(8, 117, 168);
        protected static readonly Color Ink = Color.FromArgb(25, 42, 62);
        protected readonly FlowLayoutPanel Body;

        protected InformationPage(string title, string subtitle, bool restorePrevious = false)
        {
            if (restorePrevious)
                FormClosed += delegate
                {
                    if (Home.stack.Count > 0 && !Home.stack.Peek().Visible)
                    {
                        var previous = Home.stack.Pop();
                        if (!previous.IsDisposed) { previous.Show(); previous.Activate(); }
                    }
                };
            Text = "SINDROM | " + title;
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(940, 720);
            MinimumSize = new Size(700, 520);
            BackColor = Silver;
            Font = new Font("Segoe UI", 10);
            var header = new Panel { Dock = DockStyle.Top, Height = 100, BackColor = Navy };
            header.Controls.Add(new Label { Text = title, ForeColor = Color.White, Font = new Font("Segoe UI", 22, FontStyle.Bold), AutoSize = true, Location = new Point(24, 12) });
            header.Controls.Add(new Label { Text = subtitle, ForeColor = Color.FromArgb(186, 211, 227), AutoSize = true, Location = new Point(27, 60) });
            var close = ActionButton("Back");
            close.Size = new Size(90, 34);
            close.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            close.Location = new Point(Width - 128, 28);
            close.Click += delegate { Close(); };
            header.Controls.Add(close);
            header.Resize += delegate { close.Left = header.ClientSize.Width - close.Width - 24; };
            Body = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true, Padding = new Padding(24), BackColor = Silver };
            Controls.Add(Body);
            Controls.Add(header);
        }

        protected static Button ActionButton(string text)
        {
            return new Button { Text = text, BackColor = Blue, ForeColor = Color.White, FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand, Size = new Size(150, 36), FlatAppearance = { BorderSize = 0 } };
        }

        protected Panel Card(int height)
        {
            var card = new Panel { Width = Math.Max(640, Body.ClientSize.Width - 60), Height = height, BackColor = Surface,
                Margin = new Padding(0, 0, 0, 14), Padding = new Padding(18) };
            Body.Controls.Add(card);
            Body.Resize += delegate { card.Width = Math.Max(640, Body.ClientSize.Width - 60); };
            return card;
        }

        protected static Label Heading(string text, int x, int y)
        {
            return new Label { Text = text, AutoSize = true, Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Ink, Location = new Point(x, y) };
        }

        protected static Label Copy(string text, int x, int y, int width, int height)
        {
            return new Label { Text = text, ForeColor = Ink, Location = new Point(x, y), Size = new Size(width, height) };
        }

        protected static TextBox Field(Panel parent, string label, int y, int maxLength, bool multiline = false)
        {
            parent.Controls.Add(Copy(label, 18, y, 600, 24));
            var field = new TextBox { Location = new Point(18, y + 25), Width = 540, MaxLength = maxLength,
                Multiline = multiline, Height = multiline ? 84 : 28, ScrollBars = multiline ? ScrollBars.Vertical : ScrollBars.None };
            field.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            parent.Controls.Add(field);
            return field;
        }
    }

    public sealed class Contacts : InformationPage
    {
        public Contacts() : base("Contact SINDROM", "Contact details and customer messages", true)
        {
            var details = Card(135);
            details.Controls.Add(Heading("Get in touch", 18, 14));
            var contactDetails = Copy("Loading contact details...", 18, 52, 620, 65);
            details.Controls.Add(contactDetails);
            Shown += async delegate
            {
                try
                {
                    StoreDetails profile = await Task.Run(() => InformationData.Profile());
                    if (!IsDisposed) contactDetails.Text = "Call  " + profile.Phone1 + "   /   " + profile.Phone2 + "\nEmail  " + profile.Email;
                }
                catch (Exception) { if (!IsDisposed) contactDetails.Text = "Contact details are currently unavailable."; }
            };
            var form = Card(360);
            form.Controls.Add(Heading("Send a message", 18, 12));
            var name = Field(form, "Your name", 48, 50);
            var email = Field(form, "Email address", 108, 50);
            var message = Field(form, "Message", 168, 2000, true);
            var submit = ActionButton("Submit message");
            submit.Location = new Point(18, 292);
            form.Controls.Add(submit);
            submit.Click += delegate
            {
                if (String.IsNullOrWhiteSpace(name.Text) || String.IsNullOrWhiteSpace(message.Text) || !email.Text.Contains("@"))
                { MessageBox.Show(this, "Enter your name, a valid email and a message."); return; }
                try
                {
                    InformationData.Write("INSERT dbo.ContactsTable (name,email,message) VALUES (@name,@email,@message)",
                        InformationData.Text("@name", name.Text.Trim(), 50), InformationData.Text("@email", email.Text.Trim(), 50),
                        InformationData.Text("@message", message.Text.Trim(), 2000));
                    name.Clear(); email.Clear(); message.Clear();
                    MessageBox.Show(this, "Your message has been saved for the team.");
                }
                catch (Exception ex) { InformationData.Error(this, ex); }
            };
        }
    }

    public sealed class location : InformationPage
    {
        public location() : base("Store location", "Find the SINDROM branch", true)
        {
            var card = Card(125);
            card.Controls.Add(Heading("Branch address", 18, 14));
            var address = Copy("Loading branch address...", 18, 52, 640, 65);
            card.Controls.Add(address);
            var photo = Card(310);
            var illustration = new BranchIllustration { Dock = DockStyle.Fill };
            photo.Controls.Add(illustration);
            Shown += async delegate
            {
                try
                {
                    StoreDetails profile = await Task.Run(() => InformationData.Profile());
                    if (IsDisposed) return;
                    address.Text = String.IsNullOrWhiteSpace(profile.Address) ? "Address has not been configured. An administrator can add it in Store profile." : profile.Address;
                    Image image = InformationData.PhotoImage(profile.Photo);
                    if (image == null) return;
                    photo.Controls.Remove(illustration);
                    illustration.Dispose();
                    var picture = new PictureBox { Image = image, SizeMode = PictureBoxSizeMode.Zoom, Dock = DockStyle.Fill };
                    photo.Controls.Add(picture);
                    picture.Disposed += delegate { image.Dispose(); };
                }
                catch (Exception) { if (!IsDisposed) address.Text = "Branch details are currently unavailable."; }
            };
        }
    }

    internal sealed class BranchIllustration : Control
    {
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.FromArgb(215, 228, 236));
            float scale = Math.Min(ClientSize.Width / 650f, ClientSize.Height / 250f);
            g.TranslateTransform((ClientSize.Width - 650 * scale) / 2, (ClientSize.Height - 250 * scale) / 2);
            g.ScaleTransform(scale, scale);
            using (var wall = new SolidBrush(Color.FromArgb(242, 246, 248)))
            using (var dark = new SolidBrush(Color.FromArgb(18, 37, 58)))
            using (var glass = new SolidBrush(Color.FromArgb(93, 160, 192)))
            using (var white = new SolidBrush(Color.White))
            using (var font = new Font("Segoe UI", 18, FontStyle.Bold))
            using (var small = new Font("Segoe UI", 9))
            {
                g.FillRectangle(wall, 120, 32, 410, 190);
                g.FillRectangle(dark, 120, 32, 410, 48);
                g.DrawString("SINDROM", font, white, 244, 38);
                g.FillRectangle(glass, 146, 98, 133, 102);
                g.FillRectangle(glass, 292, 98, 66, 124);
                g.FillRectangle(glass, 372, 98, 132, 102);
                g.DrawString("Store illustration", small, dark, 275, 228);
            }
        }
    }

    public sealed class AboutPage : InformationPage
    {
        public AboutPage() : base("About SINDROM", "A pharmacy management and storefront project", true)
        {
            var intro = Card(125);
            intro.Controls.Add(Heading("Our workspace", 18, 14));
            intro.Controls.Add(Copy("SINDROM brings product discovery, order handling and pharmacy inventory into one desktop application.", 18, 54, 620, 62));
            var services = Card(185);
            services.Controls.Add(Heading("What you can do", 18, 14));
            services.Controls.Add(Copy("Browse categories and search the catalog. Customers can request orders and share feedback. Administrators can monitor stock, review submissions and maintain store details.", 18, 55, 620, 110));
            var note = Card(105);
            note.Controls.Add(Heading("Project information", 18, 14));
            note.Controls.Add(Copy("Catalog prices and images are demonstration data. Confirm availability and prescription requirements with the pharmacy.", 18, 52, 620, 48));
        }
    }

    public sealed class ReviewPage : InformationPage
    {
        public ReviewPage() : base("Customer reviews", "Share feedback about your experience", true)
        {
            var form = Card(330);
            form.Controls.Add(Heading("Write a review", 18, 12));
            var name = Field(form, "Display name", 48, 80);
            form.Controls.Add(Copy("Rating", 18, 108, 100, 23));
            var rating = new ComboBox { Location = new Point(18, 132), Width = 110, DropDownStyle = ComboBoxStyle.DropDownList };
            rating.Items.AddRange(new object[] { "1", "2", "3", "4", "5" }); rating.SelectedIndex = 4; form.Controls.Add(rating);
            var comment = Field(form, "Your feedback", 168, 1000, true);
            var submit = ActionButton("Submit review"); submit.Location = new Point(18, 282); form.Controls.Add(submit);
            var list = Card(320);
            list.Controls.Add(Heading("Published reviews", 18, 12));
            var entries = new ListBox { Location = new Point(18, 52), Width = 600, Height = 245, HorizontalScrollbar = true, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            list.Controls.Add(entries);
            Action refresh = async delegate
            {
                entries.Items.Clear();
                entries.Items.Add("Loading reviews...");
                try
                {
                    DataTable rows = await Task.Run(() => InformationData.Read("SELECT TOP 100 DisplayName,Rating,Comment FROM dbo.SiteReviews WHERE IsApproved=1 ORDER BY CreatedAt DESC"));
                    if (IsDisposed) return;
                    entries.Items.Clear();
                    foreach (DataRow row in rows.Rows)
                        entries.Items.Add(row["DisplayName"] + "  |  " + row["Rating"] + "/5  |  " + Convert.ToString(row["Comment"]).Replace("\n", " "));
                    if (entries.Items.Count == 0) entries.Items.Add("No published reviews yet.");
                }
                catch (Exception) { if (!IsDisposed) { entries.Items.Clear(); entries.Items.Add("Reviews are currently unavailable."); } }
            };
            submit.Click += delegate
            {
                if (String.IsNullOrWhiteSpace(name.Text) || String.IsNullOrWhiteSpace(comment.Text))
                { MessageBox.Show(this, "Enter a name and feedback."); return; }
                try
                {
                    InformationData.Write("INSERT dbo.SiteReviews (DisplayName,Rating,Comment) VALUES (@name,@rating,@comment)",
                        InformationData.Text("@name", name.Text.Trim(), 80), new SqlParameter("@rating", rating.SelectedIndex + 1),
                        InformationData.Text("@comment", comment.Text.Trim(), 1000));
                    comment.Clear();
                    MessageBox.Show(this, "Review submitted for administrator approval.");
                    refresh();
                }
                catch (Exception ex) { InformationData.Error(this, ex); }
            };
            Shown += delegate { refresh(); };
        }
    }
}

namespace PMS
{
    public sealed class ReviewManager : InformationPage
    {
        public ReviewManager() : base("Review management", "Approve customer feedback for the storefront")
        {
            var card = Card(470);
            card.Controls.Add(Heading("Customer submissions", 18, 12));
            var grid = new DataGridView
            {
                Location = new Point(18, 52), Size = new Size(600, 340), ReadOnly = true,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            card.Controls.Add(grid);
            Action refresh = delegate
            {
                try
                {
                    grid.DataSource = InformationData.Read("SELECT ReviewId,DisplayName,Rating,Comment,CreatedAt,IsApproved FROM dbo.SiteReviews ORDER BY CreatedAt DESC");
                    grid.Columns["ReviewId"].Visible = false;
                    grid.Columns["Comment"].FillWeight = 180;
                }
                catch (Exception ex) { InformationData.Error(this, ex); }
            };
            var approve = ActionButton("Publish selected"); approve.Location = new Point(18, 410);
            var hide = ActionButton("Hide selected"); hide.Location = new Point(180, 410);
            card.Controls.Add(approve); card.Controls.Add(hide);
            Action<bool> change = delegate(bool published)
            {
                if (grid.CurrentRow == null) return;
                try
                {
                    int id = Convert.ToInt32(grid.CurrentRow.Cells["ReviewId"].Value);
                    InformationData.Write("UPDATE dbo.SiteReviews SET IsApproved=@approved WHERE ReviewId=@id",
                        new SqlParameter("@approved", published), new SqlParameter("@id", id));
                    refresh();
                }
                catch (Exception ex) { InformationData.Error(this, ex); }
            };
            approve.Click += delegate { change(true); };
            hide.Click += delegate { change(false); };
            refresh();
        }
    }

    public sealed class ContactInbox : InformationPage
    {
        public ContactInbox() : base("Contact inbox", "Messages submitted through the contact page")
        {
            var card = Card(440);
            card.Controls.Add(Heading("Customer messages", 18, 12));
            var grid = new DataGridView
            {
                Location = new Point(18, 52), Size = new Size(600, 315), ReadOnly = true,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false, RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            card.Controls.Add(grid);
            var refresh = ActionButton("Refresh"); refresh.Location = new Point(18, 385); card.Controls.Add(refresh);
            Action load = delegate
            {
                try
                {
                    grid.DataSource = InformationData.Read("SELECT name,email,message FROM dbo.ContactsTable");
                    grid.Columns["message"].FillWeight = 180;
                }
                catch (Exception ex) { InformationData.Error(this, ex); }
            };
            refresh.Click += delegate { load(); };
            load();
        }
    }

    public sealed class StoreProfileEditor : InformationPage
    {
        public StoreProfileEditor() : base("Store profile", "Update branch details shown to customers")
        {
            StoreDetails profile;
            try { profile = InformationData.Profile(); }
            catch (Exception ex) { InformationData.Error(this, ex); return; }
            byte[] photo = profile.Photo;
            var card = Card(570);
            var address = Field(card, "Branch address", 12, 300);
            address.Text = profile.Address;
            var phone1 = Field(card, "Primary phone", 72, 20); phone1.Text = profile.Phone1;
            var phone2 = Field(card, "Secondary phone", 132, 20); phone2.Text = profile.Phone2;
            var email = Field(card, "Email", 192, 254); email.Text = profile.Email;
            var preview = new PictureBox { Location = new Point(18, 258), Size = new Size(300, 195), SizeMode = PictureBoxSizeMode.Zoom, BackColor = Silver };
            card.Controls.Add(preview);
            try { preview.Image = InformationData.PhotoImage(photo); } catch (Exception) { }
            preview.Disposed += delegate { if (preview.Image != null) preview.Image.Dispose(); };
            var browse = ActionButton("Choose photo"); browse.Location = new Point(335, 265);
            var clear = ActionButton("Remove photo"); clear.Location = new Point(335, 310);
            card.Controls.Add(browse); card.Controls.Add(clear);
            browse.Click += delegate
            {
                using (var dialog = new OpenFileDialog { Filter = "Images|*.jpg;*.jpeg;*.png;*.bmp" })
                {
                    if (dialog.ShowDialog(this) != DialogResult.OK) return;
                    try
                    {
                        if (new FileInfo(dialog.FileName).Length > 10 * 1024 * 1024)
                        { MessageBox.Show(this, "Choose an image under 10 MB."); return; }
                        using (var original = Image.FromFile(dialog.FileName))
                        {
                            double scale = Math.Min(1, 1400.0 / Math.Max(original.Width, original.Height));
                            using (var resized = new Bitmap(original, new Size(Math.Max(1, (int)(original.Width * scale)), Math.Max(1, (int)(original.Height * scale)))))
                            using (var stream = new MemoryStream())
                            {
                                resized.Save(stream, ImageFormat.Jpeg);
                                photo = stream.ToArray();
                            }
                        }
                        if (preview.Image != null) preview.Image.Dispose();
                        preview.Image = InformationData.PhotoImage(photo);
                    }
                    catch (Exception ex) { MessageBox.Show(this, "Unable to read image. " + ex.Message); }
                }
            };
            clear.Click += delegate
            {
                photo = null;
                if (preview.Image != null) { preview.Image.Dispose(); preview.Image = null; }
            };
            var save = ActionButton("Save profile"); save.Location = new Point(18, 475); card.Controls.Add(save);
            save.Click += delegate
            {
                if (String.IsNullOrWhiteSpace(address.Text) || String.IsNullOrWhiteSpace(phone1.Text) ||
                    String.IsNullOrWhiteSpace(phone2.Text) || !email.Text.Contains("@"))
                { MessageBox.Show(this, "Enter an address, both phone numbers and a valid email."); return; }
                try
                {
                    InformationData.Write("UPDATE dbo.StoreProfile SET Address=@address,PhonePrimary=@p1,PhoneSecondary=@p2,Email=@email,Photo=@photo WHERE Id=1",
                        InformationData.Text("@address", address.Text.Trim(), 300), InformationData.Text("@p1", phone1.Text.Trim(), 20),
                        InformationData.Text("@p2", phone2.Text.Trim(), 20), InformationData.Text("@email", email.Text.Trim(), 254),
                        new SqlParameter("@photo", SqlDbType.VarBinary, -1) { Value = (object)photo ?? DBNull.Value });
                    MessageBox.Show(this, "Store profile saved.");
                }
                catch (Exception ex) { InformationData.Error(this, ex); }
            };
        }
    }
}
