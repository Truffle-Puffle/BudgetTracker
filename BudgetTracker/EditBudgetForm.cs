using Guna.UI2.WinForms;
using MongoDB.Driver;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace BudgetTracker
{
    public partial class EditBudgetForm : Form
    {

        public EditBudgetForm()
        {
            InitializeComponent();
        }
        private void EditBudgetForm_Load(object sender, EventArgs e)
        {
            refreshBudgetNameLabel();
            refreshBudgetItemsFlp();
        }

        private void saveChangesBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // -------------------------------------------------
        //      Method to refresh the budget name label
        // -------------------------------------------------

        private void refreshBudgetNameLabel()
        {
            try
            {
                DBConnection db = new DBConnection();
                var budget = db.Budgets.Find(b => b.BudgetId == AddBudgetForm.SelectedBudgetID).FirstOrDefault();
                presetName.Text = budget.BudgetName;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading budget: {ex.Message}");
            }
        }

        // -------------------------------------------------------
        //      Change budget name button click event handler
        // -------------------------------------------------------

        private void changeNameBtn_Click(object sender, EventArgs e)
        {
            string newName = BudgetFormPrompts.ChangeBudgetName();

            if (!string.IsNullOrWhiteSpace(newName))
            {
                try
                {
                    DBConnection db = new DBConnection();

                    var filter = Builders<Budgets>.Filter.Eq(b => b.BudgetId, AddBudgetForm.SelectedBudgetID);
                    var update = Builders<Budgets>.Update.Set(b => b.BudgetName, newName);

                    db.Budgets.UpdateOne(filter, update);

                    refreshBudgetNameLabel();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error changing budget name: {ex.Message}");
                }
            }
        }

        // ------------------------------------------------------
        //      Add Budget Item button click event handler
        // ------------------------------------------------------

        private void addBtn_Click(object sender, EventArgs e)
        {
            // Prompt user for a title for the new budget preset
            BudgetFormPrompts.NewItemPreset(this);
            refreshBudgetItemsFlp();
        }

        // -------------------------------------------------------
        //      Refresh the FlowLayoutPanel with budget items
        // -------------------------------------------------------

        private void refreshBudgetItemsFlp()
        {
            budgetItemsFlp.Controls.Clear();
            decimal totalBudget = 0;
            try
            {
                DBConnection db = new DBConnection();
                var budgetItems = db.BudgetItems.Find(b => b.BudgetId == AddBudgetForm.SelectedBudgetID).ToList();
                foreach (var item in budgetItems)
                {
                    totalBudget += item.ItemAmount * item.ItemPrice;

                    Guna2Panel itemGroupBox = CreateBudgetItemObj(
                    item.Id,             
                    item.ItemName,
                    item.ItemAmount,
                    item.ItemPrice,
                    item.ScheduledDate
);

                    budgetItemsFlp.Controls.Add(itemGroupBox);
                }

                budgetPresetTotal.Text = totalBudget.ToString("C");
            }
            catch (Exception e)
            {
                MessageBox.Show($"Error loading budget items: {e.Message}");
            }
        }

        // ---------------------------------------------
        //      Create a GroupBox for a budget item
        // ---------------------------------------------
        private Guna2Panel CreateBudgetItemObj(
            string itemId,
            string item,
            decimal quantity,
            decimal price,
            DateTime date
        )

        {
            Guna2Panel newItem = new Guna2Panel
            {
                Tag = itemId,
                Size = new Size(budgetItemsFlp.ClientSize.Width - 25, 100),
                FillColor = Color.White,
                BorderRadius = 8,
                BorderThickness = 1,
                BorderColor = Color.FromArgb(220, 230, 220)
            };

            Guna2HtmlLabel itemTitle = new Guna2HtmlLabel
            {
                Text = item,
                Location = new Point(20, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(38, 59, 50),
                BackColor = Color.Transparent
            };

            Guna2HtmlLabel itemQty = new Guna2HtmlLabel
            {
                Text = $"Quantity: {quantity}",
                Location = new Point(20, 45),
                AutoSize = true
            };

            Guna2HtmlLabel itemPrice = new Guna2HtmlLabel
            {
                Text = $"Price: {price:C}",
                Location = new Point(20, 65),
                AutoSize = true
            };

            Guna2HtmlLabel total = new Guna2HtmlLabel
            {
                Text = $"Total: {(quantity * price):C}",
                Location = new Point(145, 65),
                AutoSize = true
            };

            Guna2HtmlLabel schedule = new Guna2HtmlLabel
            {
                Text = $"Scheduled Date: {date}",
                Location = new Point(145, 25),
                AutoSize = true
            };

            Guna2Button Edit = new Guna2Button
            {
                Text = "Edit",
                Size = new Size(70, 30),
                BorderRadius = 8,
                FillColor = Color.FromArgb(0, 64, 0),
                ForeColor = Color.FromArgb(255, 255, 153)
            };

            Guna2Button Delete = new Guna2Button
            {
                Text = "Delete",
                Size = new Size(70, 30),
                BorderRadius = 8,
                FillColor = Color.FromArgb(153, 0, 0),
                ForeColor = Color.White
            };

            Edit.Location = new Point(newItem.ClientSize.Width - Edit.Width - 20, 20);
            Delete.Location = new Point(newItem.ClientSize.Width - Delete.Width - 20, 50);

            Edit.Click += editBtn_Click;
            Delete.Click += deleteBtn_Click;

            newItem.Controls.Add(itemTitle);
            newItem.Controls.Add(itemQty);
            newItem.Controls.Add(itemPrice);
            newItem.Controls.Add(total);
            newItem.Controls.Add(schedule);
            newItem.Controls.Add(Edit);
            newItem.Controls.Add(Delete);

            return newItem;
        }

        //
        //
        //

        private void editBtn_Click(object sender, EventArgs e)
        {
            try
            {
                DBConnection db = new DBConnection();

                if (sender is Guna2Button clickedButton)
                {
                    // Get the Guna2Panel containing the clicked Edit button
                    Guna2Panel parentGroupBox = clickedButton.Parent as Guna2Panel;

                    if (parentGroupBox == null)
                        return;

                    // Retrieve the item's unique ID from the GroupBox
                    string itemId = parentGroupBox.Tag.ToString();

                    // Find the exact item using its ID and selected budget
                    var budgetItem = db.BudgetItems.Find(b =>
                        b.Id == itemId &&
                        b.BudgetId == AddBudgetForm.SelectedBudgetID
                    ).FirstOrDefault();

                    if (budgetItem == null)
                    {
                        MessageBox.Show("Budget item not found.");
                        return;
                    }

                    // Open the edit prompt and pass the item's ID
                    BudgetFormPrompts.EditItemPreset(
                        this,
                        budgetItem.Id,
                        budgetItem.ItemName,
                        budgetItem.ItemAmount,
                        budgetItem.ItemPrice,
                        budgetItem.ScheduledDate
                    );

                    // Refresh the list after editing
                    refreshBudgetItemsFlp();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error editing budget item: {ex.Message}");
            }
        }

        //
        //
        //

        private void deleteBtn_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Do you really want to delete this budget item?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
                return;

            if (sender is Guna2Button clickedButton)
            {
                Guna2Panel parentGroupBox = clickedButton.Parent as Guna2Panel;

                if (parentGroupBox == null)
                    return;

                try
                {
                    DBConnection db = new DBConnection();

                    // Retrieve the unique ID stored in the GroupBox
                    string itemId = parentGroupBox.Tag.ToString();

                    // Delete only the selected item
                    var deleteResult = db.BudgetItems.DeleteOne(b =>
                        b.Id == itemId &&
                        b.BudgetId == AddBudgetForm.SelectedBudgetID
                    );

                    if (deleteResult.DeletedCount > 0)
                    {
                        refreshBudgetItemsFlp();
                        MessageBox.Show("Budget item deleted successfully.");
                    }
                    else
                    {
                        MessageBox.Show("Budget item could not be found.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting budget item: {ex.Message}");
                }
            }
        }
    }
}