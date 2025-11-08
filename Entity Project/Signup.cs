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
    public partial class Signup : Form
    {
        public Signup()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var db = Global.DbContext;
            var name = textBoxUserName.Text.Trim();
            var email = textBoxUserEmail.Text.Trim();
            var password = textBoxUserPassword.Text;
            var confirmPassword = textBoxConfirmPassword.Text;
            if (string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Email is required.");
                return;
            }
            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Password is required.");
                return;
            }
            if (password != confirmPassword)
            {
                MessageBox.Show("Passwords do not match.");
                return;
            }
            if (db.Users.Any(u => u.Email == email))
            {
                MessageBox.Show("Email is already registered.");
                return;
            }
            var newUser = new User
            {
                Name = name,
                Email = email,
                Password = password
            };
            try
            {
                db.Users.Add(newUser);
                db.SaveChanges();


            }
            catch (Exception ex)
            {
                MessageBox.Show("ERROR:\n" + ex.InnerException?.Message ?? ex.Message);
            }
            MessageBox.Show("Signup successful! You can now log in.");

            Login loginForm = new Login();
            loginForm.Show();



        }

        private void Signup_Load(object sender, EventArgs e)
        {
            textBoxUserPassword.PasswordChar = '*';
            textBoxConfirmPassword.PasswordChar = '*';
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            Login loginForm = new Login();
            loginForm.Show();

        }

        private void linkLabelLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Login loginForm = new Login();
            loginForm.Show();
            this.Hide();

        }
    }
}
