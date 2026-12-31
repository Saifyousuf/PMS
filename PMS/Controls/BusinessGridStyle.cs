using System.Drawing;
using System.Windows.Forms;

namespace PMS
{
    internal static class BusinessGridStyle
    {
        public static void Apply(DataGridView grid)
        {
            grid.EnableHeadersVisualStyles = false;
            grid.BackgroundColor = Color.FromArgb(246, 249, 250);
            grid.GridColor = Color.FromArgb(213, 224, 227);
            grid.BorderStyle = BorderStyle.None;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(20, 40, 55);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            grid.DefaultCellStyle.BackColor = Color.FromArgb(246, 249, 250);
            grid.DefaultCellStyle.ForeColor = Color.FromArgb(27, 46, 60);
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 119, 126);
            grid.DefaultCellStyle.SelectionForeColor = Color.White;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(237, 243, 245);
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            grid.AllowUserToResizeColumns = false;
            grid.RowHeadersVisible = false;
            grid.ColumnHeadersVisible = true;
        }
    }
}
