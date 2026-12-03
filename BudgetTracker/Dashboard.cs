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
            LoggedInUser = user;

            lblWelcome.Text = "Hi, " + LoggedInUser.Name + "!";
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {

        }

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
                new Login().Show();
                this.Close();
            }
        }

        private void panelIncome_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tlpDashboard_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panelHeader_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblBalance_Click(object sender, EventArgs e)
        {

        }

        private void lblDate_Click(object sender, EventArgs e)
        {

        }

        private void btnTransactions_Click(object sender, EventArgs e)
        {
            Transactions transactions = new Transactions();
            transactions.Show();

            this.Hide();
        }

        private void lblWelcome_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
