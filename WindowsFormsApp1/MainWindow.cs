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
    public partial class MainWindow : Form
    {
        public MainWindow()
        {
            InitializeComponent();
            LoadGroup();
        }

        private void LoadGroup()
        {
            this.CB_Groups.Items.Clear();
            this.CB_Groups.Items.Add("Tout");
            this.CB_Groups.Items.AddRange(Global.contactsGroup.ToArray());

            if (this.CB_Groups.Items.Count > 0)// Facultatif
            {
                this.CB_Groups.SelectedIndex = 0;
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void UpdateContacts() 
        {
            int selectedIndex = this.CB_Groups.SelectedIndex;

            if (selectedIndex == 0)
            {
                // Afficher tout les contacts
                ShowAllContacts();
            }

            else if (selectedIndex > 0)
            {
                // Afficher les contacts du groupe sélectionné

                Group group = (Group)this.CB_Groups.SelectedItem;
                ShowContactsOf(group);
            }

            if (this.LB_Contacts.Items.Count > 0)
            {
                this.LB_Contacts.SelectedIndex = 0;
            }

            else
            {
                ClearInfos();
            }

        }

        private void ShowContactsOf(Group group)
        {
            this.LB_Contacts.Items.Clear();
            this.LB_Contacts.Items.AddRange(group.Contacts.ToArray());
        }

        private void ShowAllContacts()
        {
            this.LB_Contacts.Items.Clear();
            foreach (Group group in Global.contactsGroup)
            {
                this.LB_Contacts.Items.AddRange(group.Contacts.ToArray());
            }
        }

        private void BT_AddContact_Click(object sender, EventArgs e)
        {
            AddContactWindow acw = new AddContactWindow();
            DialogResult dr = acw.ShowDialog();
            
            if (dr == DialogResult.OK)
            {
                // Mise à jour de la liste de contact
                UpdateContacts();
            }
        }

        private void CB_Groups_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateContacts();
        }

        private void LB_Contacts_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Récupération du contact sélectionné
            Contact contact = (Contact)this.LB_Contacts.SelectedItem;

            if (contact != null)
            {
                ShowInfosOf(contact);
            }
        }

        private void ShowInfosOf(Contact contact)
        {
            ClearInfos();
            this.PB_ContactPhoto.Image = contact.Photo;
            this.LB_Group.Text = this.CB_Groups.SelectedItem.ToString();
            this.LB_Name.Text = contact.ToString();
            this.LB_Email.Text = contact.Email;
            this.LB_Tel.Text = contact.Tel;
            this.LB_Adress.Text = contact.Adress;
            this.LB_City.Text = contact.City;
        }

        private void ClearInfos()
        {
            this.PB_ContactPhoto.Image = null;
            this.LB_Group.Text = " ";
            this.LB_Name.Text = " ";
            this.LB_Email.Text = " ";
            this.LB_Tel.Text = " ";
            this.LB_Adress.Text = " ";
            this.LB_City.Text = " ";
        }
    }
}
