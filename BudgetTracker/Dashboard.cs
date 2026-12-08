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
using System.Windows.Forms.DataVisualization.Charting;

namespace BudgetTracker
{
    public partial class Dashboard : Form
    {

        private DBConnection db = new DBConnection();

        public Dashboard()
        {
            InitializeComponent();

            lblDate.Text = DateTime.Now.ToString("dddd, MMMM dd, yyyy").ToUpper();
        }

        public Users LoggedInUser { get; set; }

        public Dashboard(Users user) : this()
        {
            LoggedInUser = user ?? throw new ArgumentNullException(nameof(user), "A logged-in user is required.");

            lblWelcome.Text = "Hi, " + LoggedInUser.Name + "!";
        }

        private async void Dashboard_Load(object sender, EventArgs e)
        {
            await LoadDashboardData();
            SetupCashFlowChart();
            await LoadCashFlowChart();
            await LoadBudgetProgress();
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

        private void btnTransactions_Click(object sender, EventArgs e)
        {
            Transactions transactions = new Transactions(LoggedInUser);
            transactions.FormClosed += (s, args) => this.Close();
            transactions.Show();

            this.Hide();
        }

        // Logout button click event handler
        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
            "Logout?",
            "Confirm",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                Login loginForm = new Login();
                loginForm.FormClosed += (s, args) => this.Close();
                loginForm.Show();

                this.Hide();
            }
        }

        private void lblDate_Click(object sender, EventArgs e)
        {

        }

        private void btnCalendar_Click(object sender, EventArgs e)
        {
            Calendar calendar = new Calendar(LoggedInUser);
            calendar.FormClosed += (s, args) => this.Close();
            calendar.Show();

            this.Hide();
        }


