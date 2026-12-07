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
            refreshBudgetItemsFlp();
        }

        private void saveChangesBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // ------------------------------------------------------
        //      Add Budget Preset button click event handler
        // ------------------------------------------------------

        private void addBtn_Click(object sender, EventArgs e)
        {
            // Prompt user for a title for the new budget preset
            BudgetFormPrompts.NewItemPreset();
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

                    GroupBox itemGroupBox = CreateBudgetItemObj(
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
        private GroupBox CreateBudgetItemObj(string item, decimal quantity, decimal price, DateTime date)
        {
            GroupBox newItem = new GroupBox
            {
                Text = item,
                Size = new Size(budgetItemsFlp.ClientSize.Width - 25, 100),
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            Label itemQty = new Label
            {
                Text = $"Quantity: {quantity}",
                Location = new Point(20, 45),
                AutoSize = true
            };

            Label itemPrice = new Label
            {
                Text = $"Price: {price:C}",
                Location = new Point(20, 65),
                AutoSize = true
            };

            Label total = new Label
            {
                Text = $"Total: {(quantity * price):C}",
                Location = new Point(145, 65),
                AutoSize = true
            };

            Label schedule = new Label
            {
                Text = $"Scheduled Date: {date}",
                Location = new Point(20, 25),
                AutoSize = true
            };

            Button Edit = new Button
            {
                Text = "Edit",
                AutoSize = true
            };

            Button Delete = new Button
            {
                Text = "Delete",
                AutoSize = true
            };

            Edit.Location = new Point(newItem.ClientSize.Width - Edit.Width - 20, 20);
            Delete.Location = new Point(newItem.ClientSize.Width - Delete.Width - 20, 50);

            Edit.Click += editBtn_Click;
            Delete.Click += deleteBtn_Click;

            newItem.Controls.Add(itemQty);
            newItem.Controls.Add(itemPrice);
            newItem.Controls.Add(total);
            newItem.Controls.Add(schedule);
            newItem.Controls.Add(Edit);
            newItem.Controls.Add(Delete);

            return newItem;
        }

        private void editBtn_Click(object sender, EventArgs e)
        {
            try
            {
                DBConnection db = new DBConnection();
                Users loggedInUser = Login.LoggedInUser;

                if (sender is Button clickedButton)
                {
                    GroupBox parentGroupBox = clickedButton.Parent as GroupBox;

                    string itemName = parentGroupBox.Text;
                    var budgetItem = db.BudgetItems.Find(b => b.ItemName == itemName && b.BudgetId == AddBudgetForm.SelectedBudgetID).FirstOrDefault();

                    BudgetFormPrompts.EditItemPreset(budgetItem.ItemName, budgetItem.ItemAmount, budgetItem.ItemPrice, budgetItem.ScheduledDate);
                    refreshBudgetItemsFlp();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error editing budget item: {ex.Message}");
            }
        }

        private void deleteBtn_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
            "Do you really want to delete this budget preset?",
            "Confirm Delete",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
            );
            if (result == DialogResult.Yes)
            {
                if (sender is Button clickedButton)
                {
                    try
                    {
                        DBConnection db = new DBConnection();
                        Users loggedInUser = Login.LoggedInUser;

                        db.BudgetItems.DeleteMany(
                            b => b.ItemName == clickedButton.Parent.Text &&
                            b.BudgetId == AddBudgetForm.SelectedBudgetID
                        );
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error deleting budget preset: {ex.Message}");
                        return;
                    }

                    budgetItemsFlp.Controls.Remove(clickedButton.Parent);
                    clickedButton.Parent.Dispose();
                }
            }
        }

        private void presetName_Click(object sender, EventArgs e)
        {

        }
    }
}


        /*
        // Create the Action Button inside the container
        Button btnAction = new Button
        {
            Text = "Run Action",
            Size = new Size(90, 30),
            Font = new Font("Segoe UI", 9, FontStyle.Regular)
        };

        // Create a Delete Button to remove this specific container
        Button btnDelete = new Button
        {
            Text = "Delete",
            Size = new Size(75, 30),
            Font = new Font("Segoe UI", 9, FontStyle.Regular)
        };

        // Position the buttons inside the container
        btnAction.Location = new Point(itemGroupBox.ClientSize.Width - btnAction.Width - 125, 25);
        btnDelete.Location = new Point(itemGroupBox.ClientSize.Width - btnDelete.Width - 25, 25);

        // Attach event handlers to the buttons
        btnAction.Click += btnAction_Click;
            btnDelete.Click += (s, args) => btnDelete_Click(s, args, itemGroupBox);

        // Add buttons to the container, then add container to the list
        itemGroupBox.Controls.Add(btnAction);
            itemGroupBox.Controls.Add(btnDelete);
            budgetItemsFlp.Controls.Add(itemGroupBox);
        }
}

        // -----------------------------------------------------------------
        //      Event handler for the dynamically created action button
        // -----------------------------------------------------------------

        private void btnAction_Click(object sender, EventArgs e)
        {
            if (sender is Button clickedButton)
            {
                MessageBox.Show($"You clicked: {clickedButton.Text}");
            }
        }

        // -----------------------------------------------------------------
        //      Event handler for the dynamically created delete button
        // -----------------------------------------------------------------

        private void btnDelete_Click(object sender, EventArgs e, GroupBox bPreset)
        {
            DialogResult result = MessageBox.Show(
            "Do you really want to delete this item?",
            "Confirm Delete",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                if (sender is Button clickedButton)
                {
                    budgetItemsFlp.Controls.Remove(bPreset);
                    bPreset.Dispose();
                }
            }
        }
    }
}
        */