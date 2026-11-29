using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MongoDB.Driver;

namespace BudgetTracker
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
            panelOverlay.BackColor = Color.FromArgb(120, 0, 0, 0);


        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void linkSignUp_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (SignUp signup = new SignUp())
            {
                this.Hide();
                signup.ShowDialog();
                this.Show();
            }
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            
            string email = txtEmail.Text.Trim().ToLowerInvariant();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter your email and password.");
                return;
            }

            try
            {
                DBConnection db = new DBConnection();

                Users loggedInUser = await db.User
                    .Find(u => u.Email == email)
                    .FirstOrDefaultAsync();

                if (loggedInUser == null)
                {
                    MessageBox.Show("Account not found.");
                    return;
                }

                bool passwordIsCorrect = Password.VerifyPassword(
                    password,
                    loggedInUser.PasswordHash
                );

                if (!passwordIsCorrect)
                {
                    MessageBox.Show("Incorrect password.");
                    return;
                }

                MessageBox.Show("Login successful!");

                Dashboard dashboard = new Dashboard(loggedInUser);
                dashboard.Show();

                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Login failed: " + ex.Message);
            }
        }

        private void cbShowPass_CheckedChanged(object sender, EventArgs e)
        {
            if (cbShowPass.Checked)
            {
                txtPassword.UseSystemPasswordChar = false;
            }
            else
            {
                txtPassword.UseSystemPasswordChar = true;
            }
        }
    }
}

