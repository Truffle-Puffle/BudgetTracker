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
    public partial class Transactions : Form
    {
        public Transactions()
        {
            InitializeComponent();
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
                new Login().Show();
                this.Close();
            }
        }

        //               ---==================---
        //                  Navigation buttons
        //               ---==================---

        private void btnAddBudget_Click(object sender, EventArgs e)
        {
            AddBudgetForm addBudgetForm = new AddBudgetForm();
            addBudgetForm.Show();

            this.Hide();
        }

        private void btnSavings_Click(object sender, EventArgs e)
        {
            SavingsForm savingsForm = new SavingsForm();
            savingsForm.Show();

            this.Hide();
        }
    }
}
