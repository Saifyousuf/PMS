using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PMS
{
    public partial class Splash : ModernForm
    {
        public Splash()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            Color brandBackground = Color.FromArgb(39, 49, 61);
            BackColor = brandBackground;
            pictureBox1.BackColor = brandBackground;
            panel1.BackColor = ModernTheme.Primary;
            progressBar1.ForeColor = ModernTheme.Primary;
        }

        private void Splash_Load(object sender, EventArgs e)
        {
            timer1.Interval = 50;
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();
            using (Home frm = new Home())
            {
                Hide();
                frm.ShowDialog();
            }
            Close();
        }
    }
}
