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
    public partial class view : Form
    {
        public view()
        {
            InitializeComponent();
        }

        readonly SqlConnection Con = new SqlConnection(connectionString: @"Data Source = (LocalDB)\MSSQLLocalDB; AttachDbFilename=C:\Users\oroum\OneDrive\Documents\EMS.mdf;Integrated Security = True; Connect Timeout = 30");

        public void Chargement()
        {
            try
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
                    idl.Text = dr["Id"].ToString();
                    namel.Text = dr["Name"].ToString();
                    addressl.Text = dr["Ad"].ToString();
                    positionl.Text = dr["Pos"].ToString();
                    dobl.Text = dr["Dob"].ToString();
                    phonel.Text = dr["Phone"].ToString();
                    genderl.Text = dr["Gen"].ToString();
                    educationl.Text = dr["Edu"].ToString();
                }
                Con.Close();
            }

            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void searchBtn_Click(object sender, EventArgs e)
        {
            Chargement();
        }

        private void resetBtn_Click(object sender, EventArgs e)
        {
            this.idtb.Text = "";
            this.idl.Text = "";
            this.namel.Text = "";
            this.addressl.Text = "";
            this.positionl.Text = "";
            this.dobl.Text = "";
            this.phonel.Text = "";
            this.genderl.Text = "";
            this.educationl.Text = "";
        }

        private void backBtn_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            home.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
