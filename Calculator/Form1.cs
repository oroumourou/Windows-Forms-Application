using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void add_Click(object sender, EventArgs e)
        {
            int nbr1 = int.Parse(nb1.Text);
            int nbr2 = int.Parse(nb2.Text);

            int result = nbr1 + nbr2;

            MessageBox.Show(nbr1 + " + " + nbr2 + " = " + result.ToString(),"Addition",MessageBoxButtons.OK,MessageBoxIcon.Information);
        }
    }
}
