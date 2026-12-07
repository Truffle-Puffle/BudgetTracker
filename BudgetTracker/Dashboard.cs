using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BudgetTracker
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();

            lblDate.Text = DateTime.Now.ToString("dddd, MMMM dd, yyyy").ToUpper();
        }

        public Users LoggedInUser { get; set; }

        public Dashboard(Users user) : this()
        {
            LoggedInUser = user ?? throw new ArgumentNullException(nameof(user), "A logged-in user is required.");

            lblWelcome.Text = "Hi, " + LoggedInUser.Name + "!";
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {

        }

        //               ---==================---
        //                  Navigation buttons
        //               ---==================---

        private void btnAddBudget_Click(object sender, EventArgs e)
        {
            AddBudgetForm addBudgetForm = new AddBudgetForm();
            addBudgetForm.FormClosed += (s, args) => this.Close();
            addBudgetForm.Show();

            this.Hide();
        }

        private void btnSavings_Click(object sender, EventArgs e)
        {
            SavingsForm savingsForm = new SavingsForm();
            savingsForm.FormClosed += (s, args) => this.Close();
            savingsForm.Show();

            this.Hide();
        }

        private void btnTransactions_Click(object sender, EventArgs e)
        {
            Transactions transactions = new Transactions(LoggedInUser);
            transactions.FormClosed += (s, args) => this.Close();
            transactions.Show();

            this.Hide();
        }

        // Logout button click event handler
        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
            "Logout?",
            "Confirm",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                Login loginForm = new Login();
                loginForm.FormClosed += (s, args) => this.Close();
                loginForm.Show();

                this.Hide();
            }
        }

        private void lblDate_Click(object sender, EventArgs e)
        {

        }

        private void btnCalendar_Click(object sender, EventArgs e)
        {
            Calendar calendar = new Calendar(LoggedInUser);
            calendar.FormClosed += (s, args) => this.Close();
            calendar.Show();

            this.Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
