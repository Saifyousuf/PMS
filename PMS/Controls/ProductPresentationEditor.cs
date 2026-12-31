using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace PMS
{
    internal sealed class ProductPresentationEditor : InformationPage
    {
        public ProductPresentationEditor(int id, string name) : base("Product card settings", name)
        {
            var card = Card(255);
            card.Controls.Add(Heading("Pack size and special offer", 18, 12));
            var size = Field(card, "Pack size as printed on the package", 50, 50);
            var active = new CheckBox { Text = "Show as a special offer", Location = new Point(18, 112), AutoSize = true };
            card.Controls.Add(active);
            card.Controls.Add(Copy("Discount (%)", 18, 145, 130, 25));
            var percent = new NumericUpDown { Location = new Point(145, 142), Width = 95, Minimum = 0, Maximum = 99, DecimalPlaces = 2 };
            card.Controls.Add(percent);
            var save = ActionButton("Save settings"); save.Location = new Point(18, 190); card.Controls.Add(save);
            try
            {
                var table = CatalogPresentationData.Read(id);
                if (table.Rows.Count > 0)
                {
                    size.Text = Convert.ToString(table.Rows[0]["PackSize"]);
                    if (table.Rows[0]["DiscountPercent"] != DBNull.Value) percent.Value = Convert.ToDecimal(table.Rows[0]["DiscountPercent"]);
                    active.Checked = Convert.ToBoolean(table.Rows[0]["OfferActive"]);
                }
            }
            catch (Exception ex) { InformationData.Error(this, ex); save.Enabled = false; }
            save.Click += delegate
            {
                try
                {
                    CatalogPresentationData.Save(id, size.Text, percent.Value, active.Checked);
                    DialogResult = DialogResult.OK; Close();
                }
                catch (Exception ex) { MessageBox.Show(this, ex.Message, "Settings not saved", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            };
        }
    }
}
