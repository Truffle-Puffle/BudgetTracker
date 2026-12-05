using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BudgetTracker
{
    public static class BudgetFormPrompts
    {
        // -------------------------------------------------------------
        //      Method to prompt user for a new budget preset title
        // -------------------------------------------------------------

        public static string NewBudgetPreset(string prompt, string title)
        {
            Form promptForm = new Form()
            {
                Width = 400,
                Height = 160,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = title,
                StartPosition = FormStartPosition.CenterScreen,
                MaximizeBox = false,
                MinimizeBox = false
            };

            Label textLabel = new Label() { Left = 20, Top = 15, Text = prompt, AutoSize = true };
            TextBox textBox = new TextBox() { Left = 20, Top = 40, Width = 340 };
            Button confirmation = new Button() { Text = "OK", Left = 280, Width = 80, Top = 75, DialogResult = DialogResult.OK };

            promptForm.Controls.Add(textLabel);
            promptForm.Controls.Add(textBox);
            promptForm.Controls.Add(confirmation);
            promptForm.AcceptButton = confirmation;

            return promptForm.ShowDialog() == DialogResult.OK ? textBox.Text : string.Empty;
        }

        // ---------------------------------------------------------
        //      Prompt user for a new item in the budget preset
        // ---------------------------------------------------------

        public static void NewItemPreset()
        {
            Form promptForm = new Form()
            {
                Width = 400,
                Height = 300,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = "New Item",
                StartPosition = FormStartPosition.CenterScreen,
                MaximizeBox = false,
                MinimizeBox = false,
                TopMost = true
            };

            // Item Name
            Label nameLabel = new Label() { Left = 20, Top = 15, Text = "Item Name:", AutoSize = true };
            TextBox nameBox = new TextBox() { Left = 20, Top = 35, Width = 340 };

            // Quantity
            Label qtyLabel = new Label() { Left = 20, Top = 70, Text = "Quantity:", AutoSize = true };
            NumericUpDown qtyBox = new NumericUpDown() { Left = 20, Top = 90, Width = 150, Minimum = 1, Maximum = 100000, Value = 1 };

            // Price
            Label priceLabel = new Label() { Left = 20, Top = 120, Text = "Price:", AutoSize = true };
            NumericUpDown priceBox = new NumericUpDown() { Left = 20, Top = 140, Width = 150, Minimum = 0, Maximum = 100000, DecimalPlaces = 2, Value = 0 };

            // Date
            Label dateLabel = new Label() { Left = 190, Top = 70, Text = "Date:", AutoSize = true };
            DateTimePicker datePicker = new DateTimePicker() { Left = 190, Top = 90, Width = 170, Format = DateTimePickerFormat.Short };

            // Buttons
            Button cancel = new Button() { Text = "Cancel", Left = 190, Width = 80, Top = 200, DialogResult = DialogResult.Cancel };
            Button confirmation = new Button() { Text = "OK", Left = 280, Width = 80, Top = 200, DialogResult = DialogResult.OK };

            promptForm.Controls.AddRange(new Control[] {
                nameLabel, nameBox,
                qtyLabel, qtyBox,
                dateLabel, datePicker,
                priceLabel, priceBox,
                cancel, confirmation
            });

            promptForm.AcceptButton = confirmation;
            promptForm.CancelButton = cancel;

            if (promptForm.ShowDialog() == DialogResult.OK)
            {
                if (string.IsNullOrWhiteSpace(nameBox.Text))
                {
                    MessageBox.Show("Item name cannot be empty.");
                    return;
                }

                try
                {
                    DBConnection db = new DBConnection();

                    if (nameBox.Text == db.BudgetItems.Find(b => b.ItemName == nameBox.Text && b.BudgetId == AddBudgetForm.SelectedBudgetID).FirstOrDefault()?.ItemName)
                    {
                        MessageBox.Show("An item with this name already exists in the selected budget.");
                        return;
                    }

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

                    db.BudgetItems.InsertOne(newItem);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error inserting new budget item: {ex.Message}");
                }
            }
        }

        // ---------------------------------------------
        //      Prompt user for an item editor page
        // ---------------------------------------------

        public static void EditItemPreset(string name, decimal quantity, decimal price, DateTime date)
        {
            Form promptForm = new Form()
            {
                Width = 400,
                Height = 300,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = "Edit Item",
                StartPosition = FormStartPosition.CenterScreen,
                MaximizeBox = false,
                MinimizeBox = false,
                TopMost = true
            };

            // Item Name
            Label nameLabel = new Label() { Left = 20, Top = 15, Text = "Item Name:", AutoSize = true };
            TextBox nameBox = new TextBox() { Left = 20, Top = 35, Width = 340 };

            // Quantity
            Label qtyLabel = new Label() { Left = 20, Top = 70, Text = "Quantity:", AutoSize = true };
            NumericUpDown qtyBox = new NumericUpDown() { Left = 20, Top = 90, Width = 150, Minimum = 1, Maximum = 100000, Value = 1 };

            // Price
            Label priceLabel = new Label() { Left = 20, Top = 120, Text = "Price:", AutoSize = true };
            NumericUpDown priceBox = new NumericUpDown() { Left = 20, Top = 140, Width = 150, Minimum = 0, Maximum = 100000, DecimalPlaces = 2, Value = 0 };

            // Date
            Label dateLabel = new Label() { Left = 190, Top = 70, Text = "Date:", AutoSize = true };
            DateTimePicker datePicker = new DateTimePicker() { Left = 190, Top = 90, Width = 170, Format = DateTimePickerFormat.Short };
            
            // Set initial values
            nameBox.Text = name;
            qtyBox.Value = quantity;
            priceBox.Value = price;
            datePicker.Value = date;
            
            // Buttons
            Button cancel = new Button() { Text = "Cancel", Left = 190, Width = 80, Top = 200, DialogResult = DialogResult.Cancel };
            Button confirmation = new Button() { Text = "OK", Left = 280, Width = 80, Top = 200, DialogResult = DialogResult.OK };

            promptForm.Controls.AddRange(new Control[] {
                nameLabel, nameBox,
                qtyLabel, qtyBox,
                dateLabel, datePicker,
                priceLabel, priceBox,
                cancel, confirmation
            });

            promptForm.AcceptButton = confirmation;
            promptForm.CancelButton = cancel;

            if (promptForm.ShowDialog() == DialogResult.OK)
            {
                if (string.IsNullOrWhiteSpace(nameBox.Text))
                {
                    MessageBox.Show("Item name cannot be empty.");
                    return;
                }

                try
                {
                    DBConnection db = new DBConnection();

                    if (nameBox.Text == db.BudgetItems.Find(b => b.ItemName == nameBox.Text && b.BudgetId == AddBudgetForm.SelectedBudgetID).FirstOrDefault()?.ItemName)
                    {
                        MessageBox.Show("An item with this name already exists in the selected budget.");
                        return;
                    }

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