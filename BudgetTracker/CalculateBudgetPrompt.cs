using Guna.UI2.WinForms;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BudgetTracker
{
    public class CalculateBudgetPrompt
    {
        // ------------------------------------------------------------------------
        //      Method to calculate budget based on selected preset and income
        // ------------------------------------------------------------------------

        public static void CalculateBudget(IWin32Window owner)
        {
            Users loggedInUser = Login.LoggedInUser;

            // Load budget presets for the logged-in user
            List<Budgets> presets;
            try
            {
                DBConnection db = new DBConnection();
                presets = db.Budgets
                    .Find(b => b.UserId == loggedInUser.Id)
                    .ToList()
                    .OrderBy(b => b.BudgetName)
                    .ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading budget presets: {ex.Message}", "Calculate Budget",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Check if there are any presets available
            if (presets.Count == 0)
            {
                MessageBox.Show("Create a budget preset before calculating a budget.", "Calculate Budget",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Create the prompt form for calculating budget
            using (Form promptForm = PromptsHelperMethods.CreatePromptForm("Calculate Budget", 460, 355))
            {
                // Set the form to be topmost to ensure it appears above other windows
                promptForm.TopMost = true;
                decimal moneySaved = 0;

                // Create form controls using the helper methods
                Guna2HtmlLabel presetLabel = PromptsHelperMethods.CreatePromptLabel("Select a preset:", 25, 20);
                Guna2HtmlLabel incomeLabel = PromptsHelperMethods.CreatePromptLabel("Income amount:", 25, 95);
                Guna2TextBox incomeTextBox = PromptsHelperMethods.CreatePromptTextBox(25, 120, 390, "Enter your income");
                Guna2HtmlLabel resultLabel = PromptsHelperMethods.CreatePromptLabel("Select a preset and enter your income to calculate.", 25, 170);
                Guna2Button calculateButton = PromptsHelperMethods.CreatePromptButton("Calculate", 200, 255, DialogResult.None);
                Guna2Button cancelButton = PromptsHelperMethods.CreatePromptButton("Cancel", 320, 255, DialogResult.Cancel);
                Guna2Button saveMoneyButton = PromptsHelperMethods.CreatePromptButton("Save Money", 25, 255, DialogResult.None);

                // Create a combo box for selecting budget presets
                Guna2ComboBox presetComboBox = new Guna2ComboBox
                {
                    Left = 25,
                    Top = 45,
                    Width = 390,
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    DisplayMember = nameof(Budgets.BudgetName),
                    ValueMember = nameof(Budgets.BudgetId),
                    BorderRadius = 6
                };
                presetComboBox.DataSource = presets;

                // Add controls to the form
                promptForm.Controls.AddRange(new Control[] {
                    presetLabel, presetComboBox,
                    incomeLabel, incomeTextBox,
                    resultLabel, calculateButton,
                    cancelButton, saveMoneyButton
                });

                // Set the AcceptButton and CancelButton properties for the form
                promptForm.CancelButton = cancelButton;

                // Event handler for Calculate button click
                calculateButton.Click += (sender, args) =>
                {
                    // Check if inputs are valid
                    // Validate income input
                    decimal income = (
                        decimal.TryParse(incomeTextBox.Text, out decimal parsedIncome) ? parsedIncome : 0
                    );

                    if (income == 0)
                    {
                        MessageBox.Show("Enter a valid income amount greater than zero.", "Calculate Budget",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        incomeTextBox.Focus();
                        return;
                    }

                    // Validate preset selection
                    Budgets selectedPreset = presetComboBox.SelectedItem as Budgets;
                    if (selectedPreset == null)
                    {
                        MessageBox.Show("Select a budget preset.", "Calculate Budget",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    try
                    {
                        // Use the validated inputs to calculate budget
                        // Create a new instance of the database connection
                        DBConnection db = new DBConnection();

                        // Retrieve the selected budget preset from the database
                        Budgets savedPreset = db.Budgets
                            .Find(b => b.UserId == loggedInUser.Id && b.BudgetId == selectedPreset.BudgetId)
                            .FirstOrDefault();

                        // Check if the preset was found
                        if (savedPreset == null)
                        {
                            MessageBox.Show("The selected budget preset could not be found.", "Calculate Budget",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        // Calculate the total planned expenses for the selected preset
                        decimal plannedExpenses = db.BudgetItems
                            .Find(item => item.BudgetId == savedPreset.BudgetId)
                            .ToList()
                            .Sum(item => item.ItemAmount * item.ItemPrice);

                        // Calculate the difference between income and planned expenses
                        decimal difference = income - plannedExpenses;
                        moneySaved = difference > 0 ? difference : 0;

                        // Update the result label with the calculated values
                        string differenceLabel = difference >= 0 ? "Income remaining" : "Over budget by";
                        resultLabel.Text = $"Income: {income:C}\r\n" +
                            $"Preset total: {plannedExpenses:C}\r\n" +
                            $"{differenceLabel}: {Math.Abs(difference):C}";
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error calculating budget: {ex.Message}", "Calculate Budget",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };

                // Event handler for Save Money button click
                saveMoneyButton.Click += (sender, args) =>
                {
                    try
                    {
                        // Create a new instance of the database connection
                        DBConnection db = new DBConnection();
                        if (moneySaved > 0)
                        {
                            // Check if there are existing savings for the current month
                            // Get the current date, start of the month, and start of the next month
                            DateTime now = DateTime.Now;
                            DateTime monthStart = new DateTime(now.Year, now.Month, 1);
                            DateTime nextMonthStart = monthStart.AddMonths(1);

                            // Find existing savings for the current month for the logged-in user
                            Savings currentMonthSavings = db.Savings.Find(s =>
                                s.UserId == loggedInUser.Id &&
                                s.Date >= monthStart &&
                                s.Date < nextMonthStart).FirstOrDefault();

                            // If existing savings are found, prompt the user to confirm replacing them
                            if (currentMonthSavings != null)
                            {
                                // Prompt the user to confirm replacing existing savings for the current month
                                DialogResult replaceResult = MessageBox.Show(
                                    $"Savings of {currentMonthSavings.Amount:C} already exist for this month. Replace them with {moneySaved:C}?",
                                    "Replace Monthly Savings",
                                    MessageBoxButtons.YesNo,
                                    MessageBoxIcon.Question
                                );

                                // If the user chooses not to replace, exit the event handler
                                if (replaceResult != DialogResult.Yes)
                                    return;

                                // Create a new Savings object with the updated amount
                                Savings updated = new Savings
                                {
                                    Id = currentMonthSavings.Id,
                                    UserId = loggedInUser.Id,
                                    Amount = moneySaved,
                                    Date = now
                                };

                                // Replace the existing savings for the current month with the updated savings in the database
                                db.Savings.ReplaceOne(s => s.Id == currentMonthSavings.Id, updated);
                            }
                            // If no existing savings are found for the current month, insert a new savings record
                            else
                            {
                                // Create a new Savings object with the calculated amount and current date
                                Savings newSavings = new Savings
                                {
                                    UserId = loggedInUser.Id,
                                    Amount = moneySaved,
                                    Date = now
                                };

                                // Insert the new savings record into the database
                                db.Savings.InsertOne(newSavings);
                            }

                            MessageBox.Show(
                                $"You have saved {moneySaved:C} for this month.",
                                "Saving Money",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                            // Set the dialog result to OK to indicate successful saving of money
                            promptForm.DialogResult = DialogResult.OK;
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error saving money: {ex.Message}", "Saving Money",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };

                // Show the prompt form as a modal dialog
                promptForm.ShowDialog(owner);
            }
        }
    }
}
