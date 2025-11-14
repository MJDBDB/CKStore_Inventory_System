namespace CKStore_Inventory_System
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        // Closes the Login Form
        private void close_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // Switches to Register Form
        private void login_register_Click(object sender, EventArgs e)
        {
            RegisterForm regForm = new RegisterForm();
            regForm.Show();

            this.Hide();
        }
    }
}
