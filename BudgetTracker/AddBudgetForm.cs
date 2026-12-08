using Guna.UI2.WinForms;
using MongoDB.Driver;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using static Guna.UI2.Native.WinApi;

namespace BudgetTracker
{
    public partial class AddBudgetForm : Form
    {
        public static string SelectedBudgetID { get; set; }

        public AddBudgetForm()
        {
            InitializeComponent();

            lblDate.Text = DateTime.Now.ToString("dddd, MMMM dd, yyyy").ToUpper();
        }
        private void AddBudgetForm_Load(object sender, EventArgs e)
        {
            RefreshBudgetPresets();
        }

        // ------------------------------------------------------
        //      Add Budget Preset button click event handler
        // ------------------------------------------------------

        private void addBudgetPresetBtn_Click(object sender, EventArgs e)
        {
            // Prompt user for a title for the new budget preset
            string newPresetTitle = BudgetFormPrompts.NewBudgetPreset(
                "Enter a title for the new budget preset:",
                "New Budget Preset"
            );

            if (!string.IsNullOrEmpty(newPresetTitle))
            {
                insertNewBudgetPreset(newPresetTitle);
            }
            else
            {
                MessageBox.Show("Budget preset title cannot be empty.");
                return;
            }

            RefreshBudgetPresets();
        }

        private void calculateBudgetBtn_Click(object sender, EventArgs e)
        {
            CalculateBudgetPrompt.CalculateBudget(this);
        }

        // ------------------------------------------------------
        //      Insert a new budget preset into the database
        // ------------------------------------------------------

        private void insertNewBudgetPreset(string budgetName)
        {
            try
            {
                DBConnection db = new DBConnection();
                Users loggedInUser = Login.LoggedInUser;

                if (db.Budgets.Find(b => b.UserId == loggedInUser.Id && b.BudgetName == budgetName).Any())
                {
                    MessageBox.Show("A budget preset with this title already exists.");
                    return;
                }

                Budgets newBudgetPreset = new Budgets
                {
                    UserId = loggedInUser.Id,
                    BudgetId = Guid.NewGuid().ToString(),
                    BudgetName = budgetName
                };

                db.Budgets.InsertOne(newBudgetPreset);
                RefreshBudgetPresets();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inserting new budget preset: {ex.Message}");
            }
        }

        // --------------------------------------------------------------
        //      Refresh the list of budget presets from the database
        // --------------------------------------------------------------

