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
        private Users loggedInUser;
        private DBConnection db = new DBConnection();
        private bool isLoadingTransactions = false;



        public Calendar(Users user)
        {
            InitializeComponent();

            loggedInUser = user;

            currentMonth = new DateTime(
                DateTime.Today.Year,
                DateTime.Today.Month,
                1
            );

            LoadCalendar();
            this.Load += Calendar_Load;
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
            try
            {
                lblSelectedDate.Text = selectedDate.ToString("MMMM dd, yyyy");

                DateTime startDate = selectedDate.Date;
                DateTime endDate = startDate.AddDays(1);

                var filter = Builders<Transaction>.Filter.And(
                    Builders<Transaction>.Filter.Eq(t => t.UserId, loggedInUser.Id),
                    Builders<Transaction>.Filter.Gte(t => t.TransactionDate, startDate),
                    Builders<Transaction>.Filter.Lt(t => t.TransactionDate, endDate)
                );

                var transactions = await db.Transactions
                    .Find(filter)
                    .SortBy(t => t.TransactionDate)
                    .ToListAsync();

                decimal totalIncome = 0;
                decimal totalExpenses = 0;

                List<string> transactionDetails = new List<string>();

                foreach (var transaction in transactions)
                {
                    string type = transaction.Type;

                    if (type.Equals("Income", StringComparison.OrdinalIgnoreCase))
                    {
                        totalIncome += transaction.Amount;
                    }
                    else if (type.Equals("Expense", StringComparison.OrdinalIgnoreCase))
                    {
                        totalExpenses += transaction.Amount;
                    }

                    string sign = type.Equals("Income", StringComparison.OrdinalIgnoreCase)
                        ? "+"
                        : "-";

                    transactionDetails.Add(
                        $"{sign} ₱{transaction.Amount:N2} - {transaction.Category}\n" +
                        $"{transaction.Description}"
                    );
                }

                decimal dailyTotal = totalIncome - totalExpenses;

                lblSelectedDateTotal.Text = $"Total: ₱{dailyTotal:N2}";

                if (transactions.Count == 0)
                {
                    lblSelectedDateTransactions.Text =
                        "No transactions recorded for this date.";
                }
                else
                {
                    lblSelectedDateTransactions.Text =
                        string.Join(Environment.NewLine + Environment.NewLine,
                        transactionDetails);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load selected date transactions: " + ex.Message,
                    "Calendar Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }



        private async Task LoadMonthlyTransactions()
        {
            if (loggedInUser == null || isLoadingTransactions)
                return;

            isLoadingTransactions = true;

            try
            {
                DateTime startDate = new DateTime(
                    currentMonth.Year,
                    currentMonth.Month,
                    1
                );

                DateTime endDate = startDate.AddMonths(1);

                var filter = Builders<Transaction>.Filter.And(
                    Builders<Transaction>.Filter.Eq(
                        t => t.UserId, loggedInUser.Id
                    ),
                    Builders<Transaction>.Filter.Gte(
                        t => t.TransactionDate, startDate
                    ),
                    Builders<Transaction>.Filter.Lt(
                        t => t.TransactionDate, endDate
                    )
                );

                var transactions = await db.Transactions
                    .Find(filter)
                    .ToListAsync();

                HashSet<DateTime> datesWithTransactions =
                    new HashSet<DateTime>();

                foreach (var transaction in transactions)
                {
                    datesWithTransactions.Add(
                        transaction.TransactionDate.Date
                    );
                }

                foreach (Control control in tlpCalendarDays.Controls)
                {
                    if (control.Tag is DateTime cellDate)
                    {
                        // Nireremove yung old indicators bago mag-add ng bago
                        foreach (Control existing in control.Controls
                            .OfType<Label>()
                            .Where(x => x.Name == "transactionIndicator")
                            .ToList())
                        {
                            control.Controls.Remove(existing);
                            existing.Dispose();
                        }

                        // Add one indicator if nag eexist yung date sa datesWithTransactions
                        if (datesWithTransactions.Contains(cellDate.Date))
                        {
                            Label indicator = new Label();

                            indicator.Name = "transactionIndicator";
                            indicator.Text = "●";
                            indicator.Dock = DockStyle.Bottom;
                            indicator.Height = 20;
                            indicator.TextAlign = ContentAlignment.MiddleCenter;
                            indicator.ForeColor = Color.FromArgb(71, 123, 89);
                            indicator.Font = new Font(
                                "Segoe UI", 9, FontStyle.Bold
                            );

                            control.Controls.Add(indicator);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load calendar transactions: " + ex.Message,
                    "Calendar Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                isLoadingTransactions = false;
            }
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
