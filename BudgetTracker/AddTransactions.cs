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
    public partial class AddTransactions : Form
    {
        private Users loggedInUser;

        public AddTransactions()
        {
            InitializeComponent();

            cmbTransType.Items.Add("Income");
            cmbTransType.Items.Add("Expense");

            cmbTransType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;

            cmbTransType.SelectedIndexChanged +=
            cmbTransType_SelectedIndexChanged;

            cmbTransType.SelectedIndex = 0;
        }

        public AddTransactions(Users user) : this()
        {
            loggedInUser = user;
        }



        private void cmbTransType_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbCategory.Items.Clear();

            if (cmbTransType.SelectedItem.ToString() == "Income")
            {
                cmbCategory.Items.AddRange(new string[]
                {
            "Salary",
            "Allowance",
            "Business",
            "Freelance",
            "Gift",
            "Other"
                });
            }
            else
            {
                cmbCategory.Items.AddRange(new string[]
                {
            "Food",
            "Transportation",
            "Bills",
            "Shopping",
            "Entertainment",
            "Health",
            "Education",
            "Other"
                });
            }

            cmbCategory.SelectedIndex = 0;
        }



        private void btnCancel_Click_1(object sender, EventArgs e)
        {
           

            this.Close();
        }

        private void AddTransactions_Load(object sender, EventArgs e)
        {

        }

        private void cmbTransType_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private async void btnSave_Click(object sender, EventArgs e)
        {

            string type = cmbTransType.Text;
            string category = cmbCategory.Text;
            string description = txtDescription.Text.Trim();

            if (string.IsNullOrWhiteSpace(type) ||
                string.IsNullOrWhiteSpace(category))
            {
                MessageBox.Show("Please select a transaction type and category.");
                return;
            }

            if (!decimal.TryParse(txtAmount.Text, out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Please enter a valid amount greater than zero.");
                txtAmount.Focus();
                return;
            }

            if (loggedInUser == null)
            {
                MessageBox.Show("No logged-in user was found.");
                return;
            }

            try
            {
                DBConnection db = new DBConnection();

                Transaction newTransaction = new Transaction
                {
                    UserId = loggedInUser.Id,
                    Type = type,
                    Category = category,
                    Amount = amount,
                    Description = description,
                    TransactionDate = dtpDate.Value,
                    CreatedAt = DateTime.UtcNow
                };

                await db.Transactions.InsertOneAsync(newTransaction);

                MessageBox.Show(
                    "Transaction saved successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving transaction: " + ex.Message);
            }
        }

    }
}
