namespace WindowsFormsApp1
{
    partial class MainWindow
    {
        /// <summary>
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainWindow));
            this.PNL_Left = new System.Windows.Forms.Panel();
            this.Group_Search = new System.Windows.Forms.GroupBox();
            this.TB_Search = new System.Windows.Forms.TextBox();
            this.Group_ContactList = new System.Windows.Forms.GroupBox();
            this.BT_AddContact = new System.Windows.Forms.Button();
            this.LB_Contacts = new System.Windows.Forms.ListBox();
            this.CB_Groups = new System.Windows.Forms.ComboBox();
            this.PNL_Right = new System.Windows.Forms.Panel();
            this.BT_DeleteContact = new System.Windows.Forms.Button();
            this.LB_City = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.LB_Adress = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.LB_Tel = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.LB_Email = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.LB_Name = new System.Windows.Forms.Label();
            this.LB_Group = new System.Windows.Forms.Label();
            this.PB_ContactPhoto = new System.Windows.Forms.PictureBox();
            this.PNL_Left.SuspendLayout();
            this.Group_Search.SuspendLayout();
            this.Group_ContactList.SuspendLayout();
            this.PNL_Right.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PB_ContactPhoto)).BeginInit();
            this.SuspendLayout();
            // 
            // PNL_Left
            // 
            this.PNL_Left.Controls.Add(this.Group_Search);
            this.PNL_Left.Controls.Add(this.Group_ContactList);
            this.PNL_Left.Location = new System.Drawing.Point(16, 15);
            this.PNL_Left.Margin = new System.Windows.Forms.Padding(4);
            this.PNL_Left.Name = "PNL_Left";
            this.PNL_Left.Size = new System.Drawing.Size(399, 529);
            this.PNL_Left.TabIndex = 0;
            // 
            // Group_Search
            // 
            this.Group_Search.Controls.Add(this.TB_Search);
            this.Group_Search.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Group_Search.Location = new System.Drawing.Point(20, 427);
            this.Group_Search.Margin = new System.Windows.Forms.Padding(4);
            this.Group_Search.Name = "Group_Search";
            this.Group_Search.Padding = new System.Windows.Forms.Padding(4);
            this.Group_Search.Size = new System.Drawing.Size(345, 89);
            this.Group_Search.TabIndex = 1;
            this.Group_Search.TabStop = false;
            this.Group_Search.Text = "Rechercher";
            // 
            // TB_Search
            // 
            this.TB_Search.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TB_Search.Location = new System.Drawing.Point(8, 28);
            this.TB_Search.Margin = new System.Windows.Forms.Padding(4);
            this.TB_Search.Name = "TB_Search";
            this.TB_Search.Size = new System.Drawing.Size(247, 30);
            this.TB_Search.TabIndex = 1;
            // 
            // Group_ContactList
            // 
            this.Group_ContactList.Controls.Add(this.BT_AddContact);
            this.Group_ContactList.Controls.Add(this.LB_Contacts);
            this.Group_ContactList.Controls.Add(this.CB_Groups);
            this.Group_ContactList.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Group_ContactList.Location = new System.Drawing.Point(4, 4);
            this.Group_ContactList.Margin = new System.Windows.Forms.Padding(4);
            this.Group_ContactList.Name = "Group_ContactList";
            this.Group_ContactList.Padding = new System.Windows.Forms.Padding(4);
            this.Group_ContactList.Size = new System.Drawing.Size(361, 416);
            this.Group_ContactList.TabIndex = 1;
            this.Group_ContactList.TabStop = false;
            this.Group_ContactList.Text = "Mes contacts";
            // 
            // BT_AddContact
            // 
            this.BT_AddContact.BackColor = System.Drawing.SystemColors.Highlight;
            this.BT_AddContact.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BT_AddContact.Location = new System.Drawing.Point(117, 375);
            this.BT_AddContact.Margin = new System.Windows.Forms.Padding(4);
            this.BT_AddContact.Name = "BT_AddContact";
            this.BT_AddContact.Size = new System.Drawing.Size(117, 36);
            this.BT_AddContact.TabIndex = 1;
            this.BT_AddContact.Text = "Ajouter";
            this.BT_AddContact.UseVisualStyleBackColor = false;
            this.BT_AddContact.Click += new System.EventHandler(this.BT_AddContact_Click);
            // 
            // LB_Contacts
            // 
            this.LB_Contacts.FormattingEnabled = true;
            this.LB_Contacts.ItemHeight = 25;
            this.LB_Contacts.Location = new System.Drawing.Point(16, 68);
            this.LB_Contacts.Margin = new System.Windows.Forms.Padding(4);
            this.LB_Contacts.Name = "LB_Contacts";
            this.LB_Contacts.Size = new System.Drawing.Size(344, 279);
            this.LB_Contacts.Sorted = true;
            this.LB_Contacts.TabIndex = 1;
            this.LB_Contacts.SelectedIndexChanged += new System.EventHandler(this.LB_Contacts_SelectedIndexChanged);
            // 
            // CB_Groups
            // 
            this.CB_Groups.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CB_Groups.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CB_Groups.FormattingEnabled = true;
            this.CB_Groups.Location = new System.Drawing.Point(87, 31);
            this.CB_Groups.Margin = new System.Windows.Forms.Padding(4);
            this.CB_Groups.Name = "CB_Groups";
            this.CB_Groups.Size = new System.Drawing.Size(160, 28);
            this.CB_Groups.TabIndex = 1;
            this.CB_Groups.SelectedIndexChanged += new System.EventHandler(this.CB_Groups_SelectedIndexChanged);
            // 
            // PNL_Right
            // 
            this.PNL_Right.Controls.Add(this.BT_DeleteContact);
            this.PNL_Right.Controls.Add(this.LB_City);
            this.PNL_Right.Controls.Add(this.label8);
            this.PNL_Right.Controls.Add(this.LB_Adress);
            this.PNL_Right.Controls.Add(this.label6);
            this.PNL_Right.Controls.Add(this.LB_Tel);
            this.PNL_Right.Controls.Add(this.label4);
            this.PNL_Right.Controls.Add(this.LB_Email);
            this.PNL_Right.Controls.Add(this.label1);
            this.PNL_Right.Controls.Add(this.LB_Name);
            this.PNL_Right.Controls.Add(this.LB_Group);
            this.PNL_Right.Controls.Add(this.PB_ContactPhoto);
            this.PNL_Right.Location = new System.Drawing.Point(444, 15);
            this.PNL_Right.Margin = new System.Windows.Forms.Padding(4);
            this.PNL_Right.Name = "PNL_Right";
            this.PNL_Right.Size = new System.Drawing.Size(433, 526);
            this.PNL_Right.TabIndex = 1;
            // 
            // BT_DeleteContact
            // 
            this.BT_DeleteContact.BackColor = System.Drawing.Color.Transparent;
            this.BT_DeleteContact.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("BT_DeleteContact.BackgroundImage")));
            this.BT_DeleteContact.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.BT_DeleteContact.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BT_DeleteContact.Location = new System.Drawing.Point(291, 16);
            this.BT_DeleteContact.Name = "BT_DeleteContact";
            this.BT_DeleteContact.Size = new System.Drawing.Size(32, 32);
            this.BT_DeleteContact.TabIndex = 11;
            this.BT_DeleteContact.UseVisualStyleBackColor = false;
            // 
            // LB_City
            // 
            this.LB_City.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LB_City.Location = new System.Drawing.Point(167, 456);
            this.LB_City.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LB_City.Name = "LB_City";
            this.LB_City.Size = new System.Drawing.Size(248, 31);
            this.LB_City.TabIndex = 10;
            this.LB_City.Text = "Abomey-Calavi";
            this.LB_City.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.SystemColors.Highlight;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(33, 456);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(85, 31);
            this.label8.TabIndex = 9;
            this.label8.Text = "Ville :";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LB_Adress
            // 
            this.LB_Adress.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LB_Adress.Location = new System.Drawing.Point(167, 406);
            this.LB_Adress.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LB_Adress.Name = "LB_Adress";
            this.LB_Adress.Size = new System.Drawing.Size(248, 31);
            this.LB_Adress.TabIndex = 8;
            this.LB_Adress.Text = "Zopah";
            this.LB_Adress.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.SystemColors.Highlight;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(33, 406);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(85, 31);
            this.label6.TabIndex = 7;
            this.label6.Text = "Adresse :";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LB_Tel
            // 
            this.LB_Tel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LB_Tel.Location = new System.Drawing.Point(167, 352);
            this.LB_Tel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LB_Tel.Name = "LB_Tel";
            this.LB_Tel.Size = new System.Drawing.Size(248, 31);
            this.LB_Tel.TabIndex = 6;
            this.LB_Tel.Text = "+229 45-96-32-85";
            this.LB_Tel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.SystemColors.Highlight;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(33, 352);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(85, 31);
            this.label4.TabIndex = 5;
            this.label4.Text = "Tél :";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LB_Email
            // 
            this.LB_Email.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LB_Email.Location = new System.Drawing.Point(167, 301);
            this.LB_Email.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LB_Email.Name = "LB_Email";
            this.LB_Email.Size = new System.Drawing.Size(248, 31);
            this.LB_Email.TabIndex = 4;
            this.LB_Email.Text = "oroumourouborgui@gmail.com";
            this.LB_Email.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.SystemColors.Highlight;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(33, 301);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(85, 31);
            this.label1.TabIndex = 3;
            this.label1.Text = "E-mail :";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LB_Name
            // 
            this.LB_Name.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LB_Name.Location = new System.Drawing.Point(62, 246);
            this.LB_Name.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LB_Name.Name = "LB_Name";
            this.LB_Name.Size = new System.Drawing.Size(295, 28);
            this.LB_Name.TabIndex = 2;
            this.LB_Name.Text = "Nom Prénom";
            this.LB_Name.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LB_Group
            // 
            this.LB_Group.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LB_Group.Location = new System.Drawing.Point(181, 189);
            this.LB_Group.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LB_Group.Name = "LB_Group";
            this.LB_Group.Size = new System.Drawing.Size(133, 28);
            this.LB_Group.TabIndex = 1;
            this.LB_Group.Text = "Groupe";
            this.LB_Group.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // PB_ContactPhoto
            // 
            this.PB_ContactPhoto.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("PB_ContactPhoto.BackgroundImage")));
            this.PB_ContactPhoto.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.PB_ContactPhoto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PB_ContactPhoto.Location = new System.Drawing.Point(89, 16);
            this.PB_ContactPhoto.Margin = new System.Windows.Forms.Padding(4);
            this.PB_ContactPhoto.Name = "PB_ContactPhoto";
            this.PB_ContactPhoto.Size = new System.Drawing.Size(234, 211);
            this.PB_ContactPhoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.PB_ContactPhoto.TabIndex = 0;
            this.PB_ContactPhoto.TabStop = false;
            // 
            // MainWindow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(890, 559);
            this.Controls.Add(this.PNL_Right);
            this.Controls.Add(this.PNL_Left);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "MainWindow";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Mes contacts";
            this.PNL_Left.ResumeLayout(false);
            this.Group_Search.ResumeLayout(false);
            this.Group_Search.PerformLayout();
            this.Group_ContactList.ResumeLayout(false);
            this.PNL_Right.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.PB_ContactPhoto)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel PNL_Left;
        private System.Windows.Forms.GroupBox Group_ContactList;
        private System.Windows.Forms.ListBox LB_Contacts;
        private System.Windows.Forms.ComboBox CB_Groups;
        private System.Windows.Forms.GroupBox Group_Search;
        private System.Windows.Forms.Button BT_AddContact;
        private System.Windows.Forms.TextBox TB_Search;
        private System.Windows.Forms.Panel PNL_Right;
        private System.Windows.Forms.PictureBox PB_ContactPhoto;
        private System.Windows.Forms.Label LB_Group;
        private System.Windows.Forms.Label LB_Name;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label LB_Email;
        private System.Windows.Forms.Label LB_City;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label LB_Adress;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label LB_Tel;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button BT_DeleteContact;
    }
}

