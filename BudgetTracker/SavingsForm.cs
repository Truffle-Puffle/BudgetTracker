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
    public partial class SavingsForm : Form
    {
        public SavingsForm()
        {
            InitializeComponent();

            lblDate.Text = DateTime.Now.ToString("dddd, MMMM dd, yyyy").ToUpper();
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

        private void btnTransactions_Click(object sender, EventArgs e)
        {
            Transactions transactions = new Transactions(Login.LoggedInUser);
            transactions.FormClosed += (s, args) => this.Close();
            transactions.Show();

            this.Hide();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard(Login.LoggedInUser);
            dashboard.FormClosed += (s, args) => this.Close();
            dashboard.Show();

            this.Hide();
        }

        private void btnSavings_Click(object sender, EventArgs e)
        {

        }

        private void lblDate_Click(object sender, EventArgs e)
        {

        }
    }
}
