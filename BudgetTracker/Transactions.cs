using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Guna.UI2.Native.WinApi;

namespace BudgetTracker
{
    public partial class Transactions : Form
    {
        private Users loggedInUser;
        private List<Transaction> allTransactions = new List<Transaction>();


        public Transactions() : this(Login.LoggedInUser)
        {
        }

        private void InitializeTransactions()
        {
            InitializeComponent();

            cmbTransFilter.Items.Clear();

            cmbTransFilter.Items.Add("All");
            cmbTransFilter.Items.Add("Income");
            cmbTransFilter.Items.Add("Expense");

            cmbTransFilter.DropDownStyle = ComboBoxStyle.DropDownList;

            cmbTransFilter.SelectedIndexChanged -= cmbTransFilter_SelectedIndexChanged;
            cmbTransFilter.SelectedIndexChanged += cmbTransFilter_SelectedIndexChanged;

            cmbTransFilter.SelectedIndex = 0;

            txtSearchTrans.TextChanged += txtSearchTrans_TextChanged;
            txtSearchTrans.Enter += txtSearchTrans_Enter;
            txtSearchTrans.Leave += txtSearchTrans_Leave;
            txtSearchTrans.Text = "Search...";
            txtSearchTrans.ForeColor = Color.Gray;
        }

        public Transactions(Users user)
        {
            InitializeTransactions();
            loggedInUser = user;
            this.Load += Transactions_Load;
        }

        private async void Transactions_Load(object sender, EventArgs e)
        {
            await LoadTransactions();

        }




        private async Task LoadTransactions()
        {
            if (loggedInUser == null)
            {
                MessageBox.Show("No logged-in user was found.");
                return;
            }

            try
            {
                DBConnection db = new DBConnection();

                var transactions = await db.Transactions
                    .Find(t => t.UserId == loggedInUser.Id)
                    .SortByDescending(t => t.TransactionDate)
                    .ToListAsync();

                allTransactions = transactions;

                ApplyTransFilter();

                await LoadTransactionSummary();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading transactions: " + ex.Message);
            }
        }







        private void ApplyTransFilter()
        {
            string selectedType = cmbTransFilter.SelectedItem?.ToString() ?? "All";
            string searchText = txtSearchTrans.Text == "Search..."
                ? ""
                : txtSearchTrans.Text.Trim().ToLower();

            var filteredTransactions = allTransactions.AsEnumerable();

            if (selectedType == "Income")
            {
                filteredTransactions = filteredTransactions
                    .Where(t => string.Equals(t.Type, "Income", StringComparison.OrdinalIgnoreCase));
            }
            else if (selectedType == "Expense")
            {
                filteredTransactions = filteredTransactions
                    .Where(t => string.Equals(t.Type, "Expense", StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                filteredTransactions = filteredTransactions.Where(t =>
                    (t.Type ?? "").IndexOf(searchText, StringComparison.CurrentCultureIgnoreCase) >= 0 ||
                    (t.Category ?? "").IndexOf(searchText, StringComparison.CurrentCultureIgnoreCase) >= 0 ||
                    (t.Description ?? "").IndexOf(searchText, StringComparison.CurrentCultureIgnoreCase) >= 0 ||
                    t.Amount.ToString("N2").IndexOf(searchText, StringComparison.CurrentCultureIgnoreCase) >= 0
                );
            }

            var result = filteredTransactions.ToList();

            dgvTransactions.DataSource = null;
            dgvTransactions.DataSource = result;

            foreach (DataGridViewColumn column in dgvTransactions.Columns)
            {
                if (column.DataPropertyName == "Amount" || column.Name == "Amount")
                {
                    column.DefaultCellStyle.Format = "₱#,##0.00";
                }

                if (column.DataPropertyName == "TransactionDate" || column.Name == "Date")
                {
                    column.DefaultCellStyle.Format = "MM/dd/yyyy";
                }
            }


            if (dgvTransactions.Columns.Contains("Id"))
                dgvTransactions.Columns["Id"].Visible = false;

            if (dgvTransactions.Columns.Contains("UserId"))
                dgvTransactions.Columns["UserId"].Visible = false;

            if (dgvTransactions.Columns.Contains("CreatedAt"))
                dgvTransactions.Columns["CreatedAt"].Visible = false;
        }



        private void txtSearchTrans_TextChanged(object sender, EventArgs e)
        {
            ApplyTransFilter();
        }

        private void cmbTransFilter_SelectedIndexChanged(object sender, EventArgs e)
        {


            ApplyTransFilter();
        }



        private async Task LoadTransactionSummary()
        {
            if (loggedInUser == null)
                return;

            try
            {
                DBConnection db = new DBConnection();

                var transactions = await db.Transactions
                    .Find(t => t.UserId == loggedInUser.Id)
                    .ToListAsync();

                decimal totalIncome = transactions
                    .Where(t => string.Equals(t.Type, "Income", StringComparison.OrdinalIgnoreCase))
                    .Sum(t => t.Amount);

                decimal totalExpenses = transactions
                    .Where(t => string.Equals(t.Type, "Expense", StringComparison.OrdinalIgnoreCase))
                    .Sum(t => t.Amount);

                int totalTransactions = transactions.Count;

                lblTotalIncome.Text = "₱" + totalIncome.ToString("N2");
                lblTotalExp.Text = "₱" + totalExpenses.ToString("N2");
                lblTotalTransAmount.Text = totalTransactions.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading transaction summary: " + ex.Message);
            }
        }


        private void txtSearchTrans_Enter(object sender, EventArgs e)
        {
            if (txtSearchTrans.Text == "Search...")
            {
                txtSearchTrans.Text = "";
                txtSearchTrans.ForeColor = Color.Black;
            }
        }

        private void txtSearchTrans_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearchTrans.Text))
            {
                txtSearchTrans.Text = "Search...";
                txtSearchTrans.ForeColor = Color.Gray;
            }
        }

