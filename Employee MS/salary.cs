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

namespace Employee_MS
{
    public partial class salary : Form
    {
        public salary()
        {
            InitializeComponent();
        }

        readonly SqlConnection Con = new SqlConnection(connectionString: @"Data Source = (LocalDB)\MSSQLLocalDB; AttachDbFilename=C:\Users\oroum\OneDrive\Documents\EMS.mdf;Integrated Security = True; Connect Timeout = 30");

        public void Chargement()
        {
            try
            {
                if (idtb.Text == ""|| positiontb.Text == "" || nametb.Text == "" || workdtb.Text == "")
                {
                    MessageBox.Show("Vous devez remplir tout les champs !!!", "Calcul", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                else
                {
                    Con.Open();
                    string query = "select * from ETB where Id = @Id";
                    SqlCommand cmd = new SqlCommand(query, Con);
                    cmd.Parameters.AddWithValue("@Id", idtb.Text);
                    DataTable dt = new DataTable();
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    sda.Fill(dt);
                    foreach (DataRow dr in dt.Rows)
                    {
                        nametb.Text = dr["Name"].ToString();
                        positiontb.Text = dr["Pos"].ToString();
                    }
               
                }
                Con.Close();
            }

            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void homeBtn_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            home.Show();
            this.Hide();
        }

        private void calculBtn_Click(object sender, EventArgs e)
        {

        }

        private void resetBtn_Click(object sender, EventArgs e)
        {
            nametb.Text = "";
            idtb.Text = "";
            positiontb.Text = "";
            workdtb.Text = "";
        }

        int Dailybase;
        int total;

        private void View_Click(object sender, EventArgs e)
        {
            if (idtb.Text == "")
            {
                MessageBox.Show("Veuillez entrer un Id valide!!!!", "View", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            else if (workdtb.Text == ""|| Convert.ToInt32(workdtb.Text) > 30)
            {
                MessageBox.Show("La date doit être égale à 30 jours", "View", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            else
            {
                if (positiontb.Text == "Manager")
                {
                    Dailybase = 1200;
                }

                else if (positiontb.Text == "Senior Developper")
                {
                    Dailybase = 1000;
                }

                else if (positiontb.Text == "Junior Developper")
                {
                    Dailybase = 950;
                }

                else
                {
                    Dailybase = 850;
                }

                total = Dailybase * Convert.ToInt32(workdtb.Text);

                salaire.Text = "Id : " +idtb.Text+ "\n"  + "Name : " +nametb.Text+"\n"+ "Position : " +positiontb.Text+ "\n" +"Salary = "+total;
            }
        }
    }
}