        private void RefreshBudgetPresets()
        {
            budgetPresetFlp.Controls.Clear();
            try
            {
                DBConnection db = new DBConnection();
                Users loggedInUser = Login.LoggedInUser;

                foreach (var budget in db.Budgets
                    .Find(b => b.UserId == loggedInUser.Id)
                    .ToList())
                {
                    budgetPresetFlp.Controls.Add(
                        CreateBudgetPresetObj(
                            budget.BudgetName.ToString()
                        )
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading budget presets: {ex.Message}");
            }
        }

        // -----------------------------------------------------
        //      Create a new budget preset object in the UI
        // -----------------------------------------------------

        private Guna2Panel CreateBudgetPresetObj(string budgetName)
        {
            string PresetTitle = budgetName;

            // Create the Container
            Guna2Panel budgetPreset = new Guna2Panel
            {
                Tag = PresetTitle,
                Size = new Size(budgetPresetFlp.ClientSize.Width - 25, 70),
                FillColor = Color.White,
                BorderRadius = 8,
                BorderThickness = 1,
                BorderColor = Color.FromArgb(220, 230, 220)
            };

            Guna2HtmlLabel presetTitle = new Guna2HtmlLabel
            {
                Text = PresetTitle,
                Location = new Point(15, 24),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(38, 59, 50),
                BackColor = Color.Transparent
            };

            // Create the Action Button inside the container
            Guna2Button btnAction = new Guna2Button
            {
                Text = "Edit",
                Size = new Size(90, 30),
                BorderRadius = 8,
                FillColor = Color.FromArgb(0, 64, 0),
                ForeColor = Color.FromArgb(255, 255, 153),
                Font = new Font("Segoe UI", 9, FontStyle.Regular)
            };

            // Create a Delete Button to remove this specific container
            Guna2Button btnDelete = new Guna2Button
            {
                Text = "Delete",
                Size = new Size(75, 30),
                BorderRadius = 8,
                FillColor = Color.FromArgb(153, 0, 0),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Regular)
            };

            // Position the buttons inside the container
            btnAction.Location = new Point(budgetPreset.ClientSize.Width - btnAction.Width - 125, 25);
            btnDelete.Location = new Point(budgetPreset.ClientSize.Width - btnDelete.Width - 25, 25);

            // Attach event handlers to the buttons
            btnAction.Click += btnEdit_Click;
            btnDelete.Click += (s, args) => btnDelete_Click(s, args, budgetPreset);

            // Add controls to the container
            budgetPreset.Controls.Add(presetTitle);
            budgetPreset.Controls.Add(btnAction);
            budgetPreset.Controls.Add(btnDelete);

            return budgetPreset;
        }

        // ---------------------------------------------------------------
        //      Event handler for the dynamically created edit button
        // ---------------------------------------------------------------

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (sender is Guna2Button clickedButton)
            {
                try
                {
                    DBConnection db = new DBConnection();
                    Users loggedInUser = Login.LoggedInUser;
                    var budget = db.Budgets
                        .Find(b => b.UserId == loggedInUser.Id && b.BudgetName == clickedButton.Parent.Tag.ToString())
                        .FirstOrDefault();
                    
                    SelectedBudgetID = budget.BudgetId;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error retrieving budget preset: {ex.Message}");
                    return;
                }

                EditBudgetForm editBudgetForm = new EditBudgetForm();
                editBudgetForm.Show();
            }
        }

        // -----------------------------------------------------------------
        //      Event handler for the dynamically created delete button
        // -----------------------------------------------------------------

        private void btnDelete_Click(object sender, EventArgs e, Guna2Panel bPreset)
        {
            DialogResult result = MessageBox.Show(
            "Do you really want to delete this preset?",
            "Confirm Delete",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                if (sender is Guna2Button clickedButton)
                {
                    try
                    {
                        DBConnection db = new DBConnection();
                        Users loggedInUser = Login.LoggedInUser;
                        var budgetToDelete = db.Budgets
                            .Find(b => b.UserId == loggedInUser.Id && b.BudgetName == clickedButton.Parent.Tag.ToString())
                            .FirstOrDefault();
                        
                        db.Budgets.DeleteOne(b => b.Id == budgetToDelete.Id);
                    }
                    catch (Exception ex)
                    {
                        var realError = ex.InnerException ?? ex;
                        MessageBox.Show($"Error: {realError.Message}\nDetails: {realError.StackTrace}");
                    }

                    budgetPresetFlp.Controls.Remove(bPreset);
                    bPreset.Dispose();
                }
            }
        }

        //               ---==================---
        //                  Navigation buttons
        //               ---==================---

        private void btnSavings_Click(object sender, EventArgs e)
        {
            SavingsForm savingsForm = new SavingsForm();
            savingsForm.FormClosed += (s, args) => this.Close();
            savingsForm.Show();

            this.Hide();
        }

        private void btnTransactions_Click(object sender, EventArgs e)
        {
            Transactions transactions = new Transactions(Login.LoggedInUser);
            transactions.FormClosed += (s, args) => this.Close();
            transactions.Show();

            this.Hide();
        }

       
        private void pictureBox1_Click_1(object sender, EventArgs e)
        {

        }

        private void btnBack_Click_1(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard(Login.LoggedInUser);
            dashboard.FormClosed += (s, args) => this.Close();
            dashboard.Show();

            this.Hide();
        }

        private void panelHeader_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnCategoryLimit_Click(object sender, EventArgs e)
        {
            // Pang popup window para sa Category Limit <Xandra maganda>
            using (CategoryLimitForm categoryForm = new CategoryLimitForm())
            {
                categoryForm.ShowDialog(this);
            }


        }
    }
}
