namespace BudgetTracker
{
    partial class Dashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Dashboard));
            this.tlpMain = new System.Windows.Forms.TableLayoutPanel();
            this.panelMainBar = new System.Windows.Forms.Panel();
            this.tlpDashboard = new System.Windows.Forms.TableLayoutPanel();
            this.tlpCards = new System.Windows.Forms.TableLayoutPanel();
            this.panelBalance = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblBalanceAmount = new System.Windows.Forms.Label();
            this.lblBalance = new System.Windows.Forms.Label();
            this.panelSavings = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.lblSavingsAmount = new System.Windows.Forms.Label();
            this.lblSavings = new System.Windows.Forms.Label();
            this.panelIncome = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblIncomeAmount = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.panelExpenses = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lblExpenseAmount = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblMoto = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.tlpAnalytics = new System.Windows.Forms.TableLayoutPanel();
            this.panelCashFlow = new System.Windows.Forms.Panel();
            this.chartCashFlow = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.panel5 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.panelBudgetProcess = new System.Windows.Forms.Panel();
            this.flpBudgetProgress = new System.Windows.Forms.FlowLayoutPanel();
            this.panel6 = new System.Windows.Forms.Panel();
            this.lblBudgetProgress = new System.Windows.Forms.Label();
            this.tlpRecentTransactions = new System.Windows.Forms.TableLayoutPanel();
            this.pnlRecentHeader = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.panelDgv = new System.Windows.Forms.Panel();
            this.dgvRecentTransactions = new System.Windows.Forms.DataGridView();
            this.Date = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Type = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Category = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Description = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Amount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panelSidebar = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnCalendar = new System.Windows.Forms.Button();
            this.btnTransactions = new System.Windows.Forms.Button();
            this.btnAddBudget = new System.Windows.Forms.Button();
            this.btnSavings = new System.Windows.Forms.Button();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.tlpMain.SuspendLayout();
            this.panelMainBar.SuspendLayout();
            this.tlpDashboard.SuspendLayout();
            this.tlpCards.SuspendLayout();
            this.panelBalance.SuspendLayout();
            this.panelSavings.SuspendLayout();
            this.panelIncome.SuspendLayout();
            this.panelExpenses.SuspendLayout();
            this.panelHeader.SuspendLayout();
            this.tlpAnalytics.SuspendLayout();
            this.panelCashFlow.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartCashFlow)).BeginInit();
            this.panel5.SuspendLayout();
            this.panelBudgetProcess.SuspendLayout();
            this.panel6.SuspendLayout();
            this.tlpRecentTransactions.SuspendLayout();
            this.pnlRecentHeader.SuspendLayout();
            this.panelDgv.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentTransactions)).BeginInit();
            this.panelSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // tlpMain
            // 
            this.tlpMain.ColumnCount = 2;
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 172F));
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMain.Controls.Add(this.panelMainBar, 1, 0);
            this.tlpMain.Controls.Add(this.panelSidebar, 0, 0);
            this.tlpMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMain.Location = new System.Drawing.Point(0, 0);
            this.tlpMain.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tlpMain.Name = "tlpMain";
            this.tlpMain.RowCount = 1;
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMain.Size = new System.Drawing.Size(946, 628);
            this.tlpMain.TabIndex = 22;
            // 
            // panelMainBar
            // 
            this.panelMainBar.Controls.Add(this.tlpDashboard);
            this.panelMainBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMainBar.Location = new System.Drawing.Point(174, 2);
            this.panelMainBar.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panelMainBar.Name = "panelMainBar";
            this.panelMainBar.Size = new System.Drawing.Size(770, 624);
            this.panelMainBar.TabIndex = 1;
            // 
            // tlpDashboard
            // 
            this.tlpDashboard.ColumnCount = 1;
            this.tlpDashboard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpDashboard.Controls.Add(this.tlpCards, 0, 1);
            this.tlpDashboard.Controls.Add(this.panelHeader, 0, 0);
            this.tlpDashboard.Controls.Add(this.tlpAnalytics, 0, 2);
            this.tlpDashboard.Controls.Add(this.tlpRecentTransactions, 0, 3);
            this.tlpDashboard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpDashboard.Location = new System.Drawing.Point(0, 0);
            this.tlpDashboard.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tlpDashboard.Name = "tlpDashboard";
            this.tlpDashboard.RowCount = 4;
            this.tlpDashboard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 89F));
            this.tlpDashboard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.tlpDashboard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpDashboard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpDashboard.Size = new System.Drawing.Size(770, 624);
            this.tlpDashboard.TabIndex = 22;
            // 
            // tlpCards
            // 
            this.tlpCards.ColumnCount = 4;
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpCards.Controls.Add(this.panelBalance, 0, 0);
            this.tlpCards.Controls.Add(this.panelSavings, 3, 0);
            this.tlpCards.Controls.Add(this.panelIncome, 1, 0);
            this.tlpCards.Controls.Add(this.panelExpenses, 2, 0);
            this.tlpCards.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpCards.Location = new System.Drawing.Point(2, 91);
            this.tlpCards.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tlpCards.Name = "tlpCards";
            this.tlpCards.RowCount = 1;
            this.tlpCards.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCards.Size = new System.Drawing.Size(766, 126);
            this.tlpCards.TabIndex = 0;
            // 
            // panelBalance
            // 
            this.panelBalance.BackColor = System.Drawing.Color.White;
            this.panelBalance.Controls.Add(this.panel1);
            this.panelBalance.Controls.Add(this.lblBalanceAmount);
            this.panelBalance.Controls.Add(this.lblBalance);
            this.panelBalance.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBalance.Location = new System.Drawing.Point(6, 6);
            this.panelBalance.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.panelBalance.Name = "panelBalance";
            this.panelBalance.Size = new System.Drawing.Size(179, 114);
            this.panelBalance.TabIndex = 14;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(185)))), ((int)(((byte)(46)))));
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(179, 12);
            this.panel1.TabIndex = 2;
            // 
            // lblBalanceAmount
            // 
            this.lblBalanceAmount.AutoSize = true;
            this.lblBalanceAmount.Font = new System.Drawing.Font("Mongolian Baiti", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBalanceAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(90)))), ((int)(((byte)(40)))));
            this.lblBalanceAmount.Location = new System.Drawing.Point(12, 41);
            this.lblBalanceAmount.Name = "lblBalanceAmount";
            this.lblBalanceAmount.Size = new System.Drawing.Size(48, 20);
            this.lblBalanceAmount.TabIndex = 1;
            this.lblBalanceAmount.Text = "0.00";
            this.lblBalanceAmount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblBalance
            // 
            this.lblBalance.AutoSize = true;
            this.lblBalance.BackColor = System.Drawing.Color.Transparent;
            this.lblBalance.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBalance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(102)))), ((int)(((byte)(82)))));
            this.lblBalance.Location = new System.Drawing.Point(3, 76);
            this.lblBalance.Name = "lblBalance";
            this.lblBalance.Size = new System.Drawing.Size(128, 19);
            this.lblBalance.TabIndex = 0;
            this.lblBalance.Text = "Available Balance";
            this.lblBalance.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelSavings
            // 
            this.panelSavings.BackColor = System.Drawing.Color.White;
            this.panelSavings.Controls.Add(this.panel4);
            this.panelSavings.Controls.Add(this.lblSavingsAmount);
            this.panelSavings.Controls.Add(this.lblSavings);
            this.panelSavings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelSavings.Location = new System.Drawing.Point(579, 6);
            this.panelSavings.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.panelSavings.Name = "panelSavings";
            this.panelSavings.Size = new System.Drawing.Size(181, 114);
            this.panelSavings.TabIndex = 21;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(185)))), ((int)(((byte)(46)))));
            this.panel4.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel4.Location = new System.Drawing.Point(0, 0);
            this.panel4.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(181, 12);
            this.panel4.TabIndex = 21;
            // 
            // lblSavingsAmount
            // 
            this.lblSavingsAmount.AutoSize = true;
            this.lblSavingsAmount.Font = new System.Drawing.Font("Mongolian Baiti", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSavingsAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(90)))), ((int)(((byte)(40)))));
            this.lblSavingsAmount.Location = new System.Drawing.Point(16, 41);
            this.lblSavingsAmount.Name = "lblSavingsAmount";
            this.lblSavingsAmount.Size = new System.Drawing.Size(48, 20);
            this.lblSavingsAmount.TabIndex = 20;
            this.lblSavingsAmount.Text = "0.00";
            this.lblSavingsAmount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSavings
            // 
            this.lblSavings.AutoSize = true;
            this.lblSavings.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSavings.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(102)))), ((int)(((byte)(82)))));
            this.lblSavings.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.lblSavings.Location = new System.Drawing.Point(16, 76);
            this.lblSavings.Name = "lblSavings";
            this.lblSavings.Size = new System.Drawing.Size(50, 19);
            this.lblSavings.TabIndex = 1;
            this.lblSavings.Text = "Saved";
            this.lblSavings.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelIncome
            // 
            this.panelIncome.BackColor = System.Drawing.Color.White;
            this.panelIncome.Controls.Add(this.panel2);
            this.panelIncome.Controls.Add(this.lblIncomeAmount);
            this.panelIncome.Controls.Add(this.label5);
            this.panelIncome.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelIncome.Location = new System.Drawing.Point(197, 6);
            this.panelIncome.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.panelIncome.Name = "panelIncome";
            this.panelIncome.Size = new System.Drawing.Size(179, 114);
            this.panelIncome.TabIndex = 15;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(185)))), ((int)(((byte)(46)))));
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(179, 12);
            this.panel2.TabIndex = 19;
            // 
            // lblIncomeAmount
            // 
            this.lblIncomeAmount.AutoSize = true;
            this.lblIncomeAmount.Font = new System.Drawing.Font("Mongolian Baiti", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIncomeAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(90)))), ((int)(((byte)(40)))));
            this.lblIncomeAmount.Location = new System.Drawing.Point(12, 41);
            this.lblIncomeAmount.Name = "lblIncomeAmount";
            this.lblIncomeAmount.Size = new System.Drawing.Size(48, 20);
            this.lblIncomeAmount.TabIndex = 18;
            this.lblIncomeAmount.Text = "0.00";
            this.lblIncomeAmount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(102)))), ((int)(((byte)(82)))));
            this.label5.Location = new System.Drawing.Point(12, 76);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(58, 19);
            this.label5.TabIndex = 17;
            this.label5.Text = "Income";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelExpenses
            // 
            this.panelExpenses.BackColor = System.Drawing.Color.White;
            this.panelExpenses.Controls.Add(this.panel3);
            this.panelExpenses.Controls.Add(this.lblExpenseAmount);
            this.panelExpenses.Controls.Add(this.label6);
            this.panelExpenses.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelExpenses.Location = new System.Drawing.Point(388, 6);
            this.panelExpenses.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.panelExpenses.Name = "panelExpenses";
            this.panelExpenses.Size = new System.Drawing.Size(179, 114);
            this.panelExpenses.TabIndex = 16;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(185)))), ((int)(((byte)(46)))));
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(179, 12);
            this.panel3.TabIndex = 20;
            // 
            // lblExpenseAmount
            // 
            this.lblExpenseAmount.AutoSize = true;
            this.lblExpenseAmount.Font = new System.Drawing.Font("Mongolian Baiti", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblExpenseAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(90)))), ((int)(((byte)(40)))));
            this.lblExpenseAmount.Location = new System.Drawing.Point(14, 41);
            this.lblExpenseAmount.Name = "lblExpenseAmount";
            this.lblExpenseAmount.Size = new System.Drawing.Size(48, 20);
            this.lblExpenseAmount.TabIndex = 19;
            this.lblExpenseAmount.Text = "0.00";
            this.lblExpenseAmount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(102)))), ((int)(((byte)(82)))));
            this.label6.Location = new System.Drawing.Point(14, 76);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(47, 19);
            this.label6.TabIndex = 1;
            this.label6.Text = "Spent";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(69)))), ((int)(((byte)(18)))));
            this.panelHeader.Controls.Add(this.lblMoto);
            this.panelHeader.Controls.Add(this.lblDate);
            this.panelHeader.Controls.Add(this.lblWelcome);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelHeader.Location = new System.Drawing.Point(2, 2);
            this.panelHeader.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(766, 85);
            this.panelHeader.TabIndex = 1;
            // 
            // lblMoto
            // 
            this.lblMoto.AutoSize = true;
            this.lblMoto.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMoto.ForeColor = System.Drawing.Color.White;
            this.lblMoto.Location = new System.Drawing.Point(4, 56);
            this.lblMoto.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMoto.Name = "lblMoto";
            this.lblMoto.Size = new System.Drawing.Size(368, 20);
            this.lblMoto.TabIndex = 22;
            this.lblMoto.Text = "Track your income, expenses, and savings in one place.";
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDate.ForeColor = System.Drawing.Color.White;
            this.lblDate.Location = new System.Drawing.Point(6, 2);
            this.lblDate.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(31, 15);
            this.lblDate.TabIndex = 21;
            this.lblDate.Text = "Date";
            this.lblDate.Click += new System.EventHandler(this.lblDate_Click);
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(185)))), ((int)(((byte)(46)))));
            this.lblWelcome.Location = new System.Drawing.Point(2, 17);
            this.lblWelcome.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(127, 37);
            this.lblWelcome.TabIndex = 20;
            this.lblWelcome.Text = "Hi, User!";
            // 
            // tlpAnalytics
            // 
            this.tlpAnalytics.ColumnCount = 2;
            this.tlpAnalytics.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 65F));
            this.tlpAnalytics.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 35F));
            this.tlpAnalytics.Controls.Add(this.panelCashFlow, 0, 0);
            this.tlpAnalytics.Controls.Add(this.panelBudgetProcess, 1, 0);
            this.tlpAnalytics.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpAnalytics.Location = new System.Drawing.Point(2, 221);
            this.tlpAnalytics.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tlpAnalytics.Name = "tlpAnalytics";
            this.tlpAnalytics.RowCount = 1;
            this.tlpAnalytics.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpAnalytics.Size = new System.Drawing.Size(766, 198);
            this.tlpAnalytics.TabIndex = 2;
            // 
            // panelCashFlow
            // 
            this.panelCashFlow.BackColor = System.Drawing.Color.White;
            this.panelCashFlow.Controls.Add(this.chartCashFlow);
            this.panelCashFlow.Controls.Add(this.panel5);
            this.panelCashFlow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCashFlow.Location = new System.Drawing.Point(6, 6);
            this.panelCashFlow.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.panelCashFlow.Name = "panelCashFlow";
            this.panelCashFlow.Size = new System.Drawing.Size(485, 186);
            this.panelCashFlow.TabIndex = 0;
            // 
            // chartCashFlow
            // 
            chartArea1.Name = "ChartArea1";
            this.chartCashFlow.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartCashFlow.Legends.Add(legend1);
            this.chartCashFlow.Location = new System.Drawing.Point(6, 59);
            this.chartCashFlow.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.chartCashFlow.Name = "chartCashFlow";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chartCashFlow.Series.Add(series1);
            this.chartCashFlow.Size = new System.Drawing.Size(477, 109);
            this.chartCashFlow.TabIndex = 2;
            this.chartCashFlow.Text = "chart1";
            // 
            // panel5
            // 
            this.panel5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(185)))), ((int)(((byte)(46)))));
            this.panel5.Controls.Add(this.label1);
            this.panel5.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel5.Location = new System.Drawing.Point(0, 0);
            this.panel5.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(485, 30);
            this.panel5.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(102)))), ((int)(((byte)(82)))));
            this.label1.Location = new System.Drawing.Point(25, 2);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Cash Flow";
            // 
            // panelBudgetProcess
            // 
            this.panelBudgetProcess.BackColor = System.Drawing.Color.White;
            this.panelBudgetProcess.Controls.Add(this.flpBudgetProgress);
            this.panelBudgetProcess.Controls.Add(this.panel6);
            this.panelBudgetProcess.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBudgetProcess.Location = new System.Drawing.Point(503, 6);
            this.panelBudgetProcess.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.panelBudgetProcess.Name = "panelBudgetProcess";
            this.panelBudgetProcess.Size = new System.Drawing.Size(257, 186);
            this.panelBudgetProcess.TabIndex = 1;
            // 
            // flpBudgetProgress
            // 
            this.flpBudgetProgress.AutoScroll = true;
            this.flpBudgetProgress.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpBudgetProgress.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpBudgetProgress.Location = new System.Drawing.Point(0, 30);
            this.flpBudgetProgress.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.flpBudgetProgress.Name = "flpBudgetProgress";
            this.flpBudgetProgress.Padding = new System.Windows.Forms.Padding(8, 8, 8, 8);
            this.flpBudgetProgress.Size = new System.Drawing.Size(257, 156);
            this.flpBudgetProgress.TabIndex = 4;
            this.flpBudgetProgress.WrapContents = false;
            // 
            // panel6
            // 
            this.panel6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(185)))), ((int)(((byte)(46)))));
            this.panel6.Controls.Add(this.lblBudgetProgress);
            this.panel6.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel6.Location = new System.Drawing.Point(0, 0);
            this.panel6.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(257, 30);
            this.panel6.TabIndex = 2;
            // 
            // lblBudgetProgress
            // 
            this.lblBudgetProgress.AutoSize = true;
            this.lblBudgetProgress.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBudgetProgress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(102)))), ((int)(((byte)(82)))));
            this.lblBudgetProgress.Location = new System.Drawing.Point(19, 2);
            this.lblBudgetProgress.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblBudgetProgress.Name = "lblBudgetProgress";
            this.lblBudgetProgress.Size = new System.Drawing.Size(160, 25);
            this.lblBudgetProgress.TabIndex = 1;
            this.lblBudgetProgress.Text = "Budget Progress";
            // 
            // tlpRecentTransactions
            // 
            this.tlpRecentTransactions.ColumnCount = 1;
            this.tlpRecentTransactions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRecentTransactions.Controls.Add(this.pnlRecentHeader, 0, 0);
            this.tlpRecentTransactions.Controls.Add(this.panelDgv, 0, 1);
            this.tlpRecentTransactions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRecentTransactions.Location = new System.Drawing.Point(2, 423);
            this.tlpRecentTransactions.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tlpRecentTransactions.Name = "tlpRecentTransactions";
            this.tlpRecentTransactions.RowCount = 2;
            this.tlpRecentTransactions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 53F));
            this.tlpRecentTransactions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRecentTransactions.Size = new System.Drawing.Size(766, 199);
            this.tlpRecentTransactions.TabIndex = 3;
            // 
            // pnlRecentHeader
            // 
            this.pnlRecentHeader.Controls.Add(this.label4);
            this.pnlRecentHeader.Controls.Add(this.label3);
            this.pnlRecentHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRecentHeader.Location = new System.Drawing.Point(2, 2);
            this.pnlRecentHeader.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlRecentHeader.Name = "pnlRecentHeader";
            this.pnlRecentHeader.Size = new System.Drawing.Size(762, 49);
            this.pnlRecentHeader.TabIndex = 0;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(102)))), ((int)(((byte)(82)))));
            this.label4.Location = new System.Drawing.Point(5, 16);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(188, 25);
            this.label4.TabIndex = 1;
            this.label4.Text = "Recent Transactions";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(102)))), ((int)(((byte)(82)))));
            this.label3.Location = new System.Drawing.Point(19, 25);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(0, 15);
            this.label3.TabIndex = 0;
            // 
            // panelDgv
            // 
            this.panelDgv.Controls.Add(this.dgvRecentTransactions);
            this.panelDgv.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDgv.Location = new System.Drawing.Point(2, 55);
            this.panelDgv.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panelDgv.Name = "panelDgv";
            this.panelDgv.Size = new System.Drawing.Size(762, 142);
            this.panelDgv.TabIndex = 1;
            // 
            // dgvRecentTransactions
            // 
            this.dgvRecentTransactions.AllowUserToAddRows = false;
            this.dgvRecentTransactions.AllowUserToDeleteRows = false;
            this.dgvRecentTransactions.AllowUserToResizeRows = false;
            this.dgvRecentTransactions.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRecentTransactions.BackgroundColor = System.Drawing.Color.White;
            this.dgvRecentTransactions.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(185)))), ((int)(((byte)(46)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(59)))), ((int)(((byte)(50)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvRecentTransactions.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvRecentTransactions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRecentTransactions.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Date,
            this.Type,
            this.Category,
            this.Description,
            this.Amount});
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(59)))), ((int)(((byte)(50)))));
            dataGridViewCellStyle5.NullValue = null;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(235)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(59)))), ((int)(((byte)(50)))));
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvRecentTransactions.DefaultCellStyle = dataGridViewCellStyle5;
            this.dgvRecentTransactions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRecentTransactions.EnableHeadersVisualStyles = false;
            this.dgvRecentTransactions.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(235)))), ((int)(((byte)(231)))));
            this.dgvRecentTransactions.Location = new System.Drawing.Point(0, 0);
            this.dgvRecentTransactions.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvRecentTransactions.MultiSelect = false;
            this.dgvRecentTransactions.Name = "dgvRecentTransactions";
            this.dgvRecentTransactions.ReadOnly = true;
            this.dgvRecentTransactions.RowHeadersVisible = false;
            this.dgvRecentTransactions.RowHeadersWidth = 51;
            this.dgvRecentTransactions.RowTemplate.Height = 40;
            this.dgvRecentTransactions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRecentTransactions.Size = new System.Drawing.Size(762, 142);
            this.dgvRecentTransactions.TabIndex = 23;
            // 
            // Date
            // 
            this.Date.DataPropertyName = "TransactionDate";
            dataGridViewCellStyle2.Format = "d";
            dataGridViewCellStyle2.NullValue = null;
            this.Date.DefaultCellStyle = dataGridViewCellStyle2;
            this.Date.HeaderText = "Date";
            this.Date.MinimumWidth = 6;
            this.Date.Name = "Date";
            this.Date.ReadOnly = true;
            this.Date.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // Type
            // 
            this.Type.DataPropertyName = "Type";
            dataGridViewCellStyle3.Format = "₱#,##0.00";
            dataGridViewCellStyle3.NullValue = null;
            this.Type.DefaultCellStyle = dataGridViewCellStyle3;
            this.Type.HeaderText = "Type";
            this.Type.MinimumWidth = 6;
            this.Type.Name = "Type";
            this.Type.ReadOnly = true;
            // 
            // Category
            // 
            this.Category.DataPropertyName = "Category";
            this.Category.HeaderText = "Category";
            this.Category.MinimumWidth = 6;
            this.Category.Name = "Category";
            this.Category.ReadOnly = true;
            this.Category.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // Description
            // 
            this.Description.DataPropertyName = "Description";
            this.Description.HeaderText = "Description";
            this.Description.MinimumWidth = 6;
            this.Description.Name = "Description";
            this.Description.ReadOnly = true;
            this.Description.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // Amount
            // 
            this.Amount.DataPropertyName = "Amount";
            dataGridViewCellStyle4.Format = "₱#,##0.00";
            dataGridViewCellStyle4.NullValue = null;
            this.Amount.DefaultCellStyle = dataGridViewCellStyle4;
            this.Amount.HeaderText = "Amount";
            this.Amount.MinimumWidth = 6;
            this.Amount.Name = "Amount";
            this.Amount.ReadOnly = true;
            this.Amount.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // panelSidebar
            // 
            this.panelSidebar.Controls.Add(this.pictureBox2);
            this.panelSidebar.Controls.Add(this.btnLogout);
            this.panelSidebar.Controls.Add(this.btnCalendar);
            this.panelSidebar.Controls.Add(this.btnTransactions);
            this.panelSidebar.Controls.Add(this.btnAddBudget);
            this.panelSidebar.Controls.Add(this.btnSavings);
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelSidebar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.panelSidebar.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.panelSidebar.FillColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.panelSidebar.FillColor4 = System.Drawing.Color.Olive;
            this.panelSidebar.Location = new System.Drawing.Point(2, 2);
            this.panelSidebar.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Size = new System.Drawing.Size(168, 624);
            this.panelSidebar.TabIndex = 2;
            // 
            // btnLogout
            // 
            this.btnLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(153)))));
            this.btnLogout.Location = new System.Drawing.Point(28, 569);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(105, 31);
            this.btnLogout.TabIndex = 8;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnCalendar
            // 
            this.btnCalendar.BackColor = System.Drawing.Color.Transparent;
            this.btnCalendar.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnCalendar.FlatAppearance.BorderSize = 0;
            this.btnCalendar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalendar.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCalendar.ForeColor = System.Drawing.Color.Gold;
            this.btnCalendar.Location = new System.Drawing.Point(-8, 348);
            this.btnCalendar.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnCalendar.Name = "btnCalendar";
            this.btnCalendar.Size = new System.Drawing.Size(180, 37);
            this.btnCalendar.TabIndex = 10;
            this.btnCalendar.Text = "Calendar";
            this.btnCalendar.UseVisualStyleBackColor = false;
            this.btnCalendar.Click += new System.EventHandler(this.btnCalendar_Click);
            // 
            // btnTransactions
            // 
            this.btnTransactions.BackColor = System.Drawing.Color.Transparent;
            this.btnTransactions.FlatAppearance.BorderSize = 0;
            this.btnTransactions.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTransactions.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTransactions.ForeColor = System.Drawing.Color.Gold;
            this.btnTransactions.Location = new System.Drawing.Point(-8, 293);
            this.btnTransactions.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnTransactions.Name = "btnTransactions";
            this.btnTransactions.Size = new System.Drawing.Size(180, 37);
            this.btnTransactions.TabIndex = 0;
            this.btnTransactions.Text = "Transactions";
            this.btnTransactions.UseVisualStyleBackColor = false;
            this.btnTransactions.Click += new System.EventHandler(this.btnTransactions_Click);
            // 
            // btnAddBudget
            // 
            this.btnAddBudget.BackColor = System.Drawing.Color.Transparent;
            this.btnAddBudget.FlatAppearance.BorderSize = 0;
            this.btnAddBudget.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddBudget.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddBudget.ForeColor = System.Drawing.Color.Gold;
            this.btnAddBudget.Location = new System.Drawing.Point(-8, 190);
            this.btnAddBudget.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnAddBudget.Name = "btnAddBudget";
            this.btnAddBudget.Size = new System.Drawing.Size(180, 37);
            this.btnAddBudget.TabIndex = 0;
            this.btnAddBudget.Text = "Budget";
            this.btnAddBudget.UseVisualStyleBackColor = false;
            this.btnAddBudget.Click += new System.EventHandler(this.btnAddBudget_Click);
            // 
            // btnSavings
            // 
            this.btnSavings.BackColor = System.Drawing.Color.Transparent;
            this.btnSavings.FlatAppearance.BorderSize = 0;
            this.btnSavings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSavings.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSavings.ForeColor = System.Drawing.Color.Gold;
            this.btnSavings.Location = new System.Drawing.Point(-8, 245);
            this.btnSavings.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnSavings.Name = "btnSavings";
            this.btnSavings.Size = new System.Drawing.Size(180, 37);
            this.btnSavings.TabIndex = 9;
            this.btnSavings.Text = "Savings";
            this.btnSavings.UseVisualStyleBackColor = false;
            this.btnSavings.Click += new System.EventHandler(this.btnSavings_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox2.Image = global::BudgetTracker.Properties.Resources.pennywise_logo_transparent_mixedcase;
            this.pictureBox2.Location = new System.Drawing.Point(-100, 19);
            this.pictureBox2.Margin = new System.Windows.Forms.Padding(2);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(364, 130);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 14;
            this.pictureBox2.TabStop = false;
            // 
            // Dashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(946, 628);
            this.Controls.Add(this.tlpMain);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.MinimumSize = new System.Drawing.Size(782, 573);
            this.Name = "Dashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Dashboard";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Dashboard_Load);
            this.tlpMain.ResumeLayout(false);
            this.panelMainBar.ResumeLayout(false);
            this.tlpDashboard.ResumeLayout(false);
            this.tlpCards.ResumeLayout(false);
            this.panelBalance.ResumeLayout(false);
            this.panelBalance.PerformLayout();
            this.panelSavings.ResumeLayout(false);
            this.panelSavings.PerformLayout();
            this.panelIncome.ResumeLayout(false);
            this.panelIncome.PerformLayout();
            this.panelExpenses.ResumeLayout(false);
            this.panelExpenses.PerformLayout();
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.tlpAnalytics.ResumeLayout(false);
            this.panelCashFlow.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartCashFlow)).EndInit();
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            this.panelBudgetProcess.ResumeLayout(false);
            this.panel6.ResumeLayout(false);
            this.panel6.PerformLayout();
            this.tlpRecentTransactions.ResumeLayout(false);
            this.pnlRecentHeader.ResumeLayout(false);
            this.pnlRecentHeader.PerformLayout();
            this.panelDgv.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentTransactions)).EndInit();
            this.panelSidebar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpMain;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Panel panelMainBar;
        private System.Windows.Forms.TableLayoutPanel tlpDashboard;
        private System.Windows.Forms.Panel panelSavings;
        private System.Windows.Forms.Label lblSavingsAmount;
        private System.Windows.Forms.Label lblSavings;
        private System.Windows.Forms.Panel panelBalance;
        private System.Windows.Forms.Label lblBalanceAmount;
        private System.Windows.Forms.Label lblBalance;
        private System.Windows.Forms.Panel panelExpenses;
        private System.Windows.Forms.Label lblExpenseAmount;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Panel panelIncome;
        private System.Windows.Forms.Label lblIncomeAmount;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TableLayoutPanel tlpCards;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label lblMoto;
        private System.Windows.Forms.TableLayoutPanel tlpAnalytics;
        private System.Windows.Forms.Panel panelCashFlow;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panelBudgetProcess;
        private System.Windows.Forms.Label lblBudgetProgress;
        private System.Windows.Forms.TableLayoutPanel tlpRecentTransactions;
        private System.Windows.Forms.Panel pnlRecentHeader;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnAddBudget;
        private System.Windows.Forms.Button btnSavings;
        private System.Windows.Forms.Button btnTransactions;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Button btnCalendar;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel panelSidebar;
        private System.Windows.Forms.DataGridView dgvRecentTransactions;
        private System.Windows.Forms.DataGridViewTextBoxColumn Date;
        private System.Windows.Forms.DataGridViewTextBoxColumn Type;
        private System.Windows.Forms.DataGridViewTextBoxColumn Category;
        private System.Windows.Forms.DataGridViewTextBoxColumn Description;
        private System.Windows.Forms.DataGridViewTextBoxColumn Amount;
        private System.Windows.Forms.Panel panelDgv;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartCashFlow;
        private System.Windows.Forms.FlowLayoutPanel flpBudgetProgress;
        private System.Windows.Forms.PictureBox pictureBox2;
    }
}