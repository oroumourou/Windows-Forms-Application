using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace Gestion_des_emplyers
{
    public partial class comptabilité : Form
    {
        public comptabilité()
        {
            InitializeComponent();
            Chargement();
        }

        readonly SqlConnection Con = new SqlConnection(connectionString: @"Data Source=DESKTOP-813DV0I\SQLEXPRESS;Initial Catalog=Comptabilité;Integrated Security=True;");
        public void Chargement()
        {
            this.ccombo.SelectedIndex = 0;
            this.cdate.Value = DateTime.Now;
        }

        void Bind()
        {
            SqlCommand cnn = new SqlCommand("Select * from Comptabilité", Con);
            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();
            da.Fill(table);
            tableaucomptable.DataSource = table;
        }

        private void cenregistrer_Click(object sender, EventArgs e)
        {
            if (cnom.Text == " " || cprenom.Text == " " || cemail.Text == " " || ccontact1.Text == " " || ccontact2.Text == " " || cposte.Text == " ")
            {
                MessageBox.Show("Vous devez remplir tous les champs", "Enregistrer", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            else
            {
                try
                {
                    Con.Open();
                    SqlCommand cnn = new SqlCommand("Insert into Comptabilité (Id,Titre,Nom,Prenom,Email,Contact1,Contact2,Poste,Date) values (@Id, @Titre, @Nom,@Prénom,@Email,@Contact1, @Contact2, @Poste,@Date) ", Con);
                    cnn.Parameters.AddWithValue("@Id", cid.Text);
                    cnn.Parameters.AddWithValue("@Titre", ccombo.SelectedItem.ToString());
                    cnn.Parameters.AddWithValue("@Nom", cnom.Text);
                    cnn.Parameters.AddWithValue("@Prénom", cprenom.Text);
                    cnn.Parameters.AddWithValue("@Email", cemail.Text);
                    cnn.Parameters.AddWithValue("@Contact1", ccontact1.Text);
                    cnn.Parameters.AddWithValue("@Contact2", ccontact2.Text);
                    cnn.Parameters.AddWithValue("@Poste", cposte.Text);
                    cnn.Parameters.AddWithValue("@Date", cdate.Value.Date);
                    cnn.ExecuteNonQuery();
                    Con.Close();
                    Bind();
                    MessageBox.Show("Enregistrement éffectué avec succès", "Enregistrer", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void cmodifier_Click(object sender, EventArgs e)
        {
            try
            {
                Con.Open();
                string query = "Update Comptabilité Set Titre = @Titre, Nom = @Nom, Prenom = @Prenom, Email = @Email, Contact1 = @Contact1, Contact2 = @Contact2, Poste = @Poste, Date = @Date where @Id = Id";
                SqlCommand cmd = new SqlCommand(query, Con);
                cmd.Parameters.AddWithValue("@Id", cid.Text);
                cmd.Parameters.AddWithValue("@Titre", ccombo.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@Nom", cnom.Text);
                cmd.Parameters.AddWithValue("@Prenom", cprenom.Text);
                cmd.Parameters.AddWithValue("@Email", cemail.Text);
                cmd.Parameters.AddWithValue("@Contact1", ccontact1.Text);
                cmd.Parameters.AddWithValue("@Contact2", ccontact2.Text);
                cmd.Parameters.AddWithValue("@Poste", cposte.Text);
                cmd.Parameters.AddWithValue("@Date", cdate.Value.Date);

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

        private void comptabilité_Load(object sender, EventArgs e)
        {
            Bind();
        }

        private void ceffacer_Click(object sender, EventArgs e)
        {
            this.ccombo.SelectedIndex = 0;
            this.cid.Text = "";
            this.cnom.Text = "";
            this.cprenom.Text = "";
            this.cemail.Text = "";
            this.cdate.Value = DateTime.Now;
            this.ccontact1.Text = "";
            this.ccontact2.Text = "";
            this.cposte.Text = "";
        }

        private void csupprimer_Click(object sender, EventArgs e)
        {
            DialogResult = MessageBox.Show("Etes vous sûr de vouloir supprimer cet employer ?", "Supprimer", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (DialogResult == DialogResult.Yes)
            {
                SqlConnection Con = new SqlConnection(connectionString: @"Data Source=DESKTOP-813DV0I\SQLEXPRESS;Initial Catalog=Comptabilité;Integrated Security=True;");
                Con.Open();
                SqlCommand cnn = new SqlCommand("Delete Comptabilité where id = @Id", Con);
                cnn.Parameters.AddWithValue("@Id", cid.Text);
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

        private void tableaucomptable_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                cid.Text = tableaucomptable.SelectedRows[0].Cells[0].Value.ToString();
                ccombo.Text = tableaucomptable.SelectedRows[0].Cells[1].Value.ToString();
                cnom.Text = tableaucomptable.SelectedRows[0].Cells[2].Value.ToString();
                cprenom.Text = tableaucomptable.SelectedRows[0].Cells[3].Value.ToString();
                cemail.Text = tableaucomptable.SelectedRows[0].Cells[4].Value.ToString();
                ccontact1.Text = tableaucomptable.SelectedRows[0].Cells[5].Value.ToString();
                ccontact2.Text =tableaucomptable.SelectedRows[0].Cells[6].Value.ToString();
                cposte.Text = tableaucomptable.SelectedRows[0].Cells[7].Value.ToString();
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void guna2CircleButton1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
