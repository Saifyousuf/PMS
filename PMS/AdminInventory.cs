using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PMS
{
    internal static class StockUi
    {
        public static readonly Color Background = Color.FromArgb(228, 234, 237);
        public static readonly Color Card = Color.FromArgb(246, 249, 250);
        public static readonly Color Ink = Color.FromArgb(25, 42, 62);
        public static readonly Color Muted = Color.FromArgb(73, 94, 112);
        public static readonly Color Blue = Color.FromArgb(0, 119, 126);
        public static readonly Color Navy = Color.FromArgb(20, 40, 55);
        public static readonly Color Amber = Color.FromArgb(167, 94, 18);
        public static readonly Color Red = Color.FromArgb(180, 50, 62);
        public static readonly Color Green = Color.FromArgb(28, 124, 96);

        public static Label Label(string text, float size, Color color, bool bold)
        {
            return new Label
            {
                Text = text, Dock = DockStyle.Fill, AutoEllipsis = true,
                TextAlign = ContentAlignment.MiddleLeft, ForeColor = color,
                Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular)
            };
        }

        public static Button Button(string text)
        {
            var button = new Button
            {
                Text = text, UseMnemonic = false, Dock = DockStyle.Fill, FlatStyle = FlatStyle.Flat,
                BackColor = Blue, ForeColor = Color.White, Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 10, FontStyle.Bold), Margin = new Padding(5)
            };
            button.FlatAppearance.BorderSize = 0;
            return button;
        }

        public static TableLayoutPanel Table(int columns, int rows)
        {
            return new TableLayoutPanel
            {
                ColumnCount = columns, RowCount = rows, Dock = DockStyle.Fill,
                BackColor = Background, Margin = Padding.Empty, Padding = Padding.Empty
            };
        }
    }

    internal sealed class StockChart : Control
    {
        private List<StockItem> items = new List<StockItem>();
        public List<StockItem> Items
        {
            set { items = value ?? new List<StockItem>(); Invalidate(); }
        }

        public StockChart()
        {
            DoubleBuffered = true;
            Dock = DockStyle.Fill;
            BackColor = StockUi.Card;
            Margin = Padding.Empty;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var tracked = items.Where(i => i.Quantity.HasValue).OrderBy(i => i.Quantity.Value).Take(8).ToList();
            if (tracked.Count == 0)
            {
                int centerX = Width / 2;
                int centerY = Height / 2;
                using (var brush = new SolidBrush(Color.FromArgb(174, 205, 207)))
                {
                    g.FillRectangle(brush, centerX - 27, centerY - 43, 12, 24);
                    g.FillRectangle(brush, centerX - 6, centerY - 55, 12, 36);
                    g.FillRectangle(brush, centerX + 15, centerY - 34, 12, 15);
                }
                using (var emptyTitle = new Font("Segoe UI", 12, FontStyle.Bold))
                    TextRenderer.DrawText(g, "No stock quantities entered yet", emptyTitle,
                        new Rectangle(0, centerY - 10, Width, 28), StockUi.Ink, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                TextRenderer.DrawText(g, "Open Stock & analytics to set quantities for each product.", Font,
                    new Rectangle(0, centerY + 22, Width, 26), StockUi.Muted, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                return;
            }
            int left = Math.Max(90, (int)(Width * .34));
            int available = Width - left - 58;
            if (available < 25 || Height < 25) return;
            int row = Math.Min(42, Math.Max(20, (Height - 12) / tracked.Count));
            int max = Math.Max(1, tracked.Max(i => i.Quantity.Value));
            using (var track = new SolidBrush(Color.FromArgb(219, 226, 232)))
            using (var font = new Font("Segoe UI", 9))
            {
                for (int n = 0; n < tracked.Count; n++)
                {
                    var item = tracked[n];
                    int y = 6 + n * row;
                    if (y + row > Height) break;
                    TextRenderer.DrawText(g, item.Name, font, new Rectangle(8, y, left - 15, row), StockUi.Ink,
                        TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
                    int barHeight = Math.Max(6, Math.Min(15, row / 2));
                    int barY = y + (row - barHeight) / 2;
                    g.FillRectangle(track, left, barY, available, barHeight);
                    int length = (int)Math.Round(available * (double)item.Quantity.Value / max);
                    using (var bar = new SolidBrush(item.Out ? StockUi.Red : item.Low ? StockUi.Amber : StockUi.Blue))
                    {
                        if (length > 0) g.FillRectangle(bar, left, barY, length, barHeight);
                        else if (item.Out) g.FillEllipse(bar, left, barY, barHeight, barHeight);
                    }
                    TextRenderer.DrawText(g, item.Quantity.Value.ToString(), font,
                        new Rectangle(left + available + 5, y, 48, row), StockUi.Ink,
                        TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
                }
            }
        }
    }

    internal sealed class AdminOverview : UserControl
    {
        private bool sample;
        private readonly Label notice;
        private readonly Label[] values = new Label[4];
        private readonly StockChart chart;
        private readonly Button preview;
        private int refreshVersion;
        public event EventHandler OpenInventory;

        public AdminOverview()
        {
            Dock = DockStyle.Fill;
            BackColor = StockUi.Background;
            var root = StockUi.Table(1, 4);
            root.Padding = new Padding(12);
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 112));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Controls.Add(root);

            var header = StockUi.Table(3, 1);
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145));
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 165));
            var title = StockUi.Label("Inventory overview", 22, StockUi.Ink, true);
            header.Controls.Add(title, 0, 0);
            preview = StockUi.Button("Sample preview");
            preview.Click += delegate { sample = !sample; RefreshData(); };
            header.Controls.Add(preview, 1, 0);
            var manage = StockUi.Button("Stock & analytics");
            manage.Click += delegate { if (OpenInventory != null) OpenInventory(this, EventArgs.Empty); };
            header.Controls.Add(manage, 2, 0);
            root.Controls.Add(header, 0, 0);

            notice = StockUi.Label("", 10, StockUi.Ink, true);
            notice.Padding = new Padding(12, 0, 8, 0);
            notice.Margin = new Padding(4);
            root.Controls.Add(notice, 0, 1);

            var cards = StockUi.Table(4, 1);
            string[] labels = { "Catalog products", "Low stock", "Out of stock", "Stock not set" };
            Color[] colors = { StockUi.Blue, StockUi.Amber, StockUi.Red, StockUi.Muted };
            for (int i = 0; i < 4; i++)
            {
                cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
                var card = StockUi.Table(1, 2);
                card.BackColor = StockUi.Card;
                card.Margin = new Padding(4);
                card.Padding = new Padding(12, 4, 8, 4);
                card.RowStyles.Add(new RowStyle(SizeType.Percent, 38));
                card.RowStyles.Add(new RowStyle(SizeType.Percent, 62));
                card.Controls.Add(StockUi.Label(labels[i], 10, StockUi.Muted, false), 0, 0);
                values[i] = StockUi.Label("—", 22, colors[i], true);
                card.Controls.Add(values[i], 0, 1);
                cards.Controls.Add(card, i, 0);
            }
            root.Controls.Add(cards, 0, 2);

            var chartCard = StockUi.Table(1, 2);
            chartCard.BackColor = StockUi.Card;
            chartCard.Margin = new Padding(4, 10, 4, 4);
            chartCard.Padding = new Padding(10);
            chartCard.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            chartCard.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            chartCard.Controls.Add(StockUi.Label("Stock levels  ·  lowest first", 13, StockUi.Ink, true), 0, 0);
            chart = new StockChart();
            chartCard.Controls.Add(chart, 0, 1);
            root.Controls.Add(chartCard, 0, 3);
        }

        public async void RefreshData()
        {
            int version = ++refreshVersion;
            bool showSample = sample;
            preview.Text = sample ? "Return to live" : "Sample preview";
            try
            {
                var items = await Task.Run(() => InventoryData.Load());
                if (IsDisposed || version != refreshVersion) return;
                if (showSample)
                {
                    int[] quantities = { 0, 2, 12, 4, 26, 18, 8, 35 };
                    for (int i = 0; i < items.Count; i++)
                    {
                        items[i].Quantity = quantities[i % quantities.Length];
                        items[i].ReorderLevel = 5;
                    }
                }
                RenderItems(items);
            }
            catch (Exception error)
            {
                if (IsDisposed || version != refreshVersion) return;
                foreach (var value in values) value.Text = "—";
                notice.BackColor = Color.FromArgb(255, 225, 228);
                notice.Text = InventoryData.ErrorMessage(error);
                chart.Items = new List<StockItem>();
            }
        }

        private void RenderItems(List<StockItem> items)
        {
            int low = items.Count(i => i.Low);
            int empty = items.Count(i => i.Out);
            int unset = items.Count(i => !i.Quantity.HasValue);
            values[0].Text = items.Count.ToString();
            values[1].Text = low.ToString();
            values[2].Text = empty.ToString();
            values[3].Text = unset.ToString();
            notice.BackColor = low + empty > 0 ? Color.FromArgb(255, 231, 206) : Color.FromArgb(215, 232, 242);
            string names = String.Join(", ", items.Where(i => i.Low || i.Out).Take(3).Select(i => i.Name));
            notice.Text = (sample ? "SAMPLE PREVIEW  •  " : "") +
                (low + empty > 0 ? (low + empty) + " products need attention  ·  " + names :
                unset > 0 ? unset + " products need stock quantities. Open Stock & analytics to enter them." : "No low stock alerts.");
            chart.Items = items;
        }
    }

    internal sealed class AdminInventoryForm : Form
    {
        private readonly DataGridView grid;
        private readonly StockChart chart;
        private readonly NumericUpDown quantity;
        private readonly NumericUpDown level;
        private readonly Label status;
        private List<StockItem> items = new List<StockItem>();

        public AdminInventoryForm()
        {
            Text = "SINDROM | Stock & analytics";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(1120, 700);
            MinimumSize = new Size(760, 500);
            BackColor = StockUi.Background;
            Font = new Font("Segoe UI", 10);
            var root = StockUi.Table(1, 4);
            root.Padding = new Padding(16);
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));
            Controls.Add(root);
            var header = StockUi.Table(3, 1);
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170));
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170));
            header.Controls.Add(StockUi.Label("Stock & analytics", 22, StockUi.Ink, true), 0, 0);
            var print = StockUi.Button("Stock report");
            print.Click += delegate
            {
                ReportPrinter.PreviewTable(this, "Inventory stock report", "Current stock view", grid.DataSource as DataTable);
            };
            header.Controls.Add(print, 1, 0);
            var lowStock = StockUi.Button("Low stock report");
            lowStock.Click += delegate
            {
                var table = grid.DataSource as DataTable;
                if (table == null) { ReportPrinter.PreviewTable(this, "Low stock report", "", null); return; }
                var filtered = table.Clone();
                foreach (DataRow row in table.Rows)
                    if (Convert.ToString(row["Status"]) == "Low stock" || Convert.ToString(row["Status"]) == "Out of stock")
                        filtered.ImportRow(row);
                ReportPrinter.PreviewTable(this, "Low stock report", "Low and out-of-stock products", filtered);
            };
            header.Controls.Add(lowStock, 2, 0);
            root.Controls.Add(header, 0, 0);
            status = StockUi.Label("", 10, StockUi.Ink, true);
            status.Padding = new Padding(10, 0, 0, 0);
            status.BackColor = Color.FromArgb(215, 232, 242);
            root.Controls.Add(status, 0, 1);
            var body = StockUi.Table(2, 1);
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 57));
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 43));
            body.Margin = new Padding(0, 12, 0, 8);
            root.Controls.Add(body, 0, 2);
            grid = new DataGridView
            {
                Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false,
                AllowUserToDeleteRows = false, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = StockUi.Card, BorderStyle = BorderStyle.None,
                EnableHeadersVisualStyles = false, Margin = new Padding(0, 0, 8, 0)
            };
            grid.ColumnHeadersDefaultCellStyle.BackColor = StockUi.Navy;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = AdminWorkspaceView.SidebarColor;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            grid.DefaultCellStyle.SelectionBackColor = StockUi.Blue;
            grid.DefaultCellStyle.SelectionForeColor = Color.White;
            grid.RowTemplate.Height = 30;
            grid.SelectionChanged += delegate { SelectItem(); };
            body.Controls.Add(grid, 0, 0);
            var graph = StockUi.Table(1, 2);
            graph.BackColor = StockUi.Card;
            graph.Padding = new Padding(8);
            graph.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            graph.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            graph.Controls.Add(StockUi.Label("Stock levels  ·  lowest first", 12, StockUi.Ink, true), 0, 0);
            chart = new StockChart();
            graph.Controls.Add(chart, 0, 1);
            body.Controls.Add(graph, 1, 0);

            var editor = StockUi.Table(6, 1);
            editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            editor.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 92));
            editor.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80));
            editor.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112));
            editor.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80));
            editor.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
            editor.Controls.Add(StockUi.Label("Select a product to update stock", 10, StockUi.Muted, false), 0, 0);
            editor.Controls.Add(StockUi.Label("Quantity", 10, StockUi.Ink, true), 1, 0);
            quantity = new NumericUpDown { Dock = DockStyle.Fill, Maximum = 1000000, Margin = new Padding(5, 20, 5, 20) };
            editor.Controls.Add(quantity, 2, 0);
            editor.Controls.Add(StockUi.Label("Reorder level", 10, StockUi.Ink, true), 3, 0);
            level = new NumericUpDown { Dock = DockStyle.Fill, Maximum = 1000000, Value = 5, Margin = new Padding(5, 20, 5, 20) };
            editor.Controls.Add(level, 4, 0);
            var save = StockUi.Button("Save stock");
            save.Click += delegate { SaveSelected(); };
            editor.Controls.Add(save, 5, 0);
            root.Controls.Add(editor, 0, 3);
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                items = InventoryData.Load();
                var table = new DataTable();
                table.Columns.Add("ID", typeof(int));
                table.Columns.Add("Product", typeof(string));
                table.Columns.Add("Qty", typeof(string));
                table.Columns.Add("Status", typeof(string));
                foreach (var item in items)
                    table.Rows.Add(item.Id, item.Name, item.Quantity.HasValue ? item.Quantity.Value.ToString() : "—", item.Status);
                grid.DataSource = table;
                chart.Items = items;
                status.Text = items.Count(i => i.Low || i.Out) + " products need attention  ·  " +
                    items.Count(i => !i.Quantity.HasValue) + " quantities not set";
            }
            catch (Exception error) { status.Text = InventoryData.ErrorMessage(error); }
        }

        private StockItem SelectedItem()
        {
            if (grid.CurrentRow == null || grid.CurrentRow.Cells["ID"].Value == null) return null;
            int id = Convert.ToInt32(grid.CurrentRow.Cells["ID"].Value);
            return items.FirstOrDefault(i => i.Id == id);
        }

        private void SelectItem()
        {
            var item = SelectedItem();
            if (item == null || quantity == null || level == null) return;
            quantity.Value = Math.Min(quantity.Maximum, item.Quantity.GetValueOrDefault());
            level.Value = Math.Min(level.Maximum, item.ReorderLevel);
        }

        private void SaveSelected()
        {
            var item = SelectedItem();
            if (item == null) { status.Text = "Select a product first."; return; }
            try
            {
                InventoryData.Save(item.Id, (int)quantity.Value, (int)level.Value);
                LoadData();
            }
            catch (Exception error) { status.Text = InventoryData.ErrorMessage(error); }
        }
    }
}

