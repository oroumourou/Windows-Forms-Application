using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class AddContactWindow : Form
    {
        public AddContactWindow()
        {
            InitializeComponent();
            LoadGroup();
        }

        private void LoadGroup()
        {
            this.CB_Group.Items.Clear();
            this.CB_Group.Items.AddRange(Global.contactsGroup.ToArray());

            if (this.CB_Group.Items.Count > 0)
            {
                this.CB_Group.SelectedIndex = 0;
            }
        }

        private void BT_Add_Click(object sender, EventArgs e)
        {
            // Récupération des champs saisies
            string lastName = this.TB_LastName.Text;
            string firstName = this.TB_FirstName.Text;
            string email = this.TB_Email.Text;
            string tel = this.TB_Tel.Text;
            string adress = this.TB_Adress.Text;
            string city = this.TB_City.Text;
            Group group = (Group)this.CB_Group.SelectedItem;
            Image photo = this.PB_ContactPhoto.Image;

            // Verifications des champs

            if (CheckInputs(firstName, lastName, email, tel, adress, city, group))
            {
                // Création d'un nouveau contact
                Contact contact = new Contact(firstName, lastName, email, tel, adress, city, photo);

                // Ajout du contact dans le groupe
                group.Contacts.Add(contact);

                // Fermeture de la fenêtre
                this.DialogResult = DialogResult.OK;
            }

            else
            {
                MessageBox.Show("Veuillez renseigner tout les champs!", "WindowsFormsApp1", MessageBoxButtons.OK,MessageBoxIcon.Information);
            }

            
        }

        private bool CheckInputs(string lastName, string firstName, string email, string tel, string adress, string city, Group group)
        {
            return !string.IsNullOrEmpty(firstName)
                && !string.IsNullOrEmpty(lastName)
                && !string.IsNullOrEmpty(email)
                && !string.IsNullOrEmpty(tel)
                && !string.IsNullOrEmpty(adress)
                && !string.IsNullOrEmpty(city)
                && group != null;
        }

        private void BT_ChooseImage_Click(object sender, EventArgs e)
        {
            DialogResult dr = this.OFD.ShowDialog();
            MessageBox.Show(dr.ToString());

            if (dr == DialogResult.OK)
            {
                this.PB_ContactPhoto.ImageLocation = this.OFD.FileName;
            }
        }
    }
}
