using System;
using System.Windows.Forms;
using System.IO;

namespace EmployeeAttendance
{
    public partial class Form1 : Form
    {
        private const string UserDataFilePath = "UserData.txt";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            var m = MessageBox.Show("Voulez-vous vous connecter?", "Login",MessageBoxButtons.OKCancel);

            if (m == DialogResult.OK)
            {
                if (AuthenticateUser(username, password))
                {
                    Employee em = new Employee();
                    em.Show();
                }

                else
                {
                    MessageBox.Show("Invalid username or password");
                }
            }

        }

        private bool AuthenticateUser(string username, string password)
        {
            string[] lines = File.ReadAllLines(@"C:\Users\oroum\OneDrive\Bureau\Logiciel C#\EmployeeAttendance\UserData.txt");

            foreach (var line in lines)
            {
                string[] parts = line.Split(',');
                if (parts.Length == 2)
                {
                    string stroredUsername = parts[0];
                    string stroredPassword = parts[1];

                    if (username == stroredUsername && password == stroredPassword)
                    {
                        return true;//Authentification réussi
                    }
                }
            }
            return false;// Authentification échoué

        }

    }
}
