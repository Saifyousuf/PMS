using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PMS
{
    internal sealed class CatalogCardPanel : TableLayoutPanel
    {
        public CatalogCardPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (Width < 24 || Height < 24) return;
            var bounds = new Rectangle(0, 0, Width - 1, Height - 1);
            const int diameter = 18;
            using (var path = new GraphicsPath())
            using (var pen = new Pen(Color.FromArgb(192, 207, 215)))
            {
                path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
                path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
                path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
                path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
                path.CloseFigure();
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.DrawPath(pen, path);
            }
        }
    }
}
