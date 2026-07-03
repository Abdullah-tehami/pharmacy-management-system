using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PharmacyManagementSystem
{
    public partial class LoginForm : Form
    {
        DataClasses1DataContext db = new DataClasses1DataContext();
        public LoginForm()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(txtUsername.Text =="" || txtPassword.Text == "")
            {
                MessageBox.Show("Please Fill the required field");
                return;
            }
            var obj = db.users.Where(x => x.Username == txtUsername.Text && x.password == txtPassword.Text).FirstOrDefault();
            if(obj != null)
            {
                this.Hide();
                new Form1().Show();
            }
            else
            {
                lblError.Text = "Username or Password Incorrect";
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void checkBox1_MouseClick(object sender, MouseEventArgs e)
        {
            if(checkBox1.Checked==true)
            {
                txtPassword.PasswordChar = char.MinValue;
            }
            else
            {
                txtPassword.PasswordChar = '*';
            }
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }
    }
}
