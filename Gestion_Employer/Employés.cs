using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Gestion_Employer
{
    public partial class Employés : Form
    {
        public Employés()
        {
            InitializeComponent();
        }

        SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-813DV0I\SQLEXPRESS;Initial Catalog=employerdb;Integrated Security=True;");

        private void Employés_Load(object sender, EventArgs e)
        {
            BindData();
        }

        void BindData()
        {
            SqlCommand cnn = new SqlCommand("Select * from emptab", con);

            SqlDataAdapter da = new SqlDataAdapter(cnn);

            DataTable table = new DataTable();

            da.Fill(table);

            dataGridView1.DataSource = table;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            con.Open();

            SqlCommand cnn = new SqlCommand("Insert into emptab(id,nom,prenom,age,email,contact,poste,salaire) values(@id,@nom,@prenom,@age,@email,@contact,@poste,@salaire)", con);

            cnn.Parameters.AddWithValue("@Id", int.Parse(textBox1.Text));

            cnn.Parameters.AddWithValue("@Nom", textBox2.Text);

            cnn.Parameters.AddWithValue("@Prenom", textBox3.Text);

            cnn.Parameters.AddWithValue("@Age", int.Parse(textBox4.Text));

            cnn.Parameters.AddWithValue("@Email", textBox5.Text);

            cnn.Parameters.AddWithValue("@Contact", textBox6.Text);

            cnn.Parameters.AddWithValue("@Poste", textBox7.Text);

            cnn.Parameters.AddWithValue("@Salaire", int.Parse(textBox8.Text));


            cnn.ExecuteNonQuery();

            con.Close();

            BindData();


        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            textBox8.Text = "";
            textBox7.Text = "";
            textBox6.Text = "";
            textBox5.Text = "";


        }

        private void button3_Click(object sender, EventArgs e)
        {

            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-813DV0I\SQLEXPRESS;Initial Catalog=employerdb;Integrated Security=True;");

            con.Open();

            SqlCommand cnn = new SqlCommand("Delete emptab where id = @id", con);

            cnn.Parameters.AddWithValue("@Id", int.Parse(textBox1.Text));

            cnn.ExecuteNonQuery();

            con.Close();

            MessageBox.Show("Employer supprimer!!!");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }
    }
}
