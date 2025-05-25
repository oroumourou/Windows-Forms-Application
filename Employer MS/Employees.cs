using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Employer_MS
{
    public partial class Employees : Form
    {
        public Employees()
        {
            InitializeComponent();
        }
        readonly SqlConnection Con = new SqlConnection(connectionString: @"Data Source=DESKTOP-813DV0I\SQLEXPRESS;Initial Catalog=""Employer MS"";Integrated Security=True; ");

        private void DisplayEmployer()
        {
            try
            {
                Con.Open();
                string Query = "select * from EMPMS";
                SqlDataAdapter sda = new SqlDataAdapter(Query, Con);
                SqlCommandBuilder builder = new SqlCommandBuilder();
                var ds = new DataSet();
                sda.Fill(ds);
                Con.Close();
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            finally
            {
                Con.Close();
            }
        }

        private void exitbtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void guna2Button5_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void ajouterbtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (idtb.Text == ""|| nomtb.Text == ""|| prénomtb.Text == ""|| emailtb.Text == ""|| contacttb.Text == ""|| adressetb.Text == "")
                {
                    MessageBox.Show("Vous devez remplir tous le champs","Ajouter",MessageBoxButtons.OK,MessageBoxIcon.Error);
                }

                else
                {
                    Con.Open();
                    string Query = "insert into EMPMS values ('" + idtb.Text + "','" + nomtb.Text + "','" + prénomtb.Text + "','" + sexecb.SelectedItem.ToString() + "','" + emailtb.Text + "','" + contacttb.Text + "','" + adressetb.Text + "','" + educationcb.SelectedItem.ToString() + "','" + positioncb.SelectedItem.ToString() + "' )";
                    SqlCommand cmd = new SqlCommand(Query, Con);
                    cmd.ExecuteNonQuery();
                    Con.Close();
                    MessageBox.Show("Employer Ajouter avec succès", "Ajouter", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DisplayEmployer();
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            finally
            {
                Con.Close();
            }
        }
    }
}
