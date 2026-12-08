using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MongoDB.Driver;   

namespace BudgetTracker
{
    public partial class AddTransactions : Form
    {
        private Users loggedInUser;
        private Transaction editingTransaction = null;
        private DBConnection db = new DBConnection();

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


        // Nag oopen ng form para sa edit ng transaction(Selected trans mo) <Xandra maganda>
        public AddTransactions(Users user, Transaction transaction) : this(user)
        {
            if (transaction == null)
                throw new ArgumentNullException(nameof(transaction));

            editingTransaction = transaction;
            dtpDate.MaxDate = DateTime.Today;

            cmbTransType.SelectedItem = transaction.Type;
            LoadCategories(transaction.Type);
            cmbCategory.SelectedItem = transaction.Category;

            txtAmount.Text = transaction.Amount.ToString(CultureInfo.CurrentCulture);
            txtDescription.Text = transaction.Description;
            dtpDate.Value = transaction.TransactionDate <= dtpDate.MaxDate
                ? transaction.TransactionDate
                : dtpDate.MaxDate;
        }


        private void cmbTransType_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadCategories(cmbTransType.SelectedItem?.ToString());
        }

        private void LoadCategories(string type)
        {
            cmbCategory.Items.Clear();

            if (string.Equals(type, "Income", StringComparison.OrdinalIgnoreCase))
            {
                cmbCategory.Items.AddRange(new[]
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
                cmbCategory.Items.AddRange(new[]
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



        private void cmbTransType_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }



        // Saves a new transaction or nag uupdate ng bago
        private async void btnSave_Click_1(object sender, EventArgs e)
        {
            string type = cmbTransType.Text;
            string category = cmbCategory.Text;
            string description = txtDescription.Text.Trim();

            // Chinecheck kung nafill yung required selections
            if (string.IsNullOrWhiteSpace(type) ||
                string.IsNullOrWhiteSpace(category))
            {
                MessageBox.Show("Please select a transaction type and category.");
                return;
            }

            // Chinicheck kung valid ba yung amount na nainput <Xandra cutie>
            bool parsedAmount = decimal.TryParse(
                txtAmount.Text.Trim(),
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out decimal amount);

            if (!parsedAmount)
            {
                parsedAmount = decimal.TryParse(
                    txtAmount.Text.Trim(),
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out amount);
            }

            if (!parsedAmount || amount <= 0)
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

            btnSave.Enabled = false;

            try
            {
                if (editingTransaction == null)
                {
                    // ADD: Create and save a new transaction <Xandra maganda>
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
                }
                else
                {
                    // EDIT: Find the selected transaction belonging to this user.
                    var filter = Builders<Transaction>.Filter.And(
                        Builders<Transaction>.Filter.Eq(t => t.Id, editingTransaction.Id),
                        Builders<Transaction>.Filter.Eq(t => t.UserId, loggedInUser.Id)
                    );

                    // Etoh nag peprepare ng update definition para sa transaction na naedit <Xandra maganda>
                    var update = Builders<Transaction>.Update
                        .Set(t => t.Type, type)
                        .Set(t => t.Category, category)
                        .Set(t => t.Amount, amount)
                        .Set(t => t.Description, description)
                        .Set(t => t.TransactionDate, dtpDate.Value);

                    // Update ng transactions sa mongo <Xandra maganda>
                    var result = await db.Transactions.UpdateOneAsync(filter, update);

                    if (result.MatchedCount == 0)
                    {
                        MessageBox.Show("The transaction could not be found.");
                        return;
                    }
                }

                MessageBox.Show(
                    editingTransaction == null
                        ? "Transaction saved successfully!"
                        : "Transaction updated successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // Para mag reload yung transaction sa dashboard after mag save or edit <Xandra maganda>
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving transaction: " + ex.Message);
            }
            finally
            {
                btnSave.Enabled = true;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void AddTransactions_Load_1(object sender, EventArgs e)
        {
            dtpDate.MaxDate = DateTime.Today;

        }
    }
}
//Wag na mag dagdag, pagod nako. Kayo gumawa pag gusto ng dagdag <Xandra maganda>