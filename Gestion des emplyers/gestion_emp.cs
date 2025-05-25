using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gestion_des_emplyers
{
    public partial class gestion_emp : Form
    {
        public gestion_emp()
        {
            InitializeComponent();
        }

      
        private void guna2CircleButton1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void secrétariat_Click(object sender, EventArgs e)
        {
            secretariat scr = new secretariat();
            scr.Show();
            this.Hide();
        }

        private void compta_Click(object sender, EventArgs e)
        {
            comptabilité compt = new comptabilité();
            compt.Show();
            this.Hide();
        }

        private void info_Click(object sender, EventArgs e)
        {
            informatique info = new informatique();
            info.Show();
            this.Hide();
        }

        private void retour_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
            this.Hide();
        }

    }
}
