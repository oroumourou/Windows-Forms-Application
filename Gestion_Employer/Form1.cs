namespace Gestion_Employer
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            Employés EmployésInfo = new Employés();

            EmployésInfo.Show();
            this.Hide();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            EmployerInfo EmployerInfo = new EmployerInfo();

            EmployerInfo.Show();
            this.Hide();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
