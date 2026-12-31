using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PMS
{
    internal sealed class StorefrontView : UserControl
    {
        private static readonly Color Background = Color.FromArgb(226, 230, 234);
        private static readonly Color Surface = Color.FromArgb(244, 247, 249);
        private static readonly Color Navy = Color.FromArgb(18, 37, 58);
        private static readonly Color Blue = Color.FromArgb(8, 117, 168);
        private static readonly Color Ink = Color.FromArgb(25, 42, 62);
        private static readonly Color Muted = Color.FromArgb(73, 94, 112);
        private readonly TextBox search;
        private readonly FlowLayoutPanel products;
        private readonly Label resultTitle;
        private readonly Label status;
        private readonly CatalogImageProvider catalogImages = new CatalogImageProvider();
        private readonly ToolTip productTips = new ToolTip();
        private readonly List<Image> icons = new List<Image>();
        private readonly List<CatalogProduct> catalog = new List<CatalogProduct>();
        private readonly List<Button> categoryButtons = new List<Button>();
        private readonly Dictionary<string, Button> navigationButtons = new Dictionary<string, Button>();
        private const int PageSize = 18;
        private readonly Timer searchTimer = new Timer { Interval = 300 };
        private Button previousPage;
        private Button nextPage;
        private Label pageLabel;
        private int pageIndex;
        private int loadVersion;
        private bool changingSearchHint;
        private string category = "All products";
        private bool offersOnly;
        private static readonly string[] Categories =
        {
            "All products", "Prescription Medicine", "OTC Medicine", "Surgical Product",
            "Baby Products", "Personal Care", "Women's Care", "Dental & Oral Care",
            "Diabetic Care", "Supplements & Vitamins", "General products"
        };
        public event Action<string> Navigate;

        public StorefrontView(Image logo)
        {
            Dock = DockStyle.Fill;
            BackColor = Background;
            Font = new Font("Segoe UI", 10);
            var root = Table(1, 3);
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 64));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Controls.Add(root);

            var header = Table(4, 1);
            header.BackColor = Navy;
            header.Padding = new Padding(14, 8, 14, 8);
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 218));
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));
            root.Controls.Add(header, 0, 0);
            var brand = new PictureBox { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom, Image = logo, Margin = new Padding(0, 0, 14, 0) };
            header.Controls.Add(brand, 0, 0);
            search = new TextBox
            {
                Dock = DockStyle.Fill, Font = new Font("Segoe UI", 13), BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(8, 11, 8, 8), MaxLength = 50
            };
            const string searchHint = "Search by product name";
            search.Text = searchHint;
            search.ForeColor = Muted;
            search.Enter += delegate
            {
                if (search.Text == searchHint) { SetSearchText(""); search.ForeColor = Ink; }
            };
            search.Leave += delegate
            {
                if (String.IsNullOrWhiteSpace(search.Text)) { SetSearchText(searchHint); search.ForeColor = Muted; }
            };
            header.Controls.Add(search, 1, 0);
            var account = ActionButton(sessionManager.IsLoggedIn ? "Dashboard" : "Sign in", Blue);
            account.Click += delegate { Go("Account"); };
            header.Controls.Add(account, 2, 0);
            var cart = ActionButton("Cart", Blue);
            cart.Click += delegate { Go("Cart"); };
            header.Controls.Add(cart, 3, 0);

            var nav = new FlowLayoutPanel { Dock = DockStyle.Fill, BackColor = Surface, Padding = new Padding(14, 3, 0, 0), WrapContents = false, AutoScroll = true };
            root.Controls.Add(nav, 0, 1);
            foreach (string text in new[] { "Home", "Request order", "Offers", "Location", "Contacts", "Reviews", "About" })
            {
                var button = ActionButton(text, text == "Home" ? Blue : Surface);
                button.Dock = DockStyle.None;
                button.Size = new Size(text == "Request order" ? 130 : 100, 33);
                button.Margin = new Padding(2, 1, 8, 1);
                if (text != "Home") button.ForeColor = Ink;
                navigationButtons.Add(text, button);
                button.Click += delegate { if (text == "Home") Reset(); else if (text == "Offers") ShowOffers(); else Go(text); };
                nav.Controls.Add(button);
            }

            var body = Table(2, 1);
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 218));
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            root.Controls.Add(body, 0, 2);
            var sidebar = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false,
                BackColor = Color.FromArgb(234, 238, 241), Padding = new Padding(10), AutoScroll = true
            };
            body.Controls.Add(sidebar, 0, 0);
            var sideTitle = Caption("Categories", 15, Color.White, true);
            sideTitle.Dock = DockStyle.None;
            sideTitle.Size = new Size(186, 43);
            sideTitle.Padding = new Padding(10, 0, 0, 0);
            sideTitle.BackColor = Blue;
            sidebar.Controls.Add(sideTitle);
            foreach (string name in Categories)
            {
                var button = ActionButton(name, Surface);
                button.Dock = DockStyle.None;
                button.Size = new Size(186, 45);
                button.Margin = new Padding(0, 3, 0, 0);
                button.TextAlign = ContentAlignment.MiddleLeft;
                button.Padding = new Padding(9, 0, 0, 0);
                button.ForeColor = Ink;
                button.AutoEllipsis = true;
                if (name.Length > 18) button.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                productTips.SetToolTip(button, name);
                button.Tag = name;
                button.Click += delegate { SelectCategory(name); };
                categoryButtons.Add(button);
                sidebar.Controls.Add(button);
            }

            var main = Table(1, 6);
            main.Padding = new Padding(14, 10, 14, 8);
            main.RowStyles.Add(new RowStyle(SizeType.Absolute, 116));
            main.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            main.RowStyles.Add(new RowStyle(SizeType.Absolute, 78));
            main.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            main.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            main.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            body.Controls.Add(main, 1, 0);
            main.Controls.Add(new HealthBanner { Dock = DockStyle.Fill, Margin = new Padding(2, 2, 2, 4) }, 0, 0);
            main.Controls.Add(Caption("Shop by category", 15, Ink, true), 0, 1);
            var tiles = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, BackColor = Background };
            string[] featured = { "Prescription Medicine", "OTC Medicine", "Surgical Product", "Baby Products", "Personal Care" };
            string[] symbols = { "Rx", "OTC", "+", "Baby", "Care" };
            for (int i = 0; i < featured.Length; i++)
            {
                string entry = featured[i];
                var tile = ActionButton(entry, Surface);
                tile.Dock = DockStyle.None;
                tile.Size = new Size(entry == "Prescription Medicine" ? 172 : 145, 68);
                tile.Margin = new Padding(2, 3, 7, 3);
                tile.ForeColor = Blue;
                tile.Image = CategoryIcon(symbols[i]);
                tile.TextImageRelation = TextImageRelation.ImageAboveText;
                tile.ImageAlign = ContentAlignment.MiddleCenter;
                tile.TextAlign = ContentAlignment.MiddleCenter;
                tile.Click += delegate { SelectCategory(entry); };
                tiles.Controls.Add(tile);
            }
            main.Controls.Add(tiles, 0, 2);
            var titleRow = Table(2, 1);
            titleRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
            titleRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            resultTitle = Caption("Featured products", 16, Ink, true);
            status = Caption("", 9, Muted, false);
            status.TextAlign = ContentAlignment.MiddleRight;
            titleRow.Controls.Add(resultTitle, 0, 0);
            titleRow.Controls.Add(status, 1, 0);
            main.Controls.Add(titleRow, 0, 3);
            products = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill, AutoScroll = true, WrapContents = true,
                BackColor = Background, Padding = new Padding(0, 2, 0, 0)
            };
            main.Controls.Add(products, 0, 4);
            var paging = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, BackColor = Background };
            previousPage = ActionButton("Previous", Blue);
            nextPage = ActionButton("Next", Blue);
            foreach (Button button in new[] { previousPage, nextPage })
            {
                button.Dock = DockStyle.None;
                button.Size = new Size(95, 32);
                paging.Controls.Add(button);
            }
            pageLabel = Caption("", 9, Muted, false);
            pageLabel.Dock = DockStyle.None;
            pageLabel.Size = new Size(105, 32);
            paging.Controls.Add(pageLabel);
            previousPage.Click += delegate { if (pageIndex > 0) { pageIndex--; Render(); } };
            nextPage.Click += delegate { pageIndex++; Render(); };
            main.Controls.Add(paging, 0, 5);
            products.Resize += delegate { ResizeProductCards(); };
            searchTimer.Tick += delegate { searchTimer.Stop(); Render(); };
            search.TextChanged += delegate
            {
                if (changingSearchHint) return;
                category = "All products";
                offersOnly = false;
                pageIndex = 0;
                searchTimer.Stop();
                searchTimer.Start();
            };
            search.KeyDown += delegate(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) { searchTimer.Stop(); Render(); e.SuppressKeyPress = true; } };
            LoadCatalog();
        }

        private static TableLayoutPanel Table(int columns, int rows)
        {
            return new TableLayoutPanel { ColumnCount = columns, RowCount = rows, Dock = DockStyle.Fill, Margin = Padding.Empty, BackColor = Background };
        }

        private static Label Caption(string text, float size, Color color, bool bold)
        {
            return new Label
            {
                Text = text, UseMnemonic = false, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = color, Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular),
                AutoEllipsis = true
            };
        }

        private static Button ActionButton(string text, Color background)
        {
            var button = new Button
            {
                Text = text, UseMnemonic = false, Dock = DockStyle.Fill, FlatStyle = FlatStyle.Flat,
                BackColor = background, ForeColor = Color.White, Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 10, FontStyle.Bold), Margin = new Padding(4)
            };
            button.FlatAppearance.BorderSize = 0;
            return button;
        }

        private Image CategoryIcon(string symbol)
        {
            var icon = new Bitmap(30, 30);
            using (var graphics = Graphics.FromImage(icon))
            using (var brush = new SolidBrush(Blue))
            {
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.FillEllipse(brush, 1, 1, 28, 28);
                using (var font = new Font("Segoe UI", symbol.Length > 3 ? 7 : 9, FontStyle.Bold))
                    TextRenderer.DrawText(graphics, symbol, font, new Rectangle(0, 0, 30, 30), Color.White,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            }
            icons.Add(icon);
            return icon;
        }

        private void Go(string page)
        {
            if (Navigate != null) Navigate(page);
        }

        public void ShowOffers()
        {
            SetSearchText("");
            searchTimer.Stop();
            offersOnly = true;
            category = "All products";
            pageIndex = 0;
            Render();
        }

        private void Reset()
        {
            offersOnly = false;
            SetSearchText("");
            searchTimer.Stop();
            SelectCategory("All products");
        }

        public void ShowCategory(string value)
        {
            SelectCategory(value);
        }

        private void SelectCategory(string value)
        {
            SetSearchText("");
            offersOnly = false;
            category = value;
            pageIndex = 0;
            searchTimer.Stop();
            Render();
        }

        private void SetSearchText(string value)
        {
            changingSearchHint = true;
            try { search.Text = value; }
            finally { changingSearchHint = false; }
        }

        private async void LoadCatalog()
        {
            int version = ++loadVersion;
            status.Text = "Loading products...";
            try
            {
                var loaded = await Task.Run(() => CatalogReader.Load());
                if (IsDisposed || Disposing || version != loadVersion) return;
                catalog.Clear();
                catalog.AddRange(loaded);
                Render();
            }
            catch (Exception)
            {
                if (IsDisposed || Disposing || version != loadVersion) return;
                catalog.Clear();
                foreach (Control control in products.Controls.Cast<Control>().ToArray()) control.Dispose();
                status.Text = "Catalog unavailable";
                resultTitle.Text = "Check the storefront catalog setup";
            }
        }

        private void Render()
        {
            if (products == null) return;
            foreach (var entry in navigationButtons)
            {
                if (entry.Key != "Home" && entry.Key != "Offers") continue;
                bool selected = entry.Key == "Offers" ? offersOnly : !offersOnly;
                entry.Value.BackColor = selected ? Blue : Surface;
                entry.Value.ForeColor = selected ? Color.White : Ink;
            }
            foreach (var button in categoryButtons)
            {
                bool selected = (string)button.Tag == category;
                button.BackColor = selected ? Blue : Surface;
                button.ForeColor = selected ? Color.White : Ink;
            }
            string query = search.Text == "Search by product name" ? "" : search.Text.Trim();
            var matches = catalog.Where(p => (!offersOnly || p.Discount.HasValue) && (category == "All products" || p.Category == category) &&
                (query.Length == 0 || p.Name.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)).ToList();
            if (category == "All products" && query.Length == 0)
                matches = matches.GroupBy(p => p.Category).SelectMany(g => g.Select((p, i) => new { Product = p, Index = i }))
                    .OrderBy(p => p.Index).Select(p => p.Product).ToList();
            products.SuspendLayout();
            foreach (Control control in products.Controls.Cast<Control>().ToArray()) control.Dispose();
            int pageCount = Math.Max(1, (matches.Count + PageSize - 1) / PageSize);
            pageIndex = Math.Max(0, Math.Min(pageIndex, pageCount - 1));
            foreach (var product in matches.Skip(pageIndex * PageSize).Take(PageSize)) products.Controls.Add(ProductCard(product));
            ResizeProductCards();
            products.ResumeLayout();
            products.AutoScrollPosition = Point.Empty;
            previousPage.Enabled = pageIndex > 0;
            nextPage.Enabled = pageIndex < pageCount - 1;
            foreach (Button button in new[] { previousPage, nextPage })
                button.BackColor = button.Enabled ? Blue : Surface;
            pageLabel.Text = "Page " + (pageIndex + 1) + " of " + pageCount;
            resultTitle.Text = offersOnly ? "Special offers" : category == "All products" ? "Featured products" : category;
            status.Text = matches.Count + " products";
        }

        private void ResizeProductCards()
        {
            if (products == null || products.ClientSize.Width < 1 || products.Controls.Count == 0) return;
            int available = products.ClientSize.Width - products.Padding.Horizontal - SystemInformation.VerticalScrollBarWidth;
            double scale = DeviceDpi / 96.0;
            int minimum = Math.Max(180, (int)(235 * scale));
            if (!(products.Controls[0] is CatalogCardPanel)) return;
            int margin = products.Controls[0].Margin.Horizontal;
            int columns = Math.Max(1, Math.Min(6, available / (minimum + margin)));
            int width = Math.Max(100, (available / columns) - margin - 2);
            foreach (Control card in products.Controls) card.Width = width;
        }

        private Control ProductCard(CatalogProduct product)
        {
            var card = new CatalogCardPanel { ColumnCount = 1, RowCount = 5 };
            card.Dock = DockStyle.None;
            card.Size = new Size(235, 376);
            card.Margin = new Padding(4, 4, 8, 8);
            card.Padding = new Padding(12);
            card.BackColor = Surface;
            card.RowStyles.Add(new RowStyle(SizeType.Absolute, 142));
            card.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            card.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            card.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            card.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            var imageArea = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(3) };
            var picture = new PictureBox { Dock = DockStyle.Fill, BackColor = Color.White, SizeMode = PictureBoxSizeMode.Zoom, Image = catalogImages.Get(product.ImageKey) };
            imageArea.Controls.Add(picture);
            card.Controls.Add(imageArea, 0, 0);
            if (picture.Image == null)
            {
                var mark = Caption("SINDROM", 14, Blue, true);
                mark.TextAlign = ContentAlignment.MiddleCenter;
                picture.Controls.Add(mark);
            }
            if (product.Discount.HasValue)
            {
                var badge = new Label { Text = "Save " + product.Discount.Value.ToString("0.##") + "%", AutoSize = true,
                    BackColor = Color.FromArgb(0, 119, 126), ForeColor = Color.White, Padding = new Padding(4),
                    Location = new Point(2, 2) };
                imageArea.Controls.Add(badge);
                badge.BringToFront();
            }
            var name = Caption(product.Name, 10, Ink, true);
            name.AutoEllipsis = true;
            productTips.SetToolTip(name, product.Name);
            card.Controls.Add(name, 0, 1);
            card.Controls.Add(Caption(CatalogSizeDisplay.Describe(product.Name, product.PackSize), 9, Muted, false), 0, 2);
            var prices = Table(1, 2);
            prices.BackColor = Surface;
            prices.RowStyles.Add(new RowStyle(SizeType.Percent, 58));
            prices.RowStyles.Add(new RowStyle(SizeType.Percent, 42));
            prices.Controls.Add(Caption("৳ " + product.SalePrice.ToString("0.00"), 11, Blue, true), 0, 0);
            if (product.Discount.HasValue)
                prices.Controls.Add(Caption("Regular ৳ " + product.Price.ToString("0.00"), 8, Muted, false), 0, 1);
            card.Controls.Add(prices, 0, 3);
            var bottom = Table(2, 2);
            bottom.BackColor = Surface;
            bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 52));
            bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            bottom.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            bottom.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            bottom.Controls.Add(Caption("Qty", 9, Ink, true), 0, 0);
            var quantity = new NumericUpDown { Minimum = 1, Maximum = 99, Value = 1, Dock = DockStyle.Fill, Margin = new Padding(2, 2, 2, 2) };
            bottom.Controls.Add(quantity, 1, 0);
            var add = ActionButton("Add to cart", Blue);
            add.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            add.Click += delegate { AddToCart(product, (int)quantity.Value); };
            bottom.Controls.Add(add, 0, 1);
            bottom.SetColumnSpan(add, 2);
            card.Controls.Add(bottom, 0, 4);
            return card;
        }

        private void AddToCart(CatalogProduct product, int quantity)
        {
            if (!sessionManager.IsCustomer || String.IsNullOrWhiteSpace(sessionManager.Username))
            {
                MessageBox.Show(this, "Sign in with a customer account to add products.", "Customer sign in", MessageBoxButtons.OK, MessageBoxIcon.Information);
                if (!sessionManager.IsLoggedIn) Go("Account");
                return;
            }
            try
            {
                if (!CartRepository.Add(product, quantity, sessionManager.Username))
                {
                    MessageBox.Show(this, "The price changed. The catalog will refresh.");
                    LoadCatalog();
                    return;
                }
                status.Text = quantity + " added to cart";
            }
            catch (Exception)
            {
                MessageBox.Show(this, "Could not add this product. Check the catalog setup and try again.", "Cart unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                catalogImages.Dispose();
                searchTimer.Dispose();
                productTips.Dispose();
                foreach (var icon in icons) icon.Dispose();
                icons.Clear();
            }
            base.Dispose(disposing);
        }
    }

    internal sealed class HealthBanner : Panel
    {
        public HealthBanner()
        {
            DoubleBuffered = true;
            Controls.Add(new Label
            {
                Text = "Your health, organized.", ForeColor = Color.White,
                Font = new Font("Segoe UI", 23, FontStyle.Bold), AutoSize = true, Location = new Point(22, 20),
                BackColor = Color.Transparent
            });
            Controls.Add(new Label
            {
                Text = "Explore medicines and pharmacy essentials at SINDROM.",
                ForeColor = Color.FromArgb(218, 241, 250), Font = new Font("Segoe UI", 11),
                AutoSize = true, Location = new Point(25, 72), BackColor = Color.Transparent
            });
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width < 1 || Height < 1) return;
            using (var gradient = new LinearGradientBrush(ClientRectangle, Color.FromArgb(18, 37, 58), Color.FromArgb(8, 117, 168), 15f))
                e.Graphics.FillRectangle(gradient, ClientRectangle);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            int x = Width - 75, y = Height / 2;
            if (x < 480) return;
            using (var ring = new Pen(Color.FromArgb(90, 157, 220, 240), 2))
            using (var cross = new SolidBrush(Color.FromArgb(180, 226, 246, 250)))
            {
                e.Graphics.DrawEllipse(ring, x - 47, y - 47, 94, 94);
                e.Graphics.FillRectangle(cross, x - 10, y - 30, 20, 60);
                e.Graphics.FillRectangle(cross, x - 30, y - 10, 60, 20);
            }
        }
    }
}
