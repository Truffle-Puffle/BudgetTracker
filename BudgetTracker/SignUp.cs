
using MongoDB.Driver;
using System;
using System.Drawing;
using System.Globalization;
using System.Net.Mail;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BudgetTracker
{
    public partial class SignUp : Form
    {
        public SignUp()
        {
            InitializeComponent();

            panelOverlay.BackColor = Color.FromArgb(120, 0, 0, 0);

            // Passwords are hidden by default
            txtPassword.UseSystemPasswordChar = true;
            txtConfirmPass.UseSystemPasswordChar = true;
        }

        private void SignUp_Load(object sender, EventArgs e)
        {
            // Prevent selecting a future birthday
            dtpBirthday.MaxDate = DateTime.Today;
        }

        private async void btnSignUp_Click(object sender, EventArgs e)
        {
            // Prevent multiple submissions
            btnSignUp.Enabled = false;

            try
            {
                string firstName = txtUserName.Text.Trim();
                string lastName = txtLastName.Text.Trim();
                string middleInitial = txtMI.Text.Trim();
                string email = txtEmail.Text.Trim().ToLowerInvariant();
                string password = txtPassword.Text;
                string confirmPassword = txtConfirmPass.Text;

                string gender = cmbGender.SelectedItem?.ToString() ?? "";
                string status = cmbStatus.SelectedItem?.ToString() ?? "";

                DateTime birthdayDate = dtpBirthday.Value.Date;
                string birthday = birthdayDate.ToString("yyyy-MM-dd");

                // Required field validation
                if (string.IsNullOrWhiteSpace(firstName) ||
                    string.IsNullOrWhiteSpace(lastName) ||
                    string.IsNullOrWhiteSpace(email) ||
                    string.IsNullOrWhiteSpace(password) ||
                    string.IsNullOrWhiteSpace(confirmPassword) ||
                    string.IsNullOrWhiteSpace(gender) ||
                    string.IsNullOrWhiteSpace(status) ||
                    cmbCurrency.SelectedItem == null)
                {
                    MessageBox.Show(
                        "Please fill in all required fields.",
                        "Missing Information",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                // Birthday validation
                if (birthdayDate > DateTime.Today)
                {
                    MessageBox.Show("Birthday cannot be in the future.");
                    return;
                }

                // Email validation
                try
                {
                    MailAddress address = new MailAddress(email);

                    if (!address.Address.Equals(
                        email, StringComparison.OrdinalIgnoreCase))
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

                // Password validation
                if (!Password.IsPasswordValid(password))
                {
                    MessageBox.Show(
                        "Password must have at least 8 characters, " +
                        "one uppercase letter, one lowercase letter, " +
                        "one number, and one special character."
                    );
                    return;
                }

                // Confirm password validation
                if (password != confirmPassword)
                {
                    MessageBox.Show("Passwords do not match.");
                    return;
                }

                // Connect to MongoDB
                DBConnection db = new DBConnection();

                // Check whether email is already registered
                var existingUser = await db.User
                    .Find(u => u.Email == email)
                    .FirstOrDefaultAsync();

                if (existingUser != null)
                {
                    MessageBox.Show(
                        "This email is already registered.",
                        "Duplicate Email",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                // Create new user
                Users newUser = new Users
                {
                    Name = firstName,
                    LastName = lastName,
                    MiddleInitial = middleInitial,
                    Birthday = birthday,
                    Gender = gender,
                    Status = status,
                    Email = email,
                    PasswordHash = Password.HashPassword(password),
                    Currency = cmbCurrency.SelectedItem.ToString()
                        .Split('-')[0].Trim(),
                    Role = "User",
                    CreatedAt = DateTime.UtcNow
                };

                // Save user to MongoDB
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
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                btnSignUp.Enabled = true;
            }
        }

        // Show/hide password
        private void cbShowPass_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !cbPassword.Checked;
        }

        // Show/hide confirmation password independently
        private void cbConfirmPass_CheckedChanged(object sender, EventArgs e)
        {
            txtConfirmPass.UseSystemPasswordChar = !cbConfirmPass.Checked;
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {
        }

        private void panelRight_Paint(object sender, PaintEventArgs e)
        {
        }

        private void txtConfirmPass_TextChanged(object sender, EventArgs e)
        {
        }
    }
}