namespace PMS
{
    internal sealed class AdminWorkspaceView : UserControl
    {
        internal static readonly Color Canvas = Color.FromArgb(228, 234, 237);
        internal static readonly Color PanelColor = Color.FromArgb(246, 249, 250);
        internal static readonly Color SidebarColor = Color.FromArgb(20, 40, 55);
        internal static readonly Color Accent = Color.FromArgb(0, 119, 126);
        internal static readonly Color InkColor = Color.FromArgb(27, 46, 60);
        private readonly AdminOverview overview;
        private readonly Dictionary<string, Action> actions;
        private readonly Label pending;
        private readonly List<Button> navigation = new List<Button>();
        private readonly TableLayoutPanel main;
        private readonly TableLayoutPanel quick;
        private readonly WorkspaceSection section;
        private readonly Label bannerTitle;

        public AdminWorkspaceView(Dictionary<string, Action> actions, Action settings, Action back)
        {
            this.actions = actions;
            Dock = DockStyle.Fill;
            BackColor = Canvas;
            Font = new Font("Segoe UI", 10);
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = Padding.Empty, Padding = Padding.Empty };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 238));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            Controls.Add(layout);

            var sidebar = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, BackColor = SidebarColor, Padding = new Padding(12), Margin = Padding.Empty };
            sidebar.RowStyles.Add(new RowStyle(SizeType.Absolute, 86));
            sidebar.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));
            sidebar.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            sidebar.RowStyles.Add(new RowStyle(SizeType.Absolute, 92));
            layout.Controls.Add(sidebar, 0, 0);
            var brand = new Label { Text = "SINDROM\nAdmin workspace", Dock = DockStyle.Fill, ForeColor = Color.White,
                Font = new Font("Segoe UI", 16, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(8, 0, 0, 0) };
            sidebar.Controls.Add(brand, 0, 0);
            sidebar.Controls.Add(new Label { Text = "WORKSPACE", Dock = DockStyle.Fill, ForeColor = Color.FromArgb(145, 181, 192),
                Font = new Font("Segoe UI", 9, FontStyle.Bold), Padding = new Padding(8, 0, 0, 0), TextAlign = ContentAlignment.MiddleLeft }, 0, 1);
            var nav = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false,
                AutoScroll = true, BackColor = SidebarColor, Margin = Padding.Empty };
            sidebar.Controls.Add(nav, 0, 2);
            string[] names = { "Overview", "Stock & analytics", "Expiry (Medicines)", "Sales (legacy)", "Products", "Employees", "Departments", "Payroll", "Reviews", "Contact inbox", "Store profile" };
            foreach (string name in names)
            {
                var button = NavButton(name, name == "Overview");
                button.Click += delegate
                {
                    SelectSection(name);
                };
                navigation.Add(button);
                nav.Controls.Add(button);
            }
            nav.Resize += delegate
            {
                foreach (var button in navigation) button.Width = Math.Max(120, nav.ClientSize.Width - 8);
            };
            var footer = new Panel { Dock = DockStyle.Fill, BackColor = SidebarColor };
            var settingsButton = NavButton("More settings", false);
            settingsButton.Dock = DockStyle.Top; settingsButton.Click += delegate { settings(); };
            var backButton = NavButton("Back to home", false);
            backButton.Dock = DockStyle.Bottom; backButton.Click += delegate { back(); };
            footer.Controls.Add(settingsButton); footer.Controls.Add(backButton);
            sidebar.Controls.Add(footer, 0, 3);

            main = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, BackColor = Canvas,
                Padding = new Padding(18), Margin = Padding.Empty };
            main.RowStyles.Add(new RowStyle(SizeType.Absolute, 78));
            main.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            main.RowStyles.Add(new RowStyle(SizeType.Absolute, 106));
            layout.Controls.Add(main, 1, 0);
            var banner = new Panel { Dock = DockStyle.Fill, BackColor = SidebarColor, Margin = new Padding(4, 2, 4, 8) };
            bannerTitle = new Label { Text = "Operations dashboard", Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.White, AutoSize = true, Location = new Point(16, 4) };
            banner.Controls.Add(bannerTitle);
            pending = new Label { Text = "Live inventory and store activity", ForeColor = Color.FromArgb(175, 215, 218),
                AutoSize = true, Location = new Point(18, 42), Font = new Font("Segoe UI", 10) };
            banner.Controls.Add(pending);
            main.Controls.Add(banner, 0, 0);
            overview = new AdminOverview { Margin = new Padding(0) };
            overview.OpenInventory += delegate { if (this.actions.ContainsKey("Stock & analytics")) this.actions["Stock & analytics"](); RefreshSummary(); };
            var content = new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty, BackColor = Canvas };
            main.Controls.Add(content, 0, 1);
            content.Controls.Add(overview);
            section = new WorkspaceSection { Visible = false };
            content.Controls.Add(section);
            quick = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1, BackColor = Canvas, Margin = Padding.Empty };
            string[] shortcuts = { "Products", "Employees", "Reviews", "Store profile" };
            foreach (string name in shortcuts)
            {
                quick.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
                var button = new Button { Text = name, Dock = DockStyle.Fill, BackColor = PanelColor, ForeColor = InkColor,
                    Font = new Font("Segoe UI", 11, FontStyle.Bold), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand, Margin = new Padding(4, 10, 4, 4) };
                button.FlatAppearance.BorderColor = Color.FromArgb(198, 213, 218);
                button.FlatAppearance.MouseOverBackColor = Color.FromArgb(213, 237, 236);
                button.Click += delegate { SelectSection(name); };
                quick.Controls.Add(button, quick.Controls.Count, 0);
            }
            main.Controls.Add(quick, 0, 2);
            RefreshSummary();
        }

        private void SelectSection(string name)
        {
            bool isOverview = name == "Overview";
            foreach (var button in navigation)
            {
                bool selected = button.Text == name;
                button.BackColor = selected ? Accent : SidebarColor;
                button.Font = new Font("Segoe UI", 10, selected ? FontStyle.Bold : FontStyle.Regular);
            }
            overview.Visible = isOverview;
            section.Visible = !isOverview;
            if (isOverview) overview.BringToFront(); else section.BringToFront();
            quick.Visible = isOverview;
            main.RowStyles[2].Height = isOverview ? 106 : 0;
            bannerTitle.Text = isOverview ? "Operations dashboard" : name;
            if (isOverview) RefreshSummary();
            else
            {
                pending.Text = WorkspaceSection.Description(name);
                if (name == "Expiry (Medicines)" || name == "Sales (legacy)") { section.LoadSection(name, null); return; }
                section.LoadSection(name, delegate
                {
                    if (actions.ContainsKey(name)) actions[name]();
                    section.RefreshData();
                    RefreshSummary();
                });
            }
        }

        private static Button NavButton(string text, bool selected)
        {
            var button = new Button { Text = text, UseMnemonic = false, Width = 204, Height = 40, Margin = new Padding(0, 2, 0, 2),
                FlatStyle = FlatStyle.Flat, BackColor = selected ? Accent : SidebarColor, ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(12, 0, 0, 0), Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 10, selected ? FontStyle.Bold : FontStyle.Regular) };
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(34, 66, 80);
            return button;
        }

        private int summaryVersion;

        public async void RefreshSummary()
        {
            overview.RefreshData();
            if (!overview.Visible) return;
            int version = ++summaryVersion;
            pending.Text = "Loading store activity...";
            try
            {
                int count = await Task.Run(() => Convert.ToInt32(InformationData.Read("SELECT COUNT(*) FROM dbo.SiteReviews WHERE IsApproved=0").Rows[0][0]));
                if (IsDisposed || version != summaryVersion || !overview.Visible) return;
                pending.Text = count + " reviews awaiting approval";
            }
            catch (Exception) { if (!IsDisposed && version == summaryVersion && overview.Visible) pending.Text = "Store activity unavailable"; }
        }
    }
}
namespace PMS
{
    internal sealed class WorkspaceSection : UserControl
    {
        private readonly DataGridView grid;
        private readonly TextBox search;
        private readonly Label count;
        private readonly Button open;
        private DataTable data;
        private string current;
        private int refreshVersion;

