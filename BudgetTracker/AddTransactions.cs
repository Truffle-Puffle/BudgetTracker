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
using Guna.UI2.WinForms;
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

            // Load categories after the logged-in user is assigned
            if (cmbTransType.SelectedItem != null)
            {
                LoadCategories(cmbTransType.SelectedItem.ToString());
            }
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
            if (loggedInUser == null)
            {
                cmbCategory.Items.Clear();
                return;
            }

            try
            {
                cmbCategory.Items.Clear();

                DBConnection db = new DBConnection();

                // Get default categories and custom categories belonging to this user
                var categoryFilter =
                    Builders<Categories>.Filter.Eq(c => c.Type, type) &
                    (
                        Builders<Categories>.Filter.Eq(c => c.IsDefault, true) |
                        Builders<Categories>.Filter.Eq(c => c.UserId, loggedInUser.Id)
                    );

                var categories = db.Categories
                    .Find(categoryFilter)
                    .SortBy(c => c.CategoryName)
                    .ToList();

                // Add category names to the dropdown
                foreach (var category in categories)
                {
                    if (!cmbCategory.Items.Contains(category.CategoryName))
                    {
                        cmbCategory.Items.Add(category.CategoryName);
                    }
                }

                // Select the first available category
                if (cmbCategory.Items.Count > 0)
                {
                    cmbCategory.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading categories: " + ex.Message);
            }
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

        private void cmbTransType_SelectedIndexChanged_2(object sender, EventArgs e)
        {

        }





        private void btnAddCategory_Click(object sender, EventArgs e)
        {
            // Make sure a user is logged in
            if (loggedInUser == null)
            {
                MessageBox.Show("No logged-in user was found.");
                return;
            }

            // Get the currently selected transaction type
            if (cmbTransType.SelectedItem == null)
            {
                MessageBox.Show("Please select a transaction type first.");
                return;
            }

            string categoryType = cmbTransType.SelectedItem.ToString();

            // Create a small pop-up window
            using (Form prompt = new Form())
            {
                prompt.Text = "Add Custom Category";
                prompt.Size = new Size(350, 190);
                prompt.StartPosition = FormStartPosition.CenterParent;
                prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
                prompt.MaximizeBox = false;
                prompt.MinimizeBox = false;

                Guna2HtmlLabel lblName = new Guna2HtmlLabel
                {
                    Text = "Enter category name:",
                    Location = new Point(20, 20),
                    AutoSize = true
                };

                Guna2TextBox txtName = new Guna2TextBox
                {
                    Location = new Point(20, 50),
                    Width = 290,
                    Height = 36,
                    BorderRadius = 8,
                    FillColor = Color.White,
                    ForeColor = Color.FromArgb(38, 59, 50)
                };

                Guna2Button btnSave = new Guna2Button
                {
                    Text = "Save",
                    Location = new Point(55, 100),
                    Width = 100,
                    Height = 38,
                    BorderRadius = 18,
                    FillColor = Color.FromArgb(0, 64, 0),
                    ForeColor = Color.FromArgb(255, 255, 153)
                };

                Guna2Button btnCancel = new Guna2Button
                {
                    Text = "Cancel",
                    Location = new Point(175, 100),
                    Width = 100,
                    Height = 38,
                    BorderRadius = 18,
                    FillColor = Color.FromArgb(0, 64, 0),
                    ForeColor = Color.FromArgb(255, 255, 153),
                    DialogResult = DialogResult.Cancel
                };

                btnSave.Click += (s, args) =>
                {
                    string categoryName = txtName.Text.Trim();

                    if (string.IsNullOrWhiteSpace(categoryName))
                    {
                        MessageBox.Show("Please enter a category name.");
                        return;
                    }

                    try
                    {
                        DBConnection db = new DBConnection();

                        // Find default and current user's categories of this type
                        var categoryFilter =
                            Builders<Categories>.Filter.Eq(c => c.Type, categoryType) &
                            (
                                Builders<Categories>.Filter.Eq(c => c.IsDefault, true) |
                                Builders<Categories>.Filter.Eq(c => c.UserId, loggedInUser.Id)
                            );

                        var existingCategories = db.Categories
                            .Find(categoryFilter)
                            .ToList();

                        // Prevent duplicate category names
                        bool alreadyExists = existingCategories.Any(c =>
                            string.Equals(
                                c.CategoryName,
                                categoryName,
                                StringComparison.OrdinalIgnoreCase
                            )
                        );

                        if (alreadyExists)
                        {
                            MessageBox.Show("This category already exists.");
                            return;
                        }

                        // Create and save the custom category
                        Categories newCategory = new Categories
                        {
                            UserId = loggedInUser.Id,
                            CategoryName = categoryName,
                            Type = categoryType,
                            IsDefault = false
                        };

                        db.Categories.InsertOne(newCategory);

                        // Refresh the dropdown and select the new category
                        LoadCategories(categoryType);
                        cmbCategory.SelectedItem = categoryName;

                        MessageBox.Show("Custom category added successfully!");

                        prompt.DialogResult = DialogResult.OK;
                        prompt.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error adding category: " + ex.Message);
                    }
                };

                prompt.Controls.Add(lblName);
                prompt.Controls.Add(txtName);
                prompt.Controls.Add(btnSave);
                prompt.Controls.Add(btnCancel);

                prompt.AcceptButton = btnSave;
                prompt.CancelButton = btnCancel;

                prompt.ShowDialog(this);
            }
        }
    }
}
//Wag na mag dagdag, pagod nako. Kayo gumawa pag gusto ng dagdag <Xandra maganda>