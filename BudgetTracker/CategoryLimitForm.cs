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
        public class CategoryLimitOption
        {
            public MongoDB.Bson.ObjectId Id { get; set; }
            public MongoDB.Bson.ObjectId CategoryId { get; set; }
            public decimal LimitAmount { get; set; }
            public int Month { get; set; }
            public int Year { get; set; }
            public string DisplayText { get; set; }
        }

        // Stores the ID of the category limit currently being edited.

        private MongoDB.Bson.ObjectId? selectedLimitId = null;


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

            // Load previously saved category limits.
            LoadExistingLimits();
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

                if (cmbCategory.SelectedValue == null)
                {
                    MessageBox.Show("Please select an expense category.");
                    return;
                }

                if (cmbMonth.SelectedIndex < 0)
                {
                    MessageBox.Show("Please select a month.");
                    return;
                }

                if (numLimitAmount.Value <= 0)
                {
                    MessageBox.Show("Please enter a limit greater than zero.");
                    return;
                }

                DBConnection db = new DBConnection();

                // Get the selected category and period.
                MongoDB.Bson.ObjectId categoryId =
                    (MongoDB.Bson.ObjectId)cmbCategory.SelectedValue;

                int selectedMonth = cmbMonth.SelectedIndex + 1;
                int selectedYear = (int)numYear.Value;

                // Check whether another limit already uses this
                // category, month, and year for this user.
                var duplicateFilter =
                    Builders<CategoryBudgets>.Filter.Eq(
                        b => b.UserId, loggedInUser.Id) &
                    Builders<CategoryBudgets>.Filter.Eq(
                        b => b.CategoryId, categoryId) &
                    Builders<CategoryBudgets>.Filter.Eq(
                        b => b.Month, selectedMonth) &
                    Builders<CategoryBudgets>.Filter.Eq(
                        b => b.Year, selectedYear);

                // When editing, exclude the record currently being edited.
                if (selectedLimitId.HasValue)
                {
                    duplicateFilter &=
                        Builders<CategoryBudgets>.Filter.Ne(
                            b => b.Id, selectedLimitId.Value);
                }

                var duplicate = db.CategoryBudgets
                    .Find(duplicateFilter)
                    .FirstOrDefault();

                if (duplicate != null)
                {
                    MessageBox.Show(
                        "A limit already exists for this category and month. Please choose another category or period."
                    );
                    return;
                }

                if (selectedLimitId.HasValue)
                {
                    // UPDATE an existing category limit.
                    var updateFilter =
                        Builders<CategoryBudgets>.Filter.Eq(
                            b => b.Id, selectedLimitId.Value) &
                        Builders<CategoryBudgets>.Filter.Eq(
                            b => b.UserId, loggedInUser.Id);

                    var update = Builders<CategoryBudgets>.Update
                        .Set(b => b.CategoryId, categoryId)
                        .Set(b => b.LimitAmount, numLimitAmount.Value)
                        .Set(b => b.Month, selectedMonth)
                        .Set(b => b.Year, selectedYear);

                    var result = db.CategoryBudgets.UpdateOne(
                        updateFilter, update);

                    if (result.MatchedCount == 0)
                    {
                        MessageBox.Show("The selected limit could not be found.");
                        return;
                    }

                    MessageBox.Show(
                        "Category limit updated successfully!",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                else
                {
                    // INSERT a new category limit.
                    CategoryBudgets newLimit = new CategoryBudgets
                    {
                        UserId = loggedInUser.Id,
                        CategoryId = categoryId,
                        LimitAmount = numLimitAmount.Value,
                        Month = selectedMonth,
                        Year = selectedYear,
                        CreatedAt = DateTime.Now
                    };

                    db.CategoryBudgets.InsertOne(newLimit);

                    MessageBox.Show(
                        "Category budget limit saved successfully!",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }

                // Clear editing mode after saving.
                selectedLimitId = null;

                // Refresh the dropdown to show the latest saved information.
                LoadExistingLimits();

                // Reset the amount for the next entry.
                numLimitAmount.Value = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error saving category budget limit: " + ex.Message
                );
            }
        }





        // Loads the user's saved category budget limits into the dropdown.
        private void LoadExistingLimits()
        {
            try
            {
                Users loggedInUser = Login.LoggedInUser;

                if (loggedInUser == null)
                    return;

                DBConnection db = new DBConnection();

                // Get all category limits belonging to this user.
                var limits = db.CategoryBudgets
                    .Find(b => b.UserId == loggedInUser.Id)
                    .ToList();

                // Prepare the dropdown items.
                List<CategoryLimitOption> options = new List<CategoryLimitOption>();

                foreach (var limit in limits)
                {
                    // Find the category name using its ID.
                    var category = db.Categories
                        .Find(c => c.Id == limit.CategoryId)
                        .FirstOrDefault();

                    if (category == null)
                        continue;

                    options.Add(new CategoryLimitOption
                    {   
                        Id = limit.Id,
                        CategoryId = limit.CategoryId,
                        LimitAmount = limit.LimitAmount,
                        Month = limit.Month,
                        Year = limit.Year,

                        // Example: Food - December 2026 - ₱3,000
                        DisplayText = $"{category.CategoryName} - " +
                                      $"{new DateTime(limit.Year, limit.Month, 1):MMMM yyyy} - " +
                                      $"₱{limit.LimitAmount:N2}"
                    });
                }

                cmbExistingLimit.DataSource = null;
                cmbExistingLimit.DisplayMember = "DisplayText";
                cmbExistingLimit.ValueMember = "Id";
                cmbExistingLimit.DataSource = options;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading existing limits: " + ex.Message);
            }
        }

       



        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                Users loggedInUser = Login.LoggedInUser;

                if (loggedInUser == null)
                {
                    MessageBox.Show("No logged-in user was found.");
                    return;
                }

                // Get the selected saved limit.
                CategoryLimitOption selectedLimit =
                    cmbExistingLimit.SelectedItem as CategoryLimitOption;

                if (selectedLimit == null)
                {
                    MessageBox.Show("Please select a category limit to delete.");
                    return;
                }

                // Ask for confirmation before deleting.
                DialogResult confirm = MessageBox.Show(
                    "Are you sure you want to delete this category limit?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (confirm != DialogResult.Yes)
                    return;

                DBConnection db = new DBConnection();

                // Delete only this user's selected category limit.
                var result = db.CategoryBudgets.DeleteOne(b =>
                    b.Id == selectedLimit.Id &&
                    b.UserId == loggedInUser.Id
                );

                if (result.DeletedCount == 0)
                {
                    MessageBox.Show("The selected category limit could not be found.");
                    LoadExistingLimits();
                    return;
                }

                MessageBox.Show(
                    "Category limit deleted successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // Refresh the dropdown after deletion.
                LoadExistingLimits();
                selectedLimitId = null;

                // Reset the form fields.
                numLimitAmount.Value = 0;
                cmbMonth.SelectedIndex = DateTime.Now.Month - 1;
                numYear.Value = DateTime.Now.Year;

                if (cmbCategory.Items.Count > 0)
                    cmbCategory.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting category limit: " + ex.Message);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }




        private void btnEdit_Click(object sender, EventArgs e)
        {
            // Get the selected saved limit from the dropdown.
            CategoryLimitOption selectedLimit =
                cmbExistingLimit.SelectedItem as CategoryLimitOption;

            if (selectedLimit == null)
            {
                MessageBox.Show("Please select a category limit to edit.");
                return;
            }

            // Remember which MongoDB record we are editing.
            selectedLimitId = selectedLimit.Id;

            // Load the saved category into the category dropdown.
            cmbCategory.SelectedValue = selectedLimit.CategoryId;

            // Load the saved monthly limit.
            numLimitAmount.Value = selectedLimit.LimitAmount;

            // Load the saved month and year.
            cmbMonth.SelectedIndex = selectedLimit.Month - 1;
            numYear.Value = selectedLimit.Year;

            MessageBox.Show(
                "You can now edit this category limit. Click Save when finished.",
                "Edit Category Limit",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}