        private static readonly Dictionary<string, string> Queries = new Dictionary<string, string>
        {
            { "Stock & analytics", "SELECT pName AS [Product], StockQuantity AS [Quantity], ReorderLevel AS [Reorder level] FROM dbo.mProduct ORDER BY pName" },
            { "Expiry (Medicines)", "SELECT MedicineName AS [Product], Category, ExpiryDate AS [Expiry date], Quantity, CASE WHEN ExpiryDate < CAST(GETDATE() AS date) THEN 'Expired' ELSE 'Due within 30 days' END AS [Status] FROM dbo.Medicines WHERE ExpiryDate IS NOT NULL AND ExpiryDate <= DATEADD(day, 30, CAST(GETDATE() AS date)) ORDER BY ExpiryDate, MedicineName" },
            { "Sales (legacy)", "SELECT pName AS [Product], CAST(price AS decimal(12,2)) AS [Unit price (BDT)], pStatus AS [Status] FROM dbo.ProductTable WHERE pStatus=N'Order placed' ORDER BY pName" },
            { "Products", "SELECT pID AS [ID], pName AS [Product], Price AS [Price (BDT)], CatalogCategory AS [Category] FROM dbo.mProduct ORDER BY pName" },
            { "Employees", "SELECT FullName AS [Name], DepartmentId AS [Department ID], JoiningDate AS [Joined], DailySalary AS [Daily salary] FROM dbo.Employees WHERE IsActive=1 ORDER BY FullName" },
            { "Departments", "SELECT DepartmentId AS [ID], DepartmentName AS [Department] FROM dbo.Departments ORDER BY DepartmentName" },
            { "Payroll", "SELECT e.FullName AS [Employee], s.Period AS [Period], s.Attendance AS [Attendance], s.Amount AS [Amount], s.PaymentDate AS [Payment date] FROM dbo.Salaries s LEFT JOIN dbo.Employees e ON e.EmployeeId=s.EmployeeId ORDER BY s.PaymentDate DESC" },
            { "Reviews", "SELECT DisplayName AS [Name], Rating, Comment, CreatedAt AS [Submitted UTC], IsApproved AS [Published] FROM dbo.SiteReviews ORDER BY CreatedAt DESC" },
            { "Contact inbox", "SELECT name AS [Name], email AS [Email], message AS [Message] FROM dbo.ContactsTable" },
            { "Store profile", "SELECT Address AS [Address], PhonePrimary AS [Primary phone], PhoneSecondary AS [Secondary phone], Email FROM dbo.StoreProfile WHERE Id=1" }
        };

        public static string Description(string name)
        {
            switch (name)
            {
                case "Stock & analytics": return "Monitor quantities and update reorder levels";
                case "Expiry (Medicines)": return "Expired and upcoming 30-day entries from the separate Medicines table";
                case "Sales (legacy)": return "Placed item rows from ProductTable · no order dates or grouping available";
                case "Products": return "Browse the pharmacy catalog and manage products";
                case "Employees": return "View active staff and open employee management";
                case "Departments": return "View and manage pharmacy departments";
                case "Payroll": return "Review payment records and manage payroll";
                case "Reviews": return "Review feedback and publish approved submissions";
                case "Contact inbox": return "Read messages sent through the storefront";
                case "Store profile": return "Update branch details and location photo";
                default: return "";
            }
        }

        public WorkspaceSection()
        {
            Dock = DockStyle.Fill;
            BackColor = AdminWorkspaceView.PanelColor;
            Padding = new Padding(16);
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Margin = Padding.Empty };
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            Controls.Add(layout);
            var toolbar = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2,
                AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Margin = Padding.Empty, Padding = new Padding(0, 0, 0, 10) };
            toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            toolbar.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            toolbar.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            var searchLabel = new Label { Text = "Search records", AutoSize = true, ForeColor = AdminWorkspaceView.InkColor,
                Margin = new Padding(0, 0, 0, 4), Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            search = new TextBox { Dock = DockStyle.Fill, Margin = new Padding(0, 2, 12, 2), Font = new Font("Segoe UI", 11),
                AccessibleName = "Search records" };
            open = new Button { Text = "Open management", Dock = DockStyle.Fill, FlatStyle = FlatStyle.Flat,
                BackColor = AdminWorkspaceView.Accent, ForeColor = Color.White, Cursor = Cursors.Hand,
                AutoSize = true, Padding = new Padding(12, 4, 12, 4), Margin = new Padding(0, 2, 0, 2) };
            open.FlatAppearance.BorderSize = 0;
            toolbar.Controls.Add(searchLabel, 0, 0);
            toolbar.Controls.Add(search, 0, 1);
            toolbar.Controls.Add(open, 1, 0);
            toolbar.SetRowSpan(open, 2);
            layout.Controls.Add(toolbar, 0, 0);
            grid = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false,
                AllowUserToDeleteRows = false, RowHeadersVisible = false, MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = AdminWorkspaceView.PanelColor, BorderStyle = BorderStyle.None,
                EnableHeadersVisualStyles = false, GridColor = Color.FromArgb(213, 224, 227) };
            grid.ColumnHeadersDefaultCellStyle.BackColor = AdminWorkspaceView.SidebarColor;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersHeight = 36;
            grid.RowTemplate.Height = 32;
            grid.DefaultCellStyle.BackColor = AdminWorkspaceView.PanelColor;
            grid.DefaultCellStyle.ForeColor = AdminWorkspaceView.InkColor;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(208, 234, 232);
            grid.DefaultCellStyle.SelectionForeColor = AdminWorkspaceView.InkColor;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(237, 243, 245);
            grid.DataBindingComplete += delegate
            {
                foreach (DataGridViewColumn column in grid.Columns)
                {
                    string title = column.HeaderText;
                    column.FillWeight = title == "ID" ? 35 : title == "Product" || title == "Comment" || title == "Message" || title == "Address" ? 160 :
                        title == "Price (BDT)" || title == "Quantity" || title == "Rating" ? 65 : 100;
                }
            };
            layout.Controls.Add(grid, 0, 1);
            count = new Label { Dock = DockStyle.Fill, AutoSize = true, Padding = new Padding(0, 8, 0, 2), ForeColor = AdminWorkspaceView.InkColor, TextAlign = ContentAlignment.MiddleLeft };
            layout.Controls.Add(count, 0, 2);
            search.TextChanged += delegate { Filter(); };
        }

        private Action openAction;
        public void LoadSection(string name, Action action)
        {
            current = name;
            openAction = action;
            search.Clear();
            open.Visible = action != null || name == "Expiry (Medicines)" || name == "Sales (legacy)";
            open.Text = name == "Expiry (Medicines)" || name == "Sales (legacy)" ? "Print report" : name == "Contact inbox" ? "Open inbox" : name == "Store profile" ? "Edit profile" : "Open management";
            open.Click -= OpenClicked;
            open.Click += OpenClicked;
            RefreshData();
        }

        private void OpenClicked(object sender, EventArgs e)
        {
            if (current == "Expiry (Medicines)")
            {
                ReportPrinter.PreviewTable(this, "Medicine expiry report", "Medicines table · expired and due within 30 days", grid.DataSource as DataTable);
                return;
            }
            if (current == "Sales (legacy)")
            {
                ReportPrinter.PreviewTable(this, "Legacy sales report", "Placed item rows · ProductTable", grid.DataSource as DataTable, "Unit price (BDT)");
                return;
            }
            if (openAction != null) openAction();
        }

        public async void RefreshData()
        {
            if (current == null) return;
            int version = ++refreshVersion;
            string query = Queries[current];
            data = null;
            grid.DataSource = null;
            open.Enabled = false;
            count.Text = "Loading records...";
            try
            {
                DataTable loaded = await Task.Run(() => InformationData.Read(query));
                if (IsDisposed || version != refreshVersion) return;
                data = loaded;
                open.Enabled = true;
                Filter();
            }
            catch (Exception)
            {
                if (IsDisposed || version != refreshVersion) return;
                data = null;
                open.Enabled = openAction != null;
                grid.DataSource = null;
                count.Text = "Unable to load this section. Check the database connection.";
            }
        }

        private void Filter()
        {
            if (data == null) return;
            string term = search.Text.Trim();
            var result = data.Clone();
            foreach (DataRow row in data.Rows)
            {
                if (term.Length == 0 || row.ItemArray.Any(value => Convert.ToString(value).IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0))
                    result.ImportRow(row);
            }
            grid.DataSource = result;
            count.Text = "Search records  ·  " + result.Rows.Count + " of " + data.Rows.Count + " records";
        }
    }
}
