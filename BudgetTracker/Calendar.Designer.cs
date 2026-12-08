namespace BudgetTracker
{
    partial class Calendar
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Calendar));
            this.tlpCalendarMain = new System.Windows.Forms.TableLayoutPanel();
            this.panelCalendarHeader = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            this.btnNextMonth = new Guna.UI2.WinForms.Guna2GradientButton();
            this.lblDate = new System.Windows.Forms.Label();
            this.btnPreviousMonth = new Guna.UI2.WinForms.Guna2GradientButton();
            this.tlpWeekdays = new System.Windows.Forms.TableLayoutPanel();
            this.lblFriday = new System.Windows.Forms.Label();
            this.lblThursday = new System.Windows.Forms.Label();
            this.lblWednesday = new System.Windows.Forms.Label();
            this.lblTuesday = new System.Windows.Forms.Label();
            this.lblMonday = new System.Windows.Forms.Label();
            this.labelSunday = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.tlpCalendarDays = new System.Windows.Forms.TableLayoutPanel();
            this.panelSelectedDate = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            this.lblSelectedDateTransactions = new System.Windows.Forms.Label();
            this.lblSelectedDateTotal = new System.Windows.Forms.Label();
            this.lblSelectedDate = new System.Windows.Forms.Label();
            this.tlpMain = new System.Windows.Forms.TableLayoutPanel();
            this.panelSidebar = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            this.btnBack = new System.Windows.Forms.Button();
            this.tlpCalendarBody = new System.Windows.Forms.TableLayoutPanel();
            this.tlpCalendarMain.SuspendLayout();
            this.panelCalendarHeader.SuspendLayout();
            this.tlpWeekdays.SuspendLayout();
            this.panelSelectedDate.SuspendLayout();
            this.tlpMain.SuspendLayout();
            this.panelSidebar.SuspendLayout();
            this.tlpCalendarBody.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpCalendarMain
            // 
            this.tlpCalendarMain.BackColor = System.Drawing.Color.Transparent;
            this.tlpCalendarMain.ColumnCount = 1;
            this.tlpCalendarMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCalendarMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 15F));
            this.tlpCalendarMain.Controls.Add(this.panelCalendarHeader, 0, 0);
            this.tlpCalendarMain.Controls.Add(this.tlpWeekdays, 0, 1);
            this.tlpCalendarMain.Controls.Add(this.tlpCalendarDays, 0, 2);
            this.tlpCalendarMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpCalendarMain.Location = new System.Drawing.Point(2, 2);
            this.tlpCalendarMain.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tlpCalendarMain.Name = "tlpCalendarMain";
            this.tlpCalendarMain.Padding = new System.Windows.Forms.Padding(11, 11, 11, 11);
            this.tlpCalendarMain.RowCount = 3;
            this.tlpCalendarMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 61F));
            this.tlpCalendarMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tlpCalendarMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCalendarMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.tlpCalendarMain.Size = new System.Drawing.Size(665, 481);
            this.tlpCalendarMain.TabIndex = 0;
            // 
            // panelCalendarHeader
            // 
            this.panelCalendarHeader.BorderRadius = 20;
            this.panelCalendarHeader.Controls.Add(this.btnNextMonth);
            this.panelCalendarHeader.Controls.Add(this.lblDate);
            this.panelCalendarHeader.Controls.Add(this.btnPreviousMonth);
            this.panelCalendarHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCalendarHeader.FillColor = System.Drawing.Color.Yellow;
            this.panelCalendarHeader.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.panelCalendarHeader.FillColor3 = System.Drawing.Color.Yellow;
            this.panelCalendarHeader.FillColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.panelCalendarHeader.Location = new System.Drawing.Point(13, 13);
            this.panelCalendarHeader.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panelCalendarHeader.Name = "panelCalendarHeader";
            this.panelCalendarHeader.Size = new System.Drawing.Size(639, 57);
            this.panelCalendarHeader.TabIndex = 0;
            this.panelCalendarHeader.Paint += new System.Windows.Forms.PaintEventHandler(this.panelCalendarHeader_Paint);
            // 
            // btnNextMonth
            // 
            this.btnNextMonth.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNextMonth.BorderRadius = 8;
            this.btnNextMonth.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnNextMonth.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnNextMonth.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnNextMonth.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnNextMonth.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnNextMonth.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnNextMonth.FillColor2 = System.Drawing.Color.Olive;
            this.btnNextMonth.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNextMonth.ForeColor = System.Drawing.Color.Beige;
            this.btnNextMonth.Location = new System.Drawing.Point(562, 11);
            this.btnNextMonth.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnNextMonth.Name = "btnNextMonth";
            this.btnNextMonth.Size = new System.Drawing.Size(42, 32);
            this.btnNextMonth.TabIndex = 3;
            this.btnNextMonth.Text = ">";
            this.btnNextMonth.Click += new System.EventHandler(this.btnNextMonth_Click);
            // 
            // lblDate
            // 
            this.lblDate.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDate.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.lblDate.Location = new System.Drawing.Point(174, 11);
            this.lblDate.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(291, 32);
            this.lblDate.TabIndex = 2;
            this.lblDate.Text = "Date";
            this.lblDate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnPreviousMonth
            // 
            this.btnPreviousMonth.BorderRadius = 8;
            this.btnPreviousMonth.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnPreviousMonth.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnPreviousMonth.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnPreviousMonth.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnPreviousMonth.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnPreviousMonth.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnPreviousMonth.FillColor2 = System.Drawing.Color.Olive;
            this.btnPreviousMonth.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPreviousMonth.ForeColor = System.Drawing.Color.Beige;
            this.btnPreviousMonth.Location = new System.Drawing.Point(26, 11);
            this.btnPreviousMonth.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnPreviousMonth.Name = "btnPreviousMonth";
            this.btnPreviousMonth.Size = new System.Drawing.Size(42, 32);
            this.btnPreviousMonth.TabIndex = 0;
            this.btnPreviousMonth.Text = "<";
            this.btnPreviousMonth.Click += new System.EventHandler(this.btnPreviousMonth_Click);
            // 
            // tlpWeekdays
            // 
            this.tlpWeekdays.ColumnCount = 7;
            this.tlpWeekdays.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tlpWeekdays.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tlpWeekdays.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.08451F));
            this.tlpWeekdays.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.241F));
            this.tlpWeekdays.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 13.92801F));
            this.tlpWeekdays.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.08451F));
            this.tlpWeekdays.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15.02347F));
            this.tlpWeekdays.Controls.Add(this.lblFriday, 5, 0);
            this.tlpWeekdays.Controls.Add(this.lblThursday, 4, 0);
            this.tlpWeekdays.Controls.Add(this.lblWednesday, 3, 0);
            this.tlpWeekdays.Controls.Add(this.lblTuesday, 2, 0);
            this.tlpWeekdays.Controls.Add(this.lblMonday, 1, 0);
            this.tlpWeekdays.Controls.Add(this.labelSunday, 0, 0);
            this.tlpWeekdays.Controls.Add(this.label6, 6, 0);
            this.tlpWeekdays.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpWeekdays.Location = new System.Drawing.Point(13, 74);
            this.tlpWeekdays.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tlpWeekdays.Name = "tlpWeekdays";
            this.tlpWeekdays.RowCount = 1;
            this.tlpWeekdays.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpWeekdays.Size = new System.Drawing.Size(639, 28);
            this.tlpWeekdays.TabIndex = 1;
            // 
            // lblFriday
            // 
            this.lblFriday.AutoSize = true;
            this.lblFriday.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFriday.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFriday.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(91)))), ((int)(((byte)(67)))));
            this.lblFriday.Location = new System.Drawing.Point(454, 0);
            this.lblFriday.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblFriday.Name = "lblFriday";
            this.lblFriday.Size = new System.Drawing.Size(86, 28);
            this.lblFriday.TabIndex = 6;
            this.lblFriday.Text = "Friday";
            this.lblFriday.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblThursday
            // 
            this.lblThursday.AutoSize = true;
            this.lblThursday.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblThursday.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblThursday.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(91)))), ((int)(((byte)(67)))));
            this.lblThursday.Location = new System.Drawing.Point(365, 0);
            this.lblThursday.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblThursday.Name = "lblThursday";
            this.lblThursday.Size = new System.Drawing.Size(85, 28);
            this.lblThursday.TabIndex = 4;
            this.lblThursday.Text = "Thursday";
            this.lblThursday.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblWednesday
            // 
            this.lblWednesday.AutoSize = true;
            this.lblWednesday.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblWednesday.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWednesday.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(91)))), ((int)(((byte)(67)))));
            this.lblWednesday.Location = new System.Drawing.Point(274, 0);
            this.lblWednesday.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblWednesday.Name = "lblWednesday";
            this.lblWednesday.Size = new System.Drawing.Size(87, 28);
            this.lblWednesday.TabIndex = 3;
            this.lblWednesday.Text = "Wednesday";
            this.lblWednesday.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTuesday
            // 
            this.lblTuesday.AutoSize = true;
            this.lblTuesday.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTuesday.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTuesday.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(91)))), ((int)(((byte)(67)))));
            this.lblTuesday.Location = new System.Drawing.Point(184, 0);
            this.lblTuesday.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTuesday.Name = "lblTuesday";
            this.lblTuesday.Size = new System.Drawing.Size(86, 28);
            this.lblTuesday.TabIndex = 2;
            this.lblTuesday.Text = "Tuesday";
            this.lblTuesday.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMonday
            // 
            this.lblMonday.AutoSize = true;
            this.lblMonday.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMonday.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMonday.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(91)))), ((int)(((byte)(67)))));
            this.lblMonday.Location = new System.Drawing.Point(93, 0);
            this.lblMonday.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMonday.Name = "lblMonday";
            this.lblMonday.Size = new System.Drawing.Size(87, 28);
            this.lblMonday.TabIndex = 1;
            this.lblMonday.Text = "Monday";
            this.lblMonday.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelSunday
            // 
            this.labelSunday.AutoSize = true;
            this.labelSunday.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelSunday.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelSunday.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(91)))), ((int)(((byte)(67)))));
            this.labelSunday.Location = new System.Drawing.Point(2, 0);
            this.labelSunday.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelSunday.Name = "labelSunday";
            this.labelSunday.Size = new System.Drawing.Size(87, 28);
            this.labelSunday.TabIndex = 0;
            this.labelSunday.Text = "Sunday";
            this.labelSunday.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(91)))), ((int)(((byte)(67)))));
            this.label6.Location = new System.Drawing.Point(544, 0);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(93, 28);
            this.label6.TabIndex = 5;
            this.label6.Text = "Saturday";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tlpCalendarDays
            // 
            this.tlpCalendarDays.ColumnCount = 7;
            this.tlpCalendarDays.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tlpCalendarDays.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tlpCalendarDays.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tlpCalendarDays.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tlpCalendarDays.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tlpCalendarDays.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tlpCalendarDays.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tlpCalendarDays.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpCalendarDays.Location = new System.Drawing.Point(13, 106);
            this.tlpCalendarDays.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tlpCalendarDays.Name = "tlpCalendarDays";
            this.tlpCalendarDays.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tlpCalendarDays.RowCount = 6;
            this.tlpCalendarDays.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tlpCalendarDays.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tlpCalendarDays.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tlpCalendarDays.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tlpCalendarDays.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tlpCalendarDays.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tlpCalendarDays.Size = new System.Drawing.Size(639, 362);
            this.tlpCalendarDays.TabIndex = 2;
            // 
            // panelSelectedDate
            // 
            this.panelSelectedDate.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(230)))), ((int)(((byte)(220)))));
            this.panelSelectedDate.BorderRadius = 20;
            this.panelSelectedDate.BorderThickness = 1;
            this.panelSelectedDate.Controls.Add(this.lblSelectedDateTransactions);
            this.panelSelectedDate.Controls.Add(this.lblSelectedDateTotal);
            this.panelSelectedDate.Controls.Add(this.lblSelectedDate);
            this.panelSelectedDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelSelectedDate.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.panelSelectedDate.FillColor2 = System.Drawing.Color.Yellow;
            this.panelSelectedDate.FillColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.panelSelectedDate.FillColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.panelSelectedDate.Location = new System.Drawing.Point(671, 2);
            this.panelSelectedDate.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panelSelectedDate.Name = "panelSelectedDate";
            this.panelSelectedDate.Size = new System.Drawing.Size(221, 481);
            this.panelSelectedDate.TabIndex = 0;
            // 
            // lblSelectedDateTransactions
            // 
            this.lblSelectedDateTransactions.AutoSize = true;
            this.lblSelectedDateTransactions.BackColor = System.Drawing.Color.Transparent;
            this.lblSelectedDateTransactions.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelectedDateTransactions.ForeColor = System.Drawing.Color.Yellow;
            this.lblSelectedDateTransactions.Location = new System.Drawing.Point(11, 119);
            this.lblSelectedDateTransactions.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSelectedDateTransactions.Name = "lblSelectedDateTransactions";
            this.lblSelectedDateTransactions.Size = new System.Drawing.Size(145, 26);
            this.lblSelectedDateTransactions.TabIndex = 3;
            this.lblSelectedDateTransactions.Text = "Selected day\'s transactions\r\n will appear here.";
            // 
            // lblSelectedDateTotal
            // 
            this.lblSelectedDateTotal.AutoSize = true;
            this.lblSelectedDateTotal.BackColor = System.Drawing.Color.Transparent;
            this.lblSelectedDateTotal.Font = new System.Drawing.Font("Segoe UI", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelectedDateTotal.ForeColor = System.Drawing.Color.Gold;
            this.lblSelectedDateTotal.Location = new System.Drawing.Point(9, 77);
            this.lblSelectedDateTotal.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSelectedDateTotal.Name = "lblSelectedDateTotal";
            this.lblSelectedDateTotal.Size = new System.Drawing.Size(118, 25);
            this.lblSelectedDateTotal.TabIndex = 1;
            this.lblSelectedDateTotal.Text = "Total: ₱0.00";
            // 
            // lblSelectedDate
            // 
            this.lblSelectedDate.AutoSize = true;
            this.lblSelectedDate.BackColor = System.Drawing.Color.Transparent;
            this.lblSelectedDate.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelectedDate.ForeColor = System.Drawing.Color.Gold;
            this.lblSelectedDate.Location = new System.Drawing.Point(10, 39);
            this.lblSelectedDate.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSelectedDate.Name = "lblSelectedDate";
            this.lblSelectedDate.Size = new System.Drawing.Size(89, 19);
            this.lblSelectedDate.TabIndex = 0;
            this.lblSelectedDate.Text = "Select a date";
            // 
            // tlpMain
            // 
            this.tlpMain.ColumnCount = 1;
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 172F));
            this.tlpMain.Controls.Add(this.panelSidebar, 0, 0);
            this.tlpMain.Controls.Add(this.tlpCalendarBody, 0, 1);
            this.tlpMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMain.Location = new System.Drawing.Point(0, 0);
            this.tlpMain.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tlpMain.Name = "tlpMain";
            this.tlpMain.RowCount = 2;
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 61F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMain.Size = new System.Drawing.Size(898, 550);
            this.tlpMain.TabIndex = 1;
            // 
            // panelSidebar
            // 
            this.panelSidebar.Controls.Add(this.btnBack);
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelSidebar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.panelSidebar.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.panelSidebar.FillColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.panelSidebar.FillColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.panelSidebar.Location = new System.Drawing.Point(2, 2);
            this.panelSidebar.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Size = new System.Drawing.Size(894, 57);
            this.panelSidebar.TabIndex = 1;
            this.panelSidebar.Paint += new System.Windows.Forms.PaintEventHandler(this.panelSidebar_Paint);
            // 
            // btnBack
            // 
            this.btnBack.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBack.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(153)))));
            this.btnBack.Location = new System.Drawing.Point(739, 9);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(105, 31);
            this.btnBack.TabIndex = 9;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // tlpCalendarBody
            // 
            this.tlpCalendarBody.ColumnCount = 2;
            this.tlpCalendarBody.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCalendarBody.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 225F));
            this.tlpCalendarBody.Controls.Add(this.panelSelectedDate, 1, 0);
            this.tlpCalendarBody.Controls.Add(this.tlpCalendarMain, 0, 0);
            this.tlpCalendarBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpCalendarBody.Location = new System.Drawing.Point(2, 63);
            this.tlpCalendarBody.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tlpCalendarBody.Name = "tlpCalendarBody";
            this.tlpCalendarBody.RowCount = 1;
            this.tlpCalendarBody.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCalendarBody.Size = new System.Drawing.Size(894, 485);
            this.tlpCalendarBody.TabIndex = 2;
            // 
            // Calendar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(898, 550);
            this.Controls.Add(this.tlpMain);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "Calendar";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Calendar";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Calendar_Load);
            this.tlpCalendarMain.ResumeLayout(false);
            this.panelCalendarHeader.ResumeLayout(false);
            this.tlpWeekdays.ResumeLayout(false);
            this.tlpWeekdays.PerformLayout();
            this.panelSelectedDate.ResumeLayout(false);
            this.panelSelectedDate.PerformLayout();
            this.tlpMain.ResumeLayout(false);
            this.panelSidebar.ResumeLayout(false);
            this.tlpCalendarBody.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpCalendarMain;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel panelCalendarHeader;
        private System.Windows.Forms.TableLayoutPanel tlpWeekdays;
        private System.Windows.Forms.Label labelSunday;
        private System.Windows.Forms.Label lblFriday;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblThursday;
        private System.Windows.Forms.Label lblWednesday;
        private System.Windows.Forms.Label lblTuesday;
        private System.Windows.Forms.Label lblMonday;
        private System.Windows.Forms.TableLayoutPanel tlpCalendarDays;
        private System.Windows.Forms.TableLayoutPanel tlpMain;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel panelSidebar;
        private Guna.UI2.WinForms.Guna2GradientButton btnPreviousMonth;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Button btnBack;
        private Guna.UI2.WinForms.Guna2GradientButton btnNextMonth;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel panelSelectedDate;
        private System.Windows.Forms.Label lblSelectedDateTotal;
        private System.Windows.Forms.Label lblSelectedDate;
        private System.Windows.Forms.TableLayoutPanel tlpCalendarBody;
        private System.Windows.Forms.Label lblSelectedDateTransactions;
    }
}