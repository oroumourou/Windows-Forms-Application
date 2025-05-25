using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Employer_MS
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void guna2CircleButton1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void clearbtn_Click(object sender, EventArgs e)
        {
            this.admintb.Text = "";
            this.passwordtb.Text = "";
        }

        private void loginbtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (admintb.Text == "Admin" && passwordtb.Text == "Password")
                {
                    Employees emp = new Employees();
                    emp.Show();
                    this.Hide();
                }

                else
                {
                    MessageBox.Show("Admin or Password is incorrect", "Login", MessageBoxButtons.OK,MessageBoxIcon.Error);
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