        private async void btnAddTrans_Click_1(object sender, EventArgs e)
        {
            AddTransactions addTrans = new AddTransactions(loggedInUser);

            if (addTrans.ShowDialog() == DialogResult.OK)
            {
                await LoadTransactions();
            }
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

        private void panelHeader_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2CustomGradientPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private async void btnEdit_Click(object sender, EventArgs e)
        {
            // Dinoudouble check kung my selected transaction sa dgv <Xandra maganda>
            if (dgvTransactions.CurrentRow == null ||
                dgvTransactions.CurrentRow.DataBoundItem == null)
            {
                MessageBox.Show("Please select a transaction to edit.");
                return;
            }

            // Get the Transaction object from the selected row <Xandra maganda>
            Transaction selectedTransaction =
                dgvTransactions.CurrentRow.DataBoundItem as Transaction;

            if (selectedTransaction == null)
                return;

          
            AddTransactions editForm =
                new AddTransactions(loggedInUser, selectedTransaction);

            if (editForm.ShowDialog() == DialogResult.OK)
            {
                await LoadTransactions();
            }
        }

        private async void btnDeleteTrans_Click(object sender, EventArgs e)
        {
            if (dgvTransactions.CurrentRow == null ||
                dgvTransactions.CurrentRow.DataBoundItem == null)
            {
                MessageBox.Show("Please select a transaction to delete.");
                return;
            }

            Transaction selectedTransaction =
                dgvTransactions.CurrentRow.DataBoundItem as Transaction;

            if (selectedTransaction == null)
                return;

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to delete this transaction?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                DBConnection db = new DBConnection();

                // Dinidelete depende kung sino User <Xandra maganda>
                var filter = Builders<Transaction>.Filter.And(
                    Builders<Transaction>.Filter.Eq(t => t.Id, selectedTransaction.Id),
                    Builders<Transaction>.Filter.Eq(t => t.UserId, loggedInUser.Id)
                );

                var result = await db.Transactions.DeleteOneAsync(filter);

                if (result.DeletedCount > 0)
                {
                    MessageBox.Show(
                        "Transaction deleted successfully!",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    await LoadTransactions();
                }
                else
                {
                    MessageBox.Show("Transaction could not be found or was already deleted.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting transaction: " + ex.Message);
            }
        }

        private void guna2CustomGradientPanel1_Paint_1(object sender, PaintEventArgs e)
        {

        }

       
        private void btnBack_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard(loggedInUser);
            dashboard.FormClosed += (s, args) => this.Close();
            dashboard.Show();

            this.Hide();
        }
    }
}