namespace Gestion_Employer_Training
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string email = Email.Text;
            string password = Password.Text;

            if (Connection(email, password))
            {
                Employer em = new Employer();
                em.Show();
            }
            else
            {
                MessageBox.Show("E-mail ou mots de passe incorrect","Connection",Mes);
            }
        }
    }
}
