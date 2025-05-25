using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Employee_MS
{
    public partial class Employee : Form
    {
        public Employee()
        {
            InitializeComponent(); 
            DisplayEmp();
            Chargement();
        }

        readonly SqlConnection Con = new SqlConnection(connectionString : @"Data Source = (LocalDB)\MSSQLLocalDB; AttachDbFilename=C:\Users\oroum\OneDrive\Documents\EMS.mdf;Integrated Security = True; Connect Timeout = 30");
        private object textBox1;

        public void Chargement()
        {
            this.gencb.SelectedIndex = 0;
            this.poscb.SelectedIndex = 0;
            this.educb.SelectedIndex = 0;
        }
        private void DisplayEmp()
        {
            try
            {
                Con.Open();
                string Query = "select * from ETB";
                SqlDataAdapter sda = new SqlDataAdapter(Query, Con);
                SqlCommandBuilder builder = new SqlCommandBuilder();
                var ds = new DataSet();
                sda.Fill(ds);
                dataGridView1.DataSource = ds.Tables[0];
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

        private void HomeBtn_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            home.Show();
            this.Hide();
        }

        private void AddBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (idtb.Text == " "|| nametb.Text == " "|| adtb.Text== " "|| phonetb.Text == " ")
                {
                    MessageBox.Show(" Missing Information");
                }
                else
                {
                    Con.Open();
                    SqlCommand cmd = new SqlCommand("Insert into ETB (Id,Name,Ad,Pos,Dob,Phone,Gen,Edu) values(@Id,@Name,@Ad,@Pos,@Dob,@Phone,@Gen,@Edu)", Con);
                    cmd.Parameters.AddWithValue("@Id",idtb.Text);
                    cmd.Parameters.AddWithValue("@Name",nametb.Text);
                    cmd.Parameters.AddWithValue("@Ad", adtb.Text);
                    cmd.Parameters.AddWithValue("@Pos", poscb.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@Dob", dateTimePicker1.Value.Date);
                    cmd.Parameters.AddWithValue("@Phone", phonetb.Text);
                    cmd.Parameters.AddWithValue("@Gen", gencb.Text);
                    cmd.Parameters.AddWithValue("@Edu", educb.Text);
                    cmd.ExecuteNonQuery();
                    Con.Close();
                    MessageBox.Show("Record Added Successfully");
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

        private void Employee_Load(object sender, EventArgs e)
        {
            DisplayEmp();
        }

        private void DelBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (idtb.Text == " ")
                {
                    MessageBox.Show("Please enter employee Id");
                }
                else
                {
                    Con.Open();
                    //string query = "delete from ETB WHERE Id = '" + idtb.Text + "'; ";
                    string query = "delete from ETB WHERE Id = @Id ";
                    SqlCommand cmd = new SqlCommand(query,Con);
                    cmd.Parameters.AddWithValue("@Id", idtb.Text);
                    cmd.ExecuteNonQuery();
                    Con.Close();
                    MessageBox.Show("Record deleted successfully");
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

        private void ResetBtn_Click(object sender, EventArgs e)
        {
            idtb.Text = " ";
            nametb.Text = " ";
            gencb.Text = " ";
            adtb.Text = " ";
            poscb.Text = " ";
            phonetb.Text = " ";
            educb.Text = " ";
            Chargement();
        }

        private void UpdateBtn_Click(object sender, EventArgs e)
        {
            {
                Con.Open();
                string query = "update ETB SET Name = @Name, Ad = @Ad, Pos = @Pos, Dob = @Dob, Phone = @Phone, Gen = @Gen, Edu = @Edu where Id = @Id";
                SqlCommand cmd = new SqlCommand(query, Con);

                cmd.Parameters.AddWithValue("@Id", idtb.Text);
                cmd.Parameters.AddWithValue("@Name", nametb.Text);
                cmd.Parameters.AddWithValue("@Ad", adtb.Text);
                cmd.Parameters.AddWithValue("@Pos", poscb.Text);
                cmd.Parameters.AddWithValue("@Dob", dateTimePicker1.Value.Date);
                cmd.Parameters.AddWithValue("@Phone", phonetb.Text);
                cmd.Parameters.AddWithValue("@Gen", gencb.Text);
                cmd.Parameters.AddWithValue("@Edu", educb.Text);

                cmd.ExecuteNonQuery();
                Con.Close();
                MessageBox.Show("Record Updated Successfully");
                DisplayEmp();
            }

        }

        private void dataGridView1_DoubleClick(object sender, EventArgs e)
        {
            idtb.Text = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();
            nametb.Text = dataGridView1.SelectedRows[0].Cells[1].Value.ToString();
            gencb.Text = dataGridView1.SelectedRows[0].Cells[6].Value.ToString();
            adtb.Text = dataGridView1.SelectedRows[0].Cells[2].Value.ToString();
            poscb.Text = dataGridView1.SelectedRows[0].Cells[3].Value.ToString();
            phonetb.Text = dataGridView1.SelectedRows[0].Cells[5].Value.ToString();
            educb.Text = dataGridView1.SelectedRows[0].Cells[7].Value.ToString();
            dateTimePicker1.Text = dataGridView1.SelectedRows[0].Cells[4].Value.ToString();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
