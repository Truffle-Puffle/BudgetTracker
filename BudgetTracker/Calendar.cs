using Guna.UI2.WinForms;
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
    public partial class Calendar : Form
    {
        private DateTime currentMonth = DateTime.Today;
        private DBConnection db = new DBConnection();
        private int calendarRequestVersion;
        private int selectedDateRequestVersion;
        private readonly Users currentUser;

        public Calendar(Users user)
        {
            InitializeComponent();
            currentUser = user ?? Login.LoggedInUser;
            LoadCalendar();
        }

        private void LoadCalendar()
        {
            lblDate.Text = currentMonth.ToString("MMMM, yyyy").ToUpper();
            tlpCalendarDays.Controls.Clear();

            DateTime firstDay = new DateTime(
                currentMonth.Year,
                currentMonth.Month,
                1
            );

            int startingDay = (int)firstDay.DayOfWeek;

            int daysInMonth = DateTime.DaysInMonth(
                currentMonth.Year,
                currentMonth.Month
            );

            for (int i = 0; i < 42; i++)
            {
                int row = i / 7;
                int column = i % 7;

                Guna2Panel dayPanel = new Guna2Panel();

                dayPanel.Dock = DockStyle.Fill;
                dayPanel.Margin = new Padding(3);
                dayPanel.BorderRadius = 8;
                dayPanel.BorderThickness = 1;
                dayPanel.BorderColor = Color.FromArgb(220, 230, 220);
                dayPanel.FillColor = Color.White;

                int dayNumber = i - startingDay + 1;

                if (dayNumber >= 1 && dayNumber <= daysInMonth)
                {
                    DateTime cellDate = new DateTime(
                        currentMonth.Year,
                        currentMonth.Month,
                        dayNumber
                    );

                    Label dayLabel = new Label();

                    dayLabel.Text = dayNumber.ToString();
                    dayLabel.Tag = cellDate;
                    dayLabel.Dock = DockStyle.Top;
                    dayLabel.Height = 30;
                    dayLabel.TextAlign = ContentAlignment.TopLeft;
                    dayLabel.Padding = new Padding(8);
                    dayLabel.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                    dayLabel.ForeColor = Color.FromArgb(54, 91, 67);
                    dayLabel.BackColor = Color.Transparent;

                    dayPanel.Controls.Add(dayLabel);
                    dayPanel.Tag = cellDate;

                    dayPanel.Cursor = Cursors.Hand;
                    dayPanel.Click += DayPanel_Click;
                    dayLabel.Cursor = Cursors.Hand;
                    dayLabel.Click += DayPanel_Click;
                }
                else
                {
                    dayPanel.FillColor = Color.FromArgb(248, 250, 248);

                }

                tlpCalendarDays.Controls.Add(dayPanel, column, row);
            }
        }



        private async void DayPanel_Click(object sender, EventArgs e)
        {
            Control clickedControl = sender as Control;

            if (clickedControl?.Tag is DateTime selectedDate)
            {
                await LoadSelectedDateTransactions(selectedDate);
            }
        }



        private async Task LoadSelectedDateTransactions(DateTime selectedDate)
        {
            int requestVersion = ++selectedDateRequestVersion;
            selectedDate = ToLocalCalendarDate(selectedDate);

            try
            {
                lblSelectedDate.Text = selectedDate.ToString("MMMM dd, yyyy");

                if (currentUser == null)
                {
                    lblSelectedDateTransactions.Text = "No logged-in user was found.";
                    lblSelectedDateTotal.Text = "Total: ₱0.00";
                    return;
                }

                DateTime startDate = selectedDate.Date;
                DateTime endDate = startDate.AddDays(1);

                var transactionFilter = Builders<Transaction>.Filter.And(
                    Builders<Transaction>.Filter.Eq(t => t.UserId, currentUser.Id),
                    Builders<Transaction>.Filter.Gte(t => t.TransactionDate, startDate),
                    Builders<Transaction>.Filter.Lt(t => t.TransactionDate, endDate)
                );

                var transactions = await db.Transactions
                    .Find(transactionFilter)
                    .SortBy(t => t.TransactionDate)
                    .ToListAsync();

                decimal totalIncome = 0;
                decimal totalExpenses = 0;
                var details = new List<string>();

                if (transactions.Count > 0)
                {
                    var transactionDetails = new List<string>();
                    foreach (var transaction in transactions)
                    {
                        if (transaction.Type.Equals("Income", StringComparison.OrdinalIgnoreCase))
                            totalIncome += transaction.Amount;
                        else if (transaction.Type.Equals("Expense", StringComparison.OrdinalIgnoreCase))
                            totalExpenses += transaction.Amount;

                        string sign = transaction.Type.Equals("Income", StringComparison.OrdinalIgnoreCase)
                            ? "+"
                            : "-";

                        transactionDetails.Add(
                            $"{sign} ₱{transaction.Amount:N2} - {transaction.Category}\n" +
                            $"{transaction.Description}"
                        );
                    }

                    details.Add("TRANSACTIONS\n" + string.Join(Environment.NewLine, transactionDetails));
                }

                var savings = await db.Savings
                    .Find(s => s.UserId == currentUser.Id && s.Date >= startDate && s.Date < endDate)
                    .SortBy(s => s.Date)
                    .ToListAsync();

                if (savings.Count > 0)
                {
                    decimal savingsTotal = savings.Sum(s => s.Amount);
                    details.Add("SAVINGS\n◆ + ₱" + savingsTotal.ToString("N2") + " saved");
                }

                var budgets = await db.Budgets
                    .Find(b => b.UserId == currentUser.Id)
                    .ToListAsync();

                var budgetIds = budgets.Select(b => b.BudgetId).Distinct().ToList();
                var budgetItems = new List<BudgetItems>();

                if (budgetIds.Count > 0)
                {
                    var budgetItemFilter = Builders<BudgetItems>.Filter.And(
                        Builders<BudgetItems>.Filter.In(i => i.BudgetId, budgetIds),
                        Builders<BudgetItems>.Filter.Gte(i => i.ScheduledDate, startDate),
                        Builders<BudgetItems>.Filter.Lt(i => i.ScheduledDate, endDate)
                    );

                    budgetItems = await db.BudgetItems
                        .Find(budgetItemFilter)
                        .SortBy(i => i.ItemName)
                        .ToListAsync();
                }

                if (budgetItems.Count > 0)
                {
                    decimal budgetTotal = budgetItems.Sum(i => i.ItemAmount * i.ItemPrice);
                    var budgetDetails = budgetItems
                        .GroupBy(item => item.BudgetId)
                        .Select(group =>
                        {
                            string presetName = budgets.FirstOrDefault(b => b.BudgetId == group.Key)?.BudgetName;
                            if (string.IsNullOrWhiteSpace(presetName))
                                presetName = "Unnamed budget";

                            var itemDetails = group.Select(item =>
                                $" - {item.ItemName}: ₱{(item.ItemAmount * item.ItemPrice):N2}");

                            return presetName + ":" + Environment.NewLine +
                                string.Join(Environment.NewLine, itemDetails);
                        })
                        .ToList();

                    details.Add("BUDGET ITEMS\n" +
                        string.Join(Environment.NewLine + Environment.NewLine, budgetDetails) +
                        $"\nPlanned total: ₱{budgetTotal:N2}");
                }

                if (requestVersion != selectedDateRequestVersion)
                    return;

                decimal dailyTotal = totalIncome - totalExpenses;
                lblSelectedDateTotal.Text = $"Transactions: ₱{dailyTotal:N2}";

                lblSelectedDateTransactions.Text = details.Count == 0
                    ? "No transactions, savings, or budgets recorded for this date."
                    : string.Join(Environment.NewLine + Environment.NewLine, details);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load selected date activity: " + ex.Message,
                    "Calendar Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }



        private async Task LoadMonthlyTransactions()
        {
            Users user = currentUser ?? Login.LoggedInUser;
            if (user == null)
            {
                return;
            }

            int requestVersion = ++calendarRequestVersion;

            try
            {
                DateTime startDate = new DateTime(
                    currentMonth.Year,
                    currentMonth.Month,
                    1,
                    0,
                    0,
                    0,
                    DateTimeKind.Local
                );

                DateTime endDate = startDate.AddMonths(1);

                var transactionFilter = Builders<Transaction>.Filter.And(
                    Builders<Transaction>.Filter.Eq(t => t.UserId, user.Id),
                    Builders<Transaction>.Filter.Gte(t => t.TransactionDate, startDate),
                    Builders<Transaction>.Filter.Lt(t => t.TransactionDate, endDate)
                );

                var transactions = await db.Transactions
                    .Find(transactionFilter)
                    .ToListAsync();

                var savings = await db.Savings
                    .Find(s => s.UserId == user.Id && s.Date >= startDate && s.Date < endDate)
                    .ToListAsync();

                var budgets = await db.Budgets
                    .Find(b => b.UserId == user.Id)
                    .ToListAsync();

                var budgetIds = budgets.Select(b => b.BudgetId).Distinct().ToList();
                var budgetItems = new List<BudgetItems>();

                if (budgetIds.Count > 0)
                {
                    var budgetItemFilter = Builders<BudgetItems>.Filter.And(
                        Builders<BudgetItems>.Filter.In(i => i.BudgetId, budgetIds),
                        Builders<BudgetItems>.Filter.Gte(i => i.ScheduledDate, startDate),
                        Builders<BudgetItems>.Filter.Lt(i => i.ScheduledDate, endDate)
                    );

                    budgetItems = await db.BudgetItems
                        .Find(budgetItemFilter)
                        .ToListAsync();
                }

                if (requestVersion != calendarRequestVersion)
                    return;

                HashSet<DateTime> datesWithTransactions =
                    new HashSet<DateTime>(transactions.Select(t => ToLocalCalendarDate(t.TransactionDate)));
                HashSet<DateTime> datesWithSavings =
                    new HashSet<DateTime>(savings.Select(s => ToLocalCalendarDate(s.Date)));
                HashSet<DateTime> datesWithBudgets =
                    new HashSet<DateTime>(budgetItems.Select(i => ToLocalCalendarDate(i.ScheduledDate)));

                foreach (Control control in tlpCalendarDays.Controls)
                {
                    if (control.Tag is DateTime cellDate)
                    {
                        foreach (Control existing in control.Controls
                            .OfType<Control>()
                            .Where(x => x.Name == "activityIndicator")
                            .ToList())
                        {
                            control.Controls.Remove(existing);
                            existing.Dispose();
                        }

                        bool hasTransactions = datesWithTransactions.Contains(cellDate.Date);
                        bool hasSavings = datesWithSavings.Contains(cellDate.Date);
                        bool hasBudgets = datesWithBudgets.Contains(cellDate.Date);

                        if (hasTransactions || hasSavings || hasBudgets)
                        {
                            var indicator = new FlowLayoutPanel
                            {
                                Name = "activityIndicator",
                                Dock = DockStyle.Bottom,
                                Height = 22,
                                BackColor = Color.Transparent,
                                FlowDirection = FlowDirection.LeftToRight,
                                WrapContents = false,
                                Margin = new Padding(0)
                            };

                            if (hasTransactions)
                                AddActivityIndicator(indicator, "●", Color.FromArgb(71, 123, 89), cellDate);
                            if (hasBudgets)
                                AddActivityIndicator(indicator, "■", Color.FromArgb(218, 165, 32), cellDate);
                            if (hasSavings)
                                AddActivityIndicator(indicator, "◆", Color.FromArgb(70, 130, 180), cellDate);

                            control.Controls.Add(indicator);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load calendar activity: " + ex.Message,
                    "Calendar Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private static DateTime ToLocalCalendarDate(DateTime date)
        {
            if (date.Kind == DateTimeKind.Utc)
                date = date.ToLocalTime();

            return DateTime.SpecifyKind(date.Date, DateTimeKind.Local);
        }

        private void AddActivityIndicator(FlowLayoutPanel indicator, string text, Color color, DateTime cellDate)
        {
            var label = new Label
            {
                Text = text,
                Width = 18,
                Height = 20,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = color,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Margin = new Padding(0),
                Tag = cellDate,
                Cursor = Cursors.Hand
            };

            label.Click += DayPanel_Click;
            indicator.Controls.Add(label);
        }

        private async void Calendar_Load(object sender, EventArgs e)
        {
            await LoadMonthlyTransactions();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard(Login.LoggedInUser);
            dashboard.FormClosed += (s, args) => this.Close();
            dashboard.Show();

            this.Hide();
        }

        private async void btnPreviousMonth_Click(object sender, EventArgs e)
        {
            currentMonth = currentMonth.AddMonths(-1);
            LoadCalendar();
            await LoadMonthlyTransactions();
        }

        private async void btnNextMonth_Click(object sender, EventArgs e)
        {
            currentMonth = currentMonth.AddMonths(1);
            LoadCalendar();
            await LoadMonthlyTransactions();
        }

        private void panelSidebar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panelCalendarHeader_Paint(object sender, PaintEventArgs e)
        {

        }
        
    }
}
