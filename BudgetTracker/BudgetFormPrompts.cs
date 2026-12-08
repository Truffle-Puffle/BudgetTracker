using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace BudgetTracker
{
    public static class BudgetFormPrompts
    {
        // -------------------------------------------------------------
        //      Method to prompt user for a new budget preset title
        // -------------------------------------------------------------

        public static string NewBudgetPreset(string prompt, string title)
        {
            // Create a new form for the prompt using the CreatePromptForm helper method
            using (Form promptForm = PromptsHelperMethods.CreatePromptForm(title, 400, 180))
            {
                // Create a label, text box, and button controls using the helper methods
                Guna2HtmlLabel textLabel = PromptsHelperMethods.CreatePromptLabel(prompt, 20, 20);
                Guna2TextBox textBox = PromptsHelperMethods.CreatePromptTextBox(20, 50, 360);
                Guna2Button confirmation = PromptsHelperMethods.CreatePromptButton("OK", 205, 105, DialogResult.OK);

                // Add the controls to the form
                promptForm.Controls.AddRange(new Control[] { textLabel, textBox, confirmation });
                promptForm.AcceptButton = confirmation;

                // Show the prompt form and return the entered text if the user clicks OK, otherwise return an empty string
                return promptForm.ShowDialog() == DialogResult.OK ? textBox.Text : string.Empty;
            }
        }

        // ---------------------------------------------------------
        //      Prompt user for a new item in the budget preset
        // ---------------------------------------------------------

        public static void NewItemPreset()
        {
            // Create a new form for the prompt using the CreatePromptForm helper method
            using (Form promptForm = PromptsHelperMethods.CreatePromptForm("New Item", 420, 330))
            {
                // Set the form to be topmost to ensure it appears above other windows
                promptForm.TopMost = true;

                // Create labels and input controls for the item details using the helper methods
                Guna2HtmlLabel nameLabel = PromptsHelperMethods.CreatePromptLabel("Item Name:", 20, 18);
                Guna2TextBox nameBox = PromptsHelperMethods.CreatePromptTextBox(20, 42, 380);
                Guna2HtmlLabel qtyLabel = PromptsHelperMethods.CreatePromptLabel("Quantity:", 20, 95);
                Guna2NumericUpDown qtyBox = PromptsHelperMethods.CreatePromptNumericUpDown(20, 118, 165, 1, 100000, 0, 1);
                Guna2HtmlLabel priceLabel = PromptsHelperMethods.CreatePromptLabel("Price:", 20, 170);
                Guna2NumericUpDown priceBox = PromptsHelperMethods.CreatePromptNumericUpDown(20, 193, 165, 0, 100000, 2, 0);
                Guna2HtmlLabel dateLabel = PromptsHelperMethods.CreatePromptLabel("Date:", 215, 95);
                Guna2DateTimePicker datePicker = PromptsHelperMethods.CreatePromptDateTimePicker(215, 118, 185, DateTime.Today);
                Guna2Button cancel = PromptsHelperMethods.CreatePromptButton("Cancel", 175, 260, DialogResult.Cancel);
                Guna2Button confirmation = PromptsHelperMethods.CreatePromptButton("Save", 290, 260, DialogResult.OK);

                // Add the controls to the form
                promptForm.Controls.AddRange(new Control[] {
                    nameLabel, nameBox,
                    qtyLabel, qtyBox,
                    dateLabel, datePicker,
                    priceLabel, priceBox,
                    cancel, confirmation
                });

                // Set the AcceptButton and CancelButton properties for the form
                promptForm.AcceptButton = confirmation;
                promptForm.CancelButton = cancel;

                // Show the prompt form and handle the result
                if (promptForm.ShowDialog() == DialogResult.OK)
                {
                    // Validate the item name input
                    if (string.IsNullOrWhiteSpace(nameBox.Text))
                    {
                        MessageBox.Show("Item name cannot be empty.");
                        return;
                    }

                    // Insert the new item into the database
                    try
                    {
                        DBConnection db = new DBConnection();

                        // Check if an item with the same name already exists in the selected budget
                        if (nameBox.Text == db.BudgetItems.Find(b =>
                            b.ItemName == nameBox.Text &&
                            b.BudgetId == AddBudgetForm.SelectedBudgetID).FirstOrDefault()?.ItemName)
                        {
                            MessageBox.Show("An item with this name already exists in the selected budget.");
                            return;
                        }

                        // Create a new BudgetItems object with the provided details
                        BudgetItems newItem = new BudgetItems
                        {
                            Id = Guid.NewGuid().ToString(),
                            BudgetId = AddBudgetForm.SelectedBudgetID,
                            ItemId = Guid.NewGuid().ToString(),
                            ItemName = nameBox.Text,
                            ItemAmount = (int)qtyBox.Value,
                            ItemPrice = priceBox.Value,
                            ScheduledDate = datePicker.Value
                        };

                        // Insert the new item into the database
                        db.BudgetItems.InsertOne(newItem);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error inserting new budget item: {ex.Message}");
                    }
                }
            }
        }

        // ---------------------------------------------
        //      Prompt user for an item editor page
        // ---------------------------------------------

        public static void EditItemPreset(string name, decimal quantity, decimal price, DateTime date)
        {
            // Create a new form for the prompt using the CreatePromptForm helper method
            using (Form promptForm = PromptsHelperMethods.CreatePromptForm("Edit Item", 420, 330))
            {
                // Set the form to be topmost to ensure it appears above other windows
                promptForm.TopMost = true;

                // Create labels and input controls for the item details using the helper methods
                Guna2HtmlLabel nameLabel = PromptsHelperMethods.CreatePromptLabel("Item Name:", 20, 18);
                Guna2TextBox nameBox = PromptsHelperMethods.CreatePromptTextBox(20, 42, 380);
                Guna2HtmlLabel qtyLabel = PromptsHelperMethods.CreatePromptLabel("Quantity:", 20, 95);
                Guna2NumericUpDown qtyBox = PromptsHelperMethods.CreatePromptNumericUpDown(20, 118, 165, 1, 100000, 0, 1);
                Guna2HtmlLabel priceLabel = PromptsHelperMethods.CreatePromptLabel("Price:", 20, 170);
                Guna2NumericUpDown priceBox = PromptsHelperMethods.CreatePromptNumericUpDown(20, 193, 165, 0, 100000, 2, 0);
                Guna2HtmlLabel dateLabel = PromptsHelperMethods.CreatePromptLabel("Date:", 215, 95);
                Guna2DateTimePicker datePicker = PromptsHelperMethods.CreatePromptDateTimePicker(215, 118, 185, DateTime.Today);

                // Pre-fill the input controls with the provided values
                nameBox.Text = name;
                qtyBox.Value = quantity;
                priceBox.Value = price;
                datePicker.Value = date;

                // Create Cancel and Save buttons for the form
                Guna2Button cancel = PromptsHelperMethods.CreatePromptButton("Cancel", 175, 260, DialogResult.Cancel);
                Guna2Button confirmation = PromptsHelperMethods.CreatePromptButton("Save", 290, 260, DialogResult.OK);

                // Add the controls to the form
                promptForm.Controls.AddRange(new Control[] {
                    nameLabel, nameBox,
                    qtyLabel, qtyBox,
                    dateLabel, datePicker,
                    priceLabel, priceBox,
                    cancel, confirmation
                });

                // Set the AcceptButton and CancelButton properties for the form
                promptForm.AcceptButton = confirmation;
                promptForm.CancelButton = cancel;

                // Show the prompt form and handle the result
                if (promptForm.ShowDialog() == DialogResult.OK)
                {
                    // Validate the item name input
                    if (string.IsNullOrWhiteSpace(nameBox.Text))
                    {
                        MessageBox.Show("Item name cannot be empty.");
                        return;
                    }

                    // Insert the new item into the database
                    try
                    {
                        DBConnection db = new DBConnection();

                        // Check if an item with the same name already exists in the selected budget, excluding the current item being edited
                        if (nameBox.Text == db.BudgetItems.Find(b => b.ItemName == nameBox.Text && b.BudgetId == AddBudgetForm.SelectedBudgetID).FirstOrDefault()?.ItemName)
                        {
                            MessageBox.Show("An item with this name already exists in the selected budget.");
                            return;
                        }

                        // Create a new BudgetItems object with the updated details
                        BudgetItems newItem = new BudgetItems
                        {
                            Id = Guid.NewGuid().ToString(),
                            BudgetId = AddBudgetForm.SelectedBudgetID,
                            ItemId = Guid.NewGuid().ToString(),
                            ItemName = nameBox.Text,
                            ItemAmount = (int)qtyBox.Value,
                            ItemPrice = priceBox.Value,
                            ScheduledDate = datePicker.Value
                        };

                        // Update the existing item in the database by replacing it with the new item
                        db.BudgetItems.InsertOne(newItem);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error inserting new budget item: {ex.Message}");
                    }
                }
            }
        }
    }
}
