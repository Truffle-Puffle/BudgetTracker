using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using MongoDB.Driver;

namespace BudgetTracker
{
    public partial class SavingsForm : Form
    {
        private bool isLoadingSavings;

        public SavingsForm()
        {
            InitializeComponent();

            lblDate.Text = DateTime.Now.ToString("dddd, MMMM dd, yyyy").ToUpper();
            Load += SavingsForm_Load;
        }

        private async void SavingsForm_Load(object sender, EventArgs e)
        {
            await LoadSavingsDataAsync();
        }

        private async Task LoadSavingsDataAsync()
        {
            Users loggedInUser = Login.LoggedInUser;
            if (loggedInUser == null)
            {
                MessageBox.Show("No logged-in user was found.", "Savings", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (isLoadingSavings)
                return;

            isLoadingSavings = true;
            try
            {
                DBConnection db = new DBConnection();
                List<Savings> savings = await db.Savings
                    .Find(item => item.UserId == loggedInUser.Id)
                    .SortByDescending(item => item.Date)
                    .ToListAsync();

                lblBalanceAmount.Text = savings.Sum(item => item.Amount).ToString("C2");
                guna2DataGridView1.AutoGenerateColumns = true;
                guna2DataGridView1.ColumnHeadersHeight = 32;
                guna2DataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 64, 0);
                guna2DataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.Gold;
                guna2DataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                guna2DataGridView1.DataSource = savings
                    .Select(item => new { item.Date, item.Amount })
                    .ToList();

                if (guna2DataGridView1.Columns.Contains("Date"))
                {
                    guna2DataGridView1.Columns["Date"].HeaderText = "Date Saved";
                    guna2DataGridView1.Columns["Date"].DefaultCellStyle.Format = "MMM dd, yyyy";
                    guna2DataGridView1.Columns["Date"].FillWeight = 55;
                }

                if (guna2DataGridView1.Columns.Contains("Amount"))
                {
                    guna2DataGridView1.Columns["Amount"].HeaderText = "Amount Saved";
                    guna2DataGridView1.Columns["Amount"].DefaultCellStyle.Format = "C2";
                    guna2DataGridView1.Columns["Amount"].FillWeight = 45;
                }

                ConfigureMonthlySavingsChart(savings);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading savings: {ex.Message}", "Savings", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                isLoadingSavings = false;
            }
        }

        private void ConfigureMonthlySavingsChart(List<Savings> savings)
        {
            DateTime currentMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            DateTime firstMonth = currentMonth.AddMonths(-11);
            DateTime endMonth = currentMonth.AddMonths(1);

            Series monthlySeries = new Series("Amount Saved")
            {
                ChartType = SeriesChartType.Column,
                XValueType = ChartValueType.String,
                YValueType = ChartValueType.Double,
                IsValueShownAsLabel = true,
                LabelFormat = "C0",
                Color = Color.FromArgb(0, 100, 0),
                BorderColor = Color.Gold,
                BorderWidth = 1,
                ToolTip = "#VALX: #VALY{C2}"
            };

            for (DateTime month = firstMonth; month < endMonth; month = month.AddMonths(1))
            {
                decimal monthTotal = savings
                    .Where(item => item.Date >= month && item.Date < month.AddMonths(1))
                    .Sum(item => item.Amount);
                monthlySeries.Points.AddXY(month.ToString("MMM yy"), decimal.ToDouble(monthTotal));
            }

            chart1.Series.Clear();
            chart1.Series.Add(monthlySeries);
            chart1.ChartAreas[0].AxisX.Interval = 1;
            chart1.ChartAreas[0].AxisX.LabelStyle.Angle = -45;
            chart1.ChartAreas[0].AxisX.LabelStyle.ForeColor = Color.FromArgb(38, 59, 50);
            chart1.ChartAreas[0].AxisY.LabelStyle.Format = "C0";
            chart1.ChartAreas[0].AxisY.LabelStyle.ForeColor = Color.FromArgb(38, 59, 50);
            chart1.ChartAreas[0].AxisY.IsStartedFromZero = true;
            chart1.ChartAreas[0].AxisX.MajorGrid.Enabled = false;
            chart1.ChartAreas[0].AxisY.MajorGrid.LineColor = Color.FromArgb(220, 230, 220);
            chart1.ChartAreas[0].BackColor = Color.White;
            chart1.BackColor = Color.White;
            chart1.Legends[0].Enabled = false;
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

        private void btnTransactions_Click(object sender, EventArgs e)
        {
            Transactions transactions = new Transactions(Login.LoggedInUser);
            transactions.FormClosed += (s, args) => this.Close();
            transactions.Show();

            this.Hide();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard(Login.LoggedInUser);
            dashboard.FormClosed += (s, args) => this.Close();
            dashboard.Show();

            this.Hide();
        }

        private async void btnSavings_Click(object sender, EventArgs e)
        {
            await LoadSavingsDataAsync();
        }

        private void lblDate_Click(object sender, EventArgs e)
        {
            lblDate.Text = DateTime.Now.ToString("dddd, MMMM dd, yyyy").ToUpper();
        }
    }
}
