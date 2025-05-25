using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gestion_des_emplyers
{
    public partial class secretariat : Form
    {
        public secretariat()
        {
            InitializeComponent();
            Chargement();
        }

        readonly SqlConnection Con = new SqlConnection(connectionString: @"Data Source=DESKTOP-813DV0I\SQLEXPRESS;Initial Catalog=Secrétariat;Integrated Security=True;");
        public void Chargement()
        {
            this.scombo.SelectedIndex = 0;
            this.sdate.Value = DateTime.Now ;
        }

        void  Bind()
        {
            SqlCommand cnn = new SqlCommand("Select * from Secrétariat", Con);
            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();
            da.Fill(table);
            tableau.DataSource = table;
        }
        private void senregistrer_Click(object sender, EventArgs e)
        {
            if (snom.Text == " " || sprenom.Text == " " || semail.Text == " " || scontact1.Text == " " || scontact2.Text == " " || sposte.Text == " ")
            {
                MessageBox.Show("Vous devez remplir tous les champs","Enregistrer",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }

            else
            {
                try
                {
                    Con.Open();
                    SqlCommand cnn = new SqlCommand("Insert into Secrétariat (Id,Titre,Nom,Prenom,Email,Contact1,Contact2,Poste,Date) values (@Id, @Titre, @Nom,@Prénom,@Email,@Contact1, @Contact2, @Poste,@Date) ", Con);
                    cnn.Parameters.AddWithValue("@Id",sid.Text);
                    cnn.Parameters.AddWithValue("@Titre", scombo.SelectedItem.ToString());
                    cnn.Parameters.AddWithValue("@Nom", snom.Text);
                    cnn.Parameters.AddWithValue("@Prénom", sprenom.Text);
                    cnn.Parameters.AddWithValue("@Email", semail.Text);
                    cnn.Parameters.AddWithValue("@Contact1", scontact1.Text);
                    cnn.Parameters.AddWithValue("@Contact2", scontact2.Text);
                    cnn.Parameters.AddWithValue("@Poste", sposte.Text);
                    cnn.Parameters.AddWithValue("@Date", sdate.Value.Date);
                    cnn.ExecuteNonQuery();
                    Con.Close();
                    Bind();
                    MessageBox.Show("Enregistrement éffectué avec succès","Enregistrer",MessageBoxButtons.OK,MessageBoxIcon.Information);
                }

                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void smodifier_Click(object sender, EventArgs e)
        {
            try
            {
                Con.Open();
                string query = "Update Secrétariat Set Titre = @Titre, Nom = @Nom, Prenom = @Prenom, Email = @Email, Contact1 = @Contact1, Contact2 = @Contact2, Poste = @Poste, Date = @Date where @Id = Id";
                SqlCommand cmd = new SqlCommand(query, Con);
                cmd.Parameters.AddWithValue("@Id", sid.Text);
                cmd.Parameters.AddWithValue("@Titre", scombo.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@Nom", snom.Text);
                cmd.Parameters.AddWithValue("@Prenom", sprenom.Text);
                cmd.Parameters.AddWithValue("@Email", semail.Text);
                cmd.Parameters.AddWithValue("@Contact1", scontact1.Text);
                cmd.Parameters.AddWithValue("@Contact2", scontact2.Text);
                cmd.Parameters.AddWithValue("@Poste", sposte.Text);
                cmd.Parameters.AddWithValue("@Date", sdate.Value.Date);

                cmd.ExecuteNonQuery();
                Con.Close();
                MessageBox.Show("Modifications Enregistrer");
                Bind();
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void seffacer_Click(object sender, EventArgs e)
        {
            this.scombo.SelectedIndex = 0;
            this.sid.Text = "";
            this.snom.Text = "";
            this.sprenom.Text = "";
            this.semail.Text = "";
            this.sdate.Value = DateTime.Now;
            this.scontact1.Text = "";
            this.scontact2.Text = "";
            this.sposte.Text = "";
        }

        private void guna2CircleButton1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ssupprimer_Click(object sender, EventArgs e)
        {
            DialogResult = MessageBox.Show("Etes vous sûr de vouloir supprimer cet employer ?","Supprimer",MessageBoxButtons.YesNo,MessageBoxIcon.Warning);

            if (DialogResult == DialogResult.Yes)
            {
                SqlConnection Con = new SqlConnection(connectionString: @"Data Source=DESKTOP-813DV0I\SQLEXPRESS;Initial Catalog=Secrétariat;Integrated Security=True");
                Con.Open();
                SqlCommand cnn = new SqlCommand("Delete Secrétariat where id = @Id", Con);
                cnn.Parameters.AddWithValue("@Id", sid.Text);
                cnn.ExecuteNonQuery();
                Con.Close();
                MessageBox.Show("Employer Supprimer!!!");
                Bind();
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            gestion_emp ges = new gestion_emp();
            ges.Show();
            this.Hide();
        }

        private void secretariat_Load(object sender, EventArgs e)
        {
            Bind();
        }

        private void tableau_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                sid.Text = tableau.SelectedRows[0].Cells[0].Value.ToString();
                scombo.Text = tableau.SelectedRows[0].Cells[1].Value.ToString();
                snom.Text = tableau.SelectedRows[0].Cells[2].Value.ToString();
                sprenom.Text = tableau.SelectedRows[0].Cells[3].Value.ToString();
                semail.Text = tableau.SelectedRows[0].Cells[4].Value.ToString();
                scontact1.Text = tableau.SelectedRows[0].Cells[5].Value.ToString();
                scontact2.Text = tableau.SelectedRows[0].Cells[6].Value.ToString();
                sposte.Text = tableau.SelectedRows[0].Cells[7].Value.ToString();

            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
