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

namespace EmployeeAttendance
{
    public partial class Employee : Form
    {
        public Employee()
        {
            InitializeComponent();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            dateTimePicker1.CustomFormat = "dd/MM/yyyy";
        }

        private void dateTimePicker1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Back)
            {
                dateTimePicker1.CustomFormat = "";
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-813DV0I\SQLEXPRESS;Initial Catalog=empattenddb;Integrated Security=True;");

            con.Open();

            SqlCommand cnn = new SqlCommand("insert into emptab values(@id,@name,@position,@status,@datecreated)", con);

            cnn.Parameters.AddWithValue("@Id", int.Parse(textBox1.Text));

            cnn.Parameters.AddWithValue("@Name", textBox2.Text);

            cnn.Parameters.AddWithValue("@Position",textBox3.Text);

            cnn.Parameters.AddWithValue("@Status", textBox4.Text);

            cnn.Parameters.AddWithValue("@DateCreated", dateTimePicker1.Value);

            cnn.ExecuteNonQuery();

            con.Close();

            MessageBox.Show("Record Saved Successfully","Save",MessageBoxButtons.OK,MessageBoxIcon.Information);

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-813DV0I\SQLEXPRESS;Initial Catalog=empattenddb;Integrated Security=True;Encrypt=True;");
            con.Open();
            SqlCommand cnn = new SqlCommand("select * from emptab",con);
            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();
            da.Fill(table);
            dataGridView1.DataSource = table;

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var m = MessageBox.Show("Etes vous sûr de vouloir le supprimer ?","Delete",MessageBoxButtons.YesNo,MessageBoxIcon.Asterisk);

            if (m == DialogResult.Yes)
            {
                SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-813DV0I\SQLEXPRESS;Initial Catalog=empattenddb;Integrated Security=True;");

                con.Open();
                SqlCommand cnn = new SqlCommand("delete from emptab where id = @id", con);

                cnn.Parameters.AddWithValue("@Id", int.Parse(textBox1.Text));

                cnn.ExecuteNonQuery();

                con.Close();

                MessageBox.Show("Record Deleted Successfully", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }

        }

        private void Employee_Load(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-813DV0I\SQLEXPRESS;Initial Catalog=empattenddb;Integrated Security=True;");
            con.Open();
            SqlCommand cnn = new SqlCommand("select * from emptab", con);
            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();
            da.Fill(table);
            dataGridView1.DataSource = table;
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
