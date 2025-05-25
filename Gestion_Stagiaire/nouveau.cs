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

namespace Gestion_Stagiaire
{
    public partial class nouveau : Form
    {
        public nouveau()
        {
            InitializeComponent();
            CB();
        }

        readonly SqlConnection Con = new SqlConnection(connectionString: @"Data Source=DESKTOP-813DV0I\SQLEXPRESS;Initial Catalog=""Gestion Stagiaire"";Integrated Security=True;");

        private void DisplayEmp()
        {
            try
            {
                Con.Open();
                string Query = "select * from Stagiaire";
                SqlDataAdapter sda = new SqlDataAdapter(Query, Con);
                SqlCommandBuilder builder = new SqlCommandBuilder();
                var ds = new DataSet();
                sda.Fill(ds);
                //dataGridView1.DataSource = ds.Tables[0];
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

        private void newlogin_Load(object sender, EventArgs e)
        {
            DisplayEmp();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            stagiaire sta = new stagiaire();
            sta.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (idtb.Text == " " || nomtb.Text == " " || addtb.Text == " " || prenomtb.Text == " " || agetb.Text == " " || emailtb.Text == " " || contacttb.Text == " " || ecoletb.Text == " " || universitecb.Text == " " || filieretb.Text == " ")
                {
                    MessageBox.Show(" Veuillez remplir tout les champs", "Enregistrer",MessageBoxButtons.OK,MessageBoxIcon.Error);
                }
                else
                {
                    Con.Open();
                    string query = "insert into Stagiaire values('" + idtb.Text + "', '" + nomtb.Text + "', '" + prenomtb.Text + "', '" + agetb.Text + "', '" + emailtb.Text + "', '" + contacttb.Text + "' ,'" + addtb.Text + "', '" + universitecb.SelectedItem.ToString() + "', '" + ecoletb.Text + "' , '" + filieretb.Text + "' ,'" + annecb.SelectedItem.ToString() + "', '" + soutenancecb.SelectedItem.ToString() + "', '" + typecb.SelectedItem.ToString() + "' , '" + durecb.SelectedItem.ToString() + "', '" + dateTimePicker1.Value.Date + "', '" + dateTimePicker2.Value.Date + "')";
                    SqlCommand cmd = new SqlCommand(query, Con);
                    cmd.ExecuteNonQuery();
                    Con.Close();
                    MessageBox.Show("Stagiaire enregistrer");
                    DisplayEmp();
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

        private void CB()
        {
            this.universitecb.SelectedIndex = 0;
            this.annecb.SelectedIndex = 0;
            this.soutenancecb.SelectedIndex = 0;
            this.typecb.SelectedIndex = 0;
            this.durecb.SelectedIndex = 0;

        }

        private void button2_Click(object sender, EventArgs e)
        {
            idtb.Text = " ";
            nomtb.Text = " ";
            prenomtb.Text = " ";
            agetb.Text = " ";
            contacttb.Text = " ";
            addtb.Text = " ";
            filieretb.Text = " ";
            emailtb.Text = " ";
            ecoletb.Text = " ";
            CB();

        }
    }
}
