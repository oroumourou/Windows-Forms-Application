namespace WindowsFormsApp1
{
    partial class AddContactWindow
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.PB_ContactPhoto = new System.Windows.Forms.PictureBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.CB_Group = new System.Windows.Forms.ComboBox();
            this.TB_City = new System.Windows.Forms.TextBox();
            this.TB_Adress = new System.Windows.Forms.TextBox();
            this.TB_Email = new System.Windows.Forms.TextBox();
            this.TB_Tel = new System.Windows.Forms.TextBox();
            this.TB_FirstName = new System.Windows.Forms.TextBox();
            this.TB_LastName = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.BT_Add = new System.Windows.Forms.Button();
            this.BT_Delete = new System.Windows.Forms.Button();
            this.BT_ChooseImage = new System.Windows.Forms.Button();
            this.OFD = new System.Windows.Forms.OpenFileDialog();
            ((System.ComponentModel.ISupportInitialize)(this.PB_ContactPhoto)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // PB_ContactPhoto
            // 
            this.PB_ContactPhoto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PB_ContactPhoto.Location = new System.Drawing.Point(250, 13);
            this.PB_ContactPhoto.Margin = new System.Windows.Forms.Padding(4);
            this.PB_ContactPhoto.Name = "PB_ContactPhoto";
            this.PB_ContactPhoto.Size = new System.Drawing.Size(185, 175);
            this.PB_ContactPhoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.PB_ContactPhoto.TabIndex = 1;
            this.PB_ContactPhoto.TabStop = false;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.CB_Group);
            this.panel1.Controls.Add(this.TB_City);
            this.panel1.Controls.Add(this.TB_Adress);
            this.panel1.Controls.Add(this.TB_Email);
            this.panel1.Controls.Add(this.TB_Tel);
            this.panel1.Controls.Add(this.TB_FirstName);
            this.panel1.Controls.Add(this.TB_LastName);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(12, 242);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(709, 320);
            this.panel1.TabIndex = 2;
            // 
            // CB_Group
            // 
            this.CB_Group.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CB_Group.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CB_Group.FormattingEnabled = true;
            this.CB_Group.Location = new System.Drawing.Point(302, 264);
            this.CB_Group.Name = "CB_Group";
            this.CB_Group.Size = new System.Drawing.Size(176, 33);
            this.CB_Group.TabIndex = 23;
            // 
            // TB_City
            // 
            this.TB_City.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TB_City.Location = new System.Drawing.Point(499, 194);
            this.TB_City.Name = "TB_City";
            this.TB_City.Size = new System.Drawing.Size(190, 30);
            this.TB_City.TabIndex = 22;
            // 
            // TB_Adress
            // 
            this.TB_Adress.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TB_Adress.Location = new System.Drawing.Point(499, 120);
            this.TB_Adress.Name = "TB_Adress";
            this.TB_Adress.Size = new System.Drawing.Size(190, 30);
            this.TB_Adress.TabIndex = 21;
            // 
            // TB_Email
            // 
            this.TB_Email.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TB_Email.Location = new System.Drawing.Point(499, 43);
            this.TB_Email.Name = "TB_Email";
            this.TB_Email.Size = new System.Drawing.Size(190, 30);
            this.TB_Email.TabIndex = 20;
            // 
            // TB_Tel
            // 
            this.TB_Tel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TB_Tel.Location = new System.Drawing.Point(123, 191);
            this.TB_Tel.Name = "TB_Tel";
            this.TB_Tel.Size = new System.Drawing.Size(190, 30);
            this.TB_Tel.TabIndex = 19;
            // 
            // TB_FirstName
            // 
            this.TB_FirstName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TB_FirstName.Location = new System.Drawing.Point(123, 117);
            this.TB_FirstName.Name = "TB_FirstName";
            this.TB_FirstName.Size = new System.Drawing.Size(190, 30);
            this.TB_FirstName.TabIndex = 18;
            // 
            // TB_LastName
            // 
            this.TB_LastName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TB_LastName.Location = new System.Drawing.Point(123, 43);
            this.TB_LastName.Name = "TB_LastName";
            this.TB_LastName.Size = new System.Drawing.Size(190, 30);
            this.TB_LastName.TabIndex = 17;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.SystemColors.Highlight;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(179, 266);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(85, 31);
            this.label5.TabIndex = 16;
            this.label5.Text = "Groupe :";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.SystemColors.Highlight;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(393, 42);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(85, 31);
            this.label3.TabIndex = 15;
            this.label3.Text = "E-mail :";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.SystemColors.Highlight;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(393, 119);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(85, 31);
            this.label2.TabIndex = 14;
            this.label2.Text = "Adresse :";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.SystemColors.Highlight;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(393, 193);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(85, 31);
            this.label8.TabIndex = 13;
            this.label8.Text = "Ville :";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.SystemColors.Highlight;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(13, 193);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(85, 31);
            this.label6.TabIndex = 12;
            this.label6.Text = "Tél :";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.SystemColors.Highlight;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(13, 119);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(85, 31);
            this.label4.TabIndex = 11;
            this.label4.Text = "Prénom :";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.SystemColors.Highlight;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(13, 42);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(85, 31);
            this.label1.TabIndex = 10;
            this.label1.Text = "Nom :";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // BT_Add
            // 
            this.BT_Add.BackColor = System.Drawing.Color.LimeGreen;
            this.BT_Add.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.BT_Add.Font = new System.Drawing.Font("Microsoft YaHei UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BT_Add.Location = new System.Drawing.Point(0, 593);
            this.BT_Add.Name = "BT_Add";
            this.BT_Add.Size = new System.Drawing.Size(733, 35);
            this.BT_Add.TabIndex = 3;
            this.BT_Add.Text = "Ajouter";
            this.BT_Add.UseVisualStyleBackColor = false;
            this.BT_Add.Click += new System.EventHandler(this.BT_Add_Click);
            // 
            // BT_Delete
            // 
            this.BT_Delete.BackColor = System.Drawing.Color.Red;
            this.BT_Delete.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.BT_Delete.Font = new System.Drawing.Font("Microsoft YaHei UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BT_Delete.Location = new System.Drawing.Point(0, 557);
            this.BT_Delete.Name = "BT_Delete";
            this.BT_Delete.Size = new System.Drawing.Size(733, 36);
            this.BT_Delete.TabIndex = 4;
            this.BT_Delete.Text = "Annulé";
            this.BT_Delete.UseVisualStyleBackColor = false;
            // 
            // BT_ChooseImage
            // 
            this.BT_ChooseImage.BackColor = System.Drawing.SystemColors.Highlight;
            this.BT_ChooseImage.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BT_ChooseImage.Location = new System.Drawing.Point(296, 195);
            this.BT_ChooseImage.Name = "BT_ChooseImage";
            this.BT_ChooseImage.Size = new System.Drawing.Size(100, 35);
            this.BT_ChooseImage.TabIndex = 5;
            this.BT_ChooseImage.Text = "Image";
            this.BT_ChooseImage.UseVisualStyleBackColor = false;
            this.BT_ChooseImage.Click += new System.EventHandler(this.BT_ChooseImage_Click);
            // 
            // OFD
            // 
            this.OFD.Filter = "(Fichier PNG)|*.png|(Fichier JPEG)|*.jpg";
            this.OFD.Title = "Selectionner une image...";
            // 
            // AddContactWindow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(733, 628);
            this.Controls.Add(this.BT_ChooseImage);
            this.Controls.Add(this.BT_Delete);
            this.Controls.Add(this.BT_Add);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.PB_ContactPhoto);
            this.Name = "AddContactWindow";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ajouter un contact";
            ((System.ComponentModel.ISupportInitialize)(this.PB_ContactPhoto)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox PB_ContactPhoto;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox TB_LastName;
        private System.Windows.Forms.ComboBox CB_Group;
        private System.Windows.Forms.TextBox TB_City;
        private System.Windows.Forms.TextBox TB_Adress;
        private System.Windows.Forms.TextBox TB_Email;
        private System.Windows.Forms.TextBox TB_Tel;
        private System.Windows.Forms.TextBox TB_FirstName;
        private System.Windows.Forms.Button BT_Add;
        private System.Windows.Forms.Button BT_Delete;
        private System.Windows.Forms.Button BT_ChooseImage;
        private System.Windows.Forms.OpenFileDialog OFD;
    }
}