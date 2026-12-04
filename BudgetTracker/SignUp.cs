using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace BudgetTracker
{
    public partial class SignUp : Form
    {
        public SignUp()
        {
            InitializeComponent();
            panelOverlay.BackColor = Color.FromArgb(120, 0, 0, 0);

        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void SignUp_Load(object sender, EventArgs e)
        {

        }


        private async void btnSignUp_Click(object sender, EventArgs e)
        {
            string name = txtUserName.Text.Trim();
            string email = txtEmail.Text.Trim().ToLowerInvariant();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPass.Text;

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(confirmPassword))
                
                
                
               
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            try
            {
                MailAddress address = new MailAddress(email);

                if (address.Address != email)
                {
                    MessageBox.Show("Please enter a valid email address.");
                    return;
                }
            }
            catch
            {
                MessageBox.Show("Please enter a valid email address.");
                return;
            }

            if (!Password.IsPasswordValid(password))
            {
                MessageBox.Show(
                    "Password must have at least 8 characters, " +
                    "one uppercase letter, one lowercase letter, " +
                    "one number, and one special character."
                );
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Passwords do not match.");
                return;
            }

            try
            {
                DBConnection db = new DBConnection();

                var existingUser = await db.User
                    .Find(u => u.Email == email)
                    .FirstOrDefaultAsync();

                if (existingUser != null)
                {
                    MessageBox.Show("This email is already registered.");
                    return;
                }

                Users newUser = new Users
                {
                    Name = name,
                    Email = email,
                    PasswordHash = Password.HashPassword(password),
                    Role = "User",
                    CreatedAt = DateTime.UtcNow
                };

                await db.User.InsertOneAsync(newUser);

                MessageBox.Show(
                    "Registration successful! You can now log in.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Registration failed: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

            }
        }

        private void cbShowPass_CheckedChanged(object sender, EventArgs e)
        {
            if (cbPassword.Checked)
            {
                txtPassword.UseSystemPasswordChar = false;
                txtConfirmPass.UseSystemPasswordChar = false;
            }
            else
            {
                txtPassword.UseSystemPasswordChar = true;
                txtConfirmPass.UseSystemPasswordChar = true;
            }
        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {

        }

        private void cbConfirmPass_CheckedChanged(object sender, EventArgs e)
        {
            if (cbPassword.Checked)
            {
                txtPassword.UseSystemPasswordChar = false;
                txtConfirmPass.UseSystemPasswordChar = false;
            }
            else
            {
                txtPassword.UseSystemPasswordChar = true;
                txtConfirmPass.UseSystemPasswordChar = true;
            }
        }

        private void panelRight_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
