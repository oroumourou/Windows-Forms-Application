using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Employee_MS
{
    public partial class Home : Form
    {
        public Home()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
            this.Hide();
        }

        private void LoginBtn_Click(object sender, EventArgs e)
        {
            Employee em = new Employee();
            em.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            view v = new view();
            v.Show();
            this.Hide();
        }

        private void salarybtn_Click(object sender, EventArgs e)
        {
            salary slr = new salary();
            slr.Show();
            this.Hide();
        }
    }
}
