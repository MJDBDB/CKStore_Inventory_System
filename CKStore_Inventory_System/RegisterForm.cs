using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CKStore_Inventory_System
{
    public partial class RegisterForm : Form
    {
        SqlConnection Database = new SqlConnection("Data Source=COMPLAB309-PC45\\SQLEXPRESS;Initial Catalog=CKStoreDb;Integrated Security=True;Pooling=False;Encrypt=True;Trust Server Certificate=True");
        public RegisterForm()
        {
            InitializeComponent();
        }

        // Closes the Register Form
        private void close_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        //Switches to login form
        private void register_signIn_Click(object sender, EventArgs e)
        {
            Form1 loginform = new Form1();
            loginform.Show();

            this.Hide();
        }
        // Checks for Empty Fields
        public bool emptyField()
        {
            if (register_cPassword.Text == " " || register_password.Text == "" || register_username.Text == "")
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        // No function yet
        // but will add register function soon
        private void register_signup_btn_Click(object sender, EventArgs e)
        {

        }
    }
}