        private async Task LoadDashboardData()
        {
            if (LoggedInUser == null)
                return;

            try
            {
                var filter = Builders<Transaction>.Filter.Eq(
                    t => t.UserId,
                    LoggedInUser.Id
                );

                var transactions = await db.Transactions
                    .Find(filter)
                    .ToListAsync();

                decimal totalIncome = transactions
                    .Where(t => t.Type.Equals("Income", StringComparison.OrdinalIgnoreCase))
                    .Sum(t => t.Amount);

                decimal totalExpenses = transactions
                    .Where(t => t.Type.Equals("Expense", StringComparison.OrdinalIgnoreCase))
                    .Sum(t => t.Amount);

                decimal balance = totalIncome - totalExpenses;

                lblIncomeAmount.Text = $"₱{totalIncome:N2}";
                lblExpenseAmount.Text = $"₱{totalExpenses:N2}";
                lblBalanceAmount.Text = $"₱{balance:N2}";

                LoadRecentTransactions(transactions);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load dashboard data: " + ex.Message,
                    "Dashboard Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }




        // Loads the current month's category limits and actual spending.
        private async Task LoadBudgetProgress()
        {
            if (LoggedInUser == null)
                return;

            try
            {
                flpBudgetProgress.Controls.Clear();

                int currentMonth = DateTime.Now.Month;
                int currentYear = DateTime.Now.Year;

                // Get this user's category limits for the current month. <Xandra maganda>
                var limitFilter =
                    Builders<CategoryBudgets>.Filter.Eq(
                        b => b.UserId, LoggedInUser.Id) &
                    Builders<CategoryBudgets>.Filter.Eq(
                        b => b.Month, currentMonth) &
                    Builders<CategoryBudgets>.Filter.Eq(
                        b => b.Year, currentYear);

                var limits = await db.CategoryBudgets
                    .Find(limitFilter)
                    .ToListAsync();


                // Display a message if no category limits exist. <Xandra maganda>
                if (limits.Count == 0)
                {
                    Label emptyLabel = new Label
                    {
                        Text = "No category limits set for this month yet.",
                        AutoSize = true,
                        ForeColor = Color.Gray,
                        Font = new Font("Segoe UI", 10),
                        Padding = new Padding(5)
                    };

                    flpBudgetProgress.Controls.Add(emptyLabel);
                    return;
                }

                // Get this user's Expense transactions for the current month. <Xandra maganda>
                DateTime firstDay = new DateTime(currentYear, currentMonth, 1);
                DateTime nextMonth = firstDay.AddMonths(1);

                var transactionFilter =
                    Builders<Transaction>.Filter.Eq(
                        t => t.UserId, LoggedInUser.Id) &
                    Builders<Transaction>.Filter.Gte(
                        t => t.TransactionDate, firstDay) &
                    Builders<Transaction>.Filter.Lt(
                        t => t.TransactionDate, nextMonth) &
                    Builders<Transaction>.Filter.Regex(
                        t => t.Type,
                        new MongoDB.Bson.BsonRegularExpression("^Expense$", "i"));

                var transactions = await db.Transactions
                    .Find(transactionFilter)
                    .ToListAsync();

                // Create one progress row for every saved category limit. <Xandra maganda>
                foreach (var limit in limits)
                {
                    var category = await db.Categories
                        .Find(c => c.Id == limit.CategoryId)
                        .FirstOrDefaultAsync();

                    if (category == null)
                        continue;


                    // Calculate actual spending for this category. <Xandra maganda>
                    decimal spent = transactions
                        .Where(t => string.Equals(
                            t.Category,
                            category.CategoryName,
                            StringComparison.OrdinalIgnoreCase))
                        .Sum(t => t.Amount);

                    // Calculate percentage of the budget used. <Xandra maganda>
                    decimal percentage = limit.LimitAmount > 0
                        ? (spent / limit.LimitAmount) * 100
                        : 0;

                    int progressValue = (int)Math.Min(100, percentage);

                    string warningText = "";
                    Color warningColor = Color.Gray;

                    if (percentage >= 100m)
                    {
                        decimal exceededAmount = spent - limit.LimitAmount;

                        warningText = $"Budget exceeded by ₱{exceededAmount:N2}!";
                        warningColor = Color.Red;
                    }
                    else if (percentage >= 80m)
                    {
                        warningText = "Near budget limit!";
                        warningColor = Color.DarkOrange;
                    }

                    // Create a container for this category <Xandra maganda>
                    Panel rowPanel = new Panel
                    {
                        Width = Math.Max(250, flpBudgetProgress.ClientSize.Width - 30),
                        Height = 95,
                        Margin = new Padding(5, 5, 5, 8)
                    };

                    Label categoryLabel = new Label
                    {
                        Text = category.CategoryName,
                        Location = new Point(5, 3),
                        AutoSize = true,
                        Font = new Font("Segoe UI", 9, FontStyle.Bold)
                    };

                    // Display actual spending and monthly limit <Xandra maganda>
                    Label amountLabel = new Label
                    {
                        Text = $"₱{spent:N2} / ₱{limit.LimitAmount:N2} ({percentage:N0}%)",
                        Location = new Point(5, 25),
                        AutoSize = true,
                        Font = new Font("Segoe UI", 8)
                    };

                    // Progress bar showing percentage of limit used <Xandra maganda>
                    ProgressBar progressBar = new ProgressBar
                    {
                        Location = new Point(5, 48),
                        Width = rowPanel.Width - 15,
                        Height = 15,
                        Minimum = 0,
                        Maximum = 100,
                        Value = progressValue
                    };

                    // Display the warning below the progress bar <Xandra maganda>
                    Label warningLabel = new Label
                    {
                        Text = warningText,
                        ForeColor = warningColor,
                        Font = new Font("Segoe UI", 8, FontStyle.Bold),
                        AutoSize = true,
                        Location = new Point(5, 70)
                    };

                    rowPanel.Controls.Add(categoryLabel);
                    rowPanel.Controls.Add(amountLabel);
                    rowPanel.Controls.Add(progressBar);
                    rowPanel.Controls.Add(warningLabel);

                    flpBudgetProgress.Controls.Add(rowPanel);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load Budget Progress: " + ex.Message,
                    "Budget Progress Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }






        private void LoadRecentTransactions(List<Transaction> transactions)
        {
            dgvRecentTransactions.Rows.Clear();

            var recentTransactions = transactions
                .OrderByDescending(t => t.TransactionDate)
                .Take(5)
                .ToList();

            foreach (var transaction in recentTransactions)
            {
                dgvRecentTransactions.Rows.Add(
                    transaction.TransactionDate.ToString("MMM dd, yyyy"),
                    transaction.Type,
                    transaction.Category,
                    transaction.Description,
                    $"₱{transaction.Amount:N2}"
                );
            }
        }


        // nagseset ng appearance ng chart para sa cashflow <Xandra maganda>
        private void SetupCashFlowChart()
        {
            chartCashFlow.Dock = DockStyle.Fill;
            chartCashFlow.Margin = new Padding(0);
            chartCashFlow.BackColor = Color.White;

            chartCashFlow.Series.Clear();
            chartCashFlow.ChartAreas.Clear();
            chartCashFlow.Legends.Clear();

            ChartArea chartArea = new ChartArea("CashFlowArea");

            chartArea.Position.Auto = true;
            chartArea.InnerPlotPosition.Auto = true;

            // Configure the vertical axis.
            chartArea.AxisY.Title = "Amount (PHP)";
            chartArea.AxisY.LabelStyle.Format = "₱#,##0";
            chartArea.AxisY.MajorGrid.LineColor = Color.FromArgb(230, 230, 230);
            chartArea.AxisY.LineColor = Color.LightGray;

            // Configure the horizontal axis.
            chartArea.AxisX.Title = "Month";
            chartArea.AxisX.Interval = 1;
            chartArea.AxisX.MajorGrid.Enabled = false;
            chartArea.AxisX.LineColor = Color.LightGray;

            chartCashFlow.ChartAreas.Add(chartArea);

            // Create the Income columns.
            Series incomeSeries = new Series("Income");
            incomeSeries.ChartType = SeriesChartType.Column;
            incomeSeries.Color = Color.FromArgb(76, 175, 80);
            incomeSeries.IsValueShownAsLabel = false;
            incomeSeries.ToolTip = "Income: ₱#VAL{N2}";

            // Create the Expense columns.
            Series expenseSeries = new Series("Expenses");
            expenseSeries.ChartType = SeriesChartType.Column;
            expenseSeries.Color = Color.FromArgb(239, 120, 120);
            expenseSeries.IsValueShownAsLabel = false;
            expenseSeries.ToolTip = "Expenses: ₱#VAL{N2}";

            // Add both series to the chart.
            chartCashFlow.Series.Add(incomeSeries);
            chartCashFlow.Series.Add(expenseSeries);

            // Position the legend at the top.
            Legend legend = new Legend("CashFlowLegend");
            legend.Docking = Docking.Top;
            legend.Alignment = StringAlignment.Center;

            chartCashFlow.Legends.Add(legend);
        }


        // Retrieves the logged-in user's transactions and displays
        private async Task LoadCashFlowChart()
        {
            if (LoggedInUser == null)
                return;

            try
            {
                DBConnection db = new DBConnection();

                DateTime firstMonth = new DateTime(
                    DateTime.Today.Year,
                    DateTime.Today.Month,
                    1
                ).AddMonths(-5);

                DateTime nextMonth = new DateTime(
                    DateTime.Today.Year,
                    DateTime.Today.Month,
                    1
                ).AddMonths(1);

                // Retrieve only this user's transactions within the six-month period <Xandra maganda>
                var filter = Builders<Transaction>.Filter.And(
                    Builders<Transaction>.Filter.Eq(t => t.UserId, LoggedInUser.Id),
                    Builders<Transaction>.Filter.Gte(t => t.TransactionDate, firstMonth),
                    Builders<Transaction>.Filter.Lt(t => t.TransactionDate, nextMonth)
                );

                var transactions = await db.Transactions
                    .Find(filter)
                    .ToListAsync();

                chartCashFlow.Series["Income"].Points.Clear();
                chartCashFlow.Series["Expenses"].Points.Clear();

                // Create one pair of columns for each of the six months <Xandra maganda>
                for (int i = 0; i < 6; i++)
                {
                    DateTime month = firstMonth.AddMonths(i);

                    // Calculate nya total income for this month <Xandra maganda>
                    decimal monthlyIncome = transactions
                        .Where(t =>
                            t.TransactionDate.Year == month.Year &&
                            t.TransactionDate.Month == month.Month &&
                            t.Type.Equals("Income", StringComparison.OrdinalIgnoreCase))
                        .Sum(t => t.Amount);

                    // Calculate total expense <Xandra maganda>
                    decimal monthlyExpenses = transactions
                        .Where(t =>
                            t.TransactionDate.Year == month.Year &&
                            t.TransactionDate.Month == month.Month &&
                            t.Type.Equals("Expense", StringComparison.OrdinalIgnoreCase))
                        .Sum(t => t.Amount);

                    chartCashFlow.Series["Income"].Points.AddXY(
                        month.ToString("MMM"),
                        monthlyIncome
                    );

                    chartCashFlow.Series["Expenses"].Points.AddXY(
                        month.ToString("MMM"),
                        monthlyExpenses
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load Cash Flow chart: " + ex.Message,
                    "Cash Flow Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
//cute si xandra