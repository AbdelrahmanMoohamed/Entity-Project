using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Entity_Project
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void button1_Login(object sender, EventArgs e)
        {
            var db = Global.DbContext;
            var email = textBoxEmail.Text.Trim();
            var password = textBoxPassword.Text;
            var user = db.Users.FirstOrDefault(u => u.Email == email && u.Password == password);
            if (user != null)
            {
                Global.CurrentUserId = user.Id;
                
                MessageBox.Show("Login successful!");
                Container container = new Container();
                container.ShowDialog();
            }
            else
            {
                MessageBox.Show("Invalid email or password. Please try again.");
            }
           


        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Signup signupForm = new Signup();
            signupForm.FormClosed += (s, args) => this.Show();

            signupForm.ShowDialog();
            this.Hide();
        }

        private void Login_Load(object sender, EventArgs e)
        {
            textBoxPassword.PasswordChar = '*';
        }
    }
}
