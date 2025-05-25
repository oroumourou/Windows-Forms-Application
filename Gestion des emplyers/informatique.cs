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
    public partial class informatique : Form
    {
        public informatique()
        {
            InitializeComponent();
            Chargement();
        }

        readonly SqlConnection Con = new SqlConnection(connectionString: @"Data Source=DESKTOP-813DV0I\SQLEXPRESS;Initial Catalog=Informatique;Integrated Security=True;");
        public void Chargement()
        {
            this.icombo.SelectedIndex = 0;
            this.idate.Value = DateTime.Now;
        }

        void Bind()
        {
            SqlCommand cnn = new SqlCommand("Select * from Informatique", Con);
            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();
            da.Fill(table);
            tableauinformatique.DataSource = table;
        }

        private void ienregistrer_Click(object sender, EventArgs e)
        {
            if (inom.Text == " " || iprenom.Text == " " || iemail.Text == " " || icontact1.Text == " " || icontact2.Text == " " || iposte.Text == " ")
            {
                MessageBox.Show("Vous devez remplir tous les champs", "Enregistrer", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            else
            {
                try
                {
                    Con.Open();
                    SqlCommand cnn = new SqlCommand("Insert into informatique (Id,Titre,Nom,Prenom,Email,Contact1,Contact2,Poste,Date) values (@Id, @Titre, @Nom,@Prénom,@Email,@Contact1, @Contact2, @Poste,@Date) ", Con);
                    cnn.Parameters.AddWithValue("@Id", iid.Text);
                    cnn.Parameters.AddWithValue("@Titre", icombo.SelectedItem.ToString());
                    cnn.Parameters.AddWithValue("@Nom", inom.Text);
                    cnn.Parameters.AddWithValue("@Prénom", iprenom.Text);
                    cnn.Parameters.AddWithValue("@Email", iemail.Text);
                    cnn.Parameters.AddWithValue("@Contact1", icontact1.Text);
                    cnn.Parameters.AddWithValue("@Contact2", icontact2.Text);
                    cnn.Parameters.AddWithValue("@Poste", iposte.Text);
                    cnn.Parameters.AddWithValue("@Date", idate.Value.Date);
                    cnn.ExecuteNonQuery();
                    Con.Close();
                    MessageBox.Show("Enregistrement éffectué avec succès", "Enregistrer", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Bind();
                }

                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void imodifier_Click(object sender, EventArgs e)
        {
            try
            {
                Con.Open();
                string query = "Update Informatique Set Titre = @Titre, Nom = @Nom, Prenom = @Prenom, Email = @Email, Contact1 = @Contact1, Contact2 = @Contact2, Poste = @Poste, Date = @Date where @Id = Id";
                SqlCommand cmd = new SqlCommand(query, Con);
                cmd.Parameters.AddWithValue("@Id", iid.Text);
                cmd.Parameters.AddWithValue("@Titre", icombo.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@Nom", inom.Text);
                cmd.Parameters.AddWithValue("@Prenom", iprenom.Text);
                cmd.Parameters.AddWithValue("@Email", iemail.Text);
                cmd.Parameters.AddWithValue("@Contact1", icontact1.Text);
                cmd.Parameters.AddWithValue("@Contact2", icontact2.Text);
                cmd.Parameters.AddWithValue("@Poste", iposte.Text);
                cmd.Parameters.AddWithValue("@Date", idate.Value.Date);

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

        private void ieffacer_Click(object sender, EventArgs e)
        {
            this.icombo.SelectedIndex = 0;
            this.iid.Text = "";
            this.inom.Text = "";
            this.iprenom.Text = "";
            this.iemail.Text = "";
            this.idate.Value = DateTime.Now;
            this.icontact1.Text = "";
            this.icontact2.Text = "";
            this.iposte.Text = "";
        }

        private void guna2CircleButton1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void iretourn_Click(object sender, EventArgs e)
        {
            gestion_emp ges = new gestion_emp();
            ges.Show();
            this.Hide();
        }

        private void isupprimer_Click(object sender, EventArgs e)
        {
            DialogResult = MessageBox.Show("Etes vous sûr de vouloir supprimer cet employer ?", "Supprimer", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (DialogResult == DialogResult.Yes)
            {
                SqlConnection Con = new SqlConnection(connectionString: @"Data Source=DESKTOP-813DV0I\SQLEXPRESS;Initial Catalog=Informatique;Integrated Security=True;");
                Con.Open();
                SqlCommand cnn = new SqlCommand("Delete Informatique where id = @Id", Con);
                cnn.Parameters.AddWithValue("@Id", iid.Text);
                cnn.ExecuteNonQuery();
                Con.Close();
                MessageBox.Show("Employer Supprimer!!!");
                Bind();
            }
        }

        private void tableauinformatique_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                iid.Text = tableauinformatique.SelectedRows[0].Cells[0].Value.ToString();
                icombo.Text = tableauinformatique.SelectedRows[0].Cells[1].Value.ToString();
                inom.Text = tableauinformatique.SelectedRows[0].Cells[2].Value.ToString();
                iprenom.Text = tableauinformatique.SelectedRows[0].Cells[3].Value.ToString();
                iemail.Text = tableauinformatique.SelectedRows[0].Cells[4].Value.ToString();
                icontact1.Text = tableauinformatique.SelectedRows[0].Cells[5].Value.ToString();
                icontact2.Text = tableauinformatique.SelectedRows[0].Cells[6].Value.ToString();
                iposte.Text = tableauinformatique.SelectedRows[0].Cells[7].Value.ToString();

            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void informatique_Load(object sender, EventArgs e)
        {
            Bind();
        }
    }
}
