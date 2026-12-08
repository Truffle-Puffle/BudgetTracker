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
        public static Users LoggedInUser { get; private set; }

        public Login()
        {
            InitializeComponent();
            panelOverlay.BackColor = Color.FromArgb(120, 0, 0, 0);
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            
        }

        // Event handler for the "Sign Up" link click event
        private void linkSignUp_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            using (SignUp signUpForm = new SignUp())
            {
                signUpForm.ShowDialog();
            }
            this.Show();
        }

        // Event handler for the "Login" button click event
        private async void btnLogin_Click(object sender, EventArgs e)
        {
            
            string email = txtEmail.Text.Trim().ToLowerInvariant();
            string password = txtPassword.Text;

            // Checks if the email and password fields are filled
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter your email and password.");
                return;
            }

            try
            {
                DBConnection db = new DBConnection();

                // Checks if the email is in a valid format
                Users loggedInUser = await db.User
                    .Find(u => u.Email == email)
                    .FirstOrDefaultAsync();

                // Checks if the user exists in the database
                if (loggedInUser == null)
                {
                    MessageBox.Show("Account not found.");
                    return;
                }

                // Verifies the password using the Password class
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

                LoggedInUser = loggedInUser;

                // Make sure all default categories exist in MongoDB
                CategoryInitializer.EnsureDefaultCategories();

                Dashboard dashboard = new Dashboard(loggedInUser);
                dashboard.FormClosed += (s, args) => this.Close();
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

//cute si xandra