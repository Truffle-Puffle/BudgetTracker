using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MongoDB.Driver;   

namespace BudgetTracker
{
    public partial class CategoryLimitForm : Form
    {
        public CategoryLimitForm()
        {
            InitializeComponent();
        }


        private void CategoryLimitForm_Load(object sender, EventArgs e)
        {
            // Set the month dropdown to all twelve months.
            cmbMonth.Items.Clear();

            for (int month = 1; month <= 12; month++)
            {
                cmbMonth.Items.Add(
                    new DateTime(2000, month, 1).ToString("MMMM")
                );
            }

            // Select the current month.
            cmbMonth.SelectedIndex = DateTime.Now.Month - 1;

            // Set the year input.
            numYear.Minimum = 2020;
            numYear.Maximum = 2100;
            numYear.Value = DateTime.Now.Year;

            // Set the allowed spending limit.
            numLimitAmount.Minimum = 0;
            numLimitAmount.Maximum = 10000000;
            numLimitAmount.DecimalPlaces = 2;

            // Load the user's Expense categories.
            LoadExpenseCategories();
        }

        private void LoadExpenseCategories()
        {
            try
            {
                Users loggedInUser = Login.LoggedInUser;

                if (loggedInUser == null)
                {
                    MessageBox.Show("No logged-in user was found.");
                    return;
                }

                DBConnection db = new DBConnection();

                // Get default Expense categories and this user's custom
                // Expense categories only.
                var filter =
                    Builders<Categories>.Filter.Eq(c => c.Type, "Expense") &
                    (
                        Builders<Categories>.Filter.Eq(c => c.IsDefault, true) |
                        Builders<Categories>.Filter.Eq(c => c.UserId, loggedInUser.Id)
                    );

                List<Categories> categories = db.Categories
                    .Find(filter)
                    .SortBy(c => c.CategoryName)
                    .ToList();

                // Display category names while keeping their MongoDB IDs.
                cmbCategory.DataSource = null;
                cmbCategory.DisplayMember = "CategoryName";
                cmbCategory.ValueMember = "Id";
                cmbCategory.DataSource = categories;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading Expense categories: " + ex.Message
                );
            }
        }


        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                Users loggedInUser = Login.LoggedInUser;

                if (loggedInUser == null)
                {
                    MessageBox.Show("No logged-in user was found.");
                    return;
                }

                // Make sure an expense category is selected.
                if (cmbCategory.SelectedValue == null)
                {
                    MessageBox.Show("Please select an expense category.");
                    return;
                }

                // Make sure the monthly limit is greater than zero.
                if (numLimitAmount.Value <= 0)
                {
                    MessageBox.Show("Please enter a limit greater than zero.");
                    return;
                }

                DBConnection db = new DBConnection();

                // Get the selected category's MongoDB ID.
                MongoDB.Bson.ObjectId categoryId =
                    (MongoDB.Bson.ObjectId)cmbCategory.SelectedValue;

                int selectedMonth = cmbMonth.SelectedIndex + 1;
                int selectedYear = (int)numYear.Value;

                // Check if a limit already exists for this category
                // and month for the logged-in user.
                var existingLimit = db.CategoryBudgets.Find(b =>
                    b.UserId == loggedInUser.Id &&
                    b.CategoryId == categoryId &&
                    b.Month == selectedMonth &&
                    b.Year == selectedYear
                ).FirstOrDefault();

                if (existingLimit != null)
                {
                    MessageBox.Show(
                        "A budget limit already exists for this category and month. Please edit the existing limit instead."
                    );
                    return;
                }

                // Create the new category budget.
                CategoryBudgets newLimit = new CategoryBudgets
                {
                    UserId = loggedInUser.Id,
                    CategoryId = categoryId,
                    LimitAmount = numLimitAmount.Value,
                    Month = selectedMonth,
                    Year = selectedYear,
                    CreatedAt = DateTime.Now
                };

                // Save the new limit to MongoDB.
                db.CategoryBudgets.InsertOne(newLimit);

                MessageBox.Show(
                    "Category budget limit saved successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // Clear the amount for the next entry.
                numLimitAmount.Value = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error saving category budget limit: " + ex.Message
                );
            }
        }
    }
}
