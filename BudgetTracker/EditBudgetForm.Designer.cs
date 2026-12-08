namespace BudgetTracker
{
    partial class EditBudgetForm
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
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.guna2CustomGradientPanel2 = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            this.changeNameBtn = new System.Windows.Forms.Button();
            this.addButton = new System.Windows.Forms.Button();
            this.presetName = new System.Windows.Forms.Label();
            this.budgetItemsFlp = new System.Windows.Forms.FlowLayoutPanel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.guna2CustomGradientPanel1 = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            this.saveChangesBtn = new System.Windows.Forms.Button();
            this.label = new System.Windows.Forms.Label();
            this.budgetPresetTotal = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.guna2CustomGradientPanel2.SuspendLayout();
            this.panel2.SuspendLayout();
            this.guna2CustomGradientPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.budgetItemsFlp, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.panel2, 0, 2);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 24.77718F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 75.22282F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(784, 561);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.guna2CustomGradientPanel2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(778, 122);
            this.panel1.TabIndex = 0;
            // 
            // guna2CustomGradientPanel2
            // 
            this.guna2CustomGradientPanel2.Controls.Add(this.pictureBox2);
            this.guna2CustomGradientPanel2.Controls.Add(this.changeNameBtn);
            this.guna2CustomGradientPanel2.Controls.Add(this.addButton);
            this.guna2CustomGradientPanel2.Controls.Add(this.presetName);
            this.guna2CustomGradientPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2CustomGradientPanel2.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.guna2CustomGradientPanel2.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.guna2CustomGradientPanel2.FillColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.guna2CustomGradientPanel2.FillColor4 = System.Drawing.Color.Olive;
            this.guna2CustomGradientPanel2.Location = new System.Drawing.Point(0, 0);
            this.guna2CustomGradientPanel2.Name = "guna2CustomGradientPanel2";
            this.guna2CustomGradientPanel2.Size = new System.Drawing.Size(778, 122);
            this.guna2CustomGradientPanel2.TabIndex = 3;
            // 
            // changeNameBtn
            // 
            this.changeNameBtn.AutoSize = true;
            this.changeNameBtn.BackColor = System.Drawing.Color.Gold;
            this.changeNameBtn.ForeColor = System.Drawing.Color.Black;
            this.changeNameBtn.Location = new System.Drawing.Point(17, 31);
            this.changeNameBtn.Name = "changeNameBtn";
            this.changeNameBtn.Size = new System.Drawing.Size(98, 23);
            this.changeNameBtn.TabIndex = 1;
            this.changeNameBtn.Text = "Change Name";
            this.changeNameBtn.UseVisualStyleBackColor = false;
            this.changeNameBtn.Click += new System.EventHandler(this.changeNameBtn_Click);
            // 
            // addButton
            // 
            this.addButton.AutoSize = true;
            this.addButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.addButton.Font = new System.Drawing.Font("Segoe UI Light", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.addButton.ForeColor = System.Drawing.Color.White;
            this.addButton.Location = new System.Drawing.Point(17, 80);
            this.addButton.Name = "addButton";
            this.addButton.Size = new System.Drawing.Size(125, 27);
            this.addButton.TabIndex = 2;
            this.addButton.Text = "Add Item/Service";
            this.addButton.UseVisualStyleBackColor = false;
            this.addButton.Click += new System.EventHandler(this.addBtn_Click);
            // 
            // presetName
            // 
            this.presetName.AutoSize = true;
            this.presetName.BackColor = System.Drawing.Color.Transparent;
            this.presetName.ForeColor = System.Drawing.Color.White;
            this.presetName.Location = new System.Drawing.Point(121, 36);
            this.presetName.Name = "presetName";
            this.presetName.Size = new System.Drawing.Size(68, 13);
            this.presetName.TabIndex = 0;
            this.presetName.Text = "Preset Name";
            // 
            // budgetItemsFlp
            // 
            this.budgetItemsFlp.AutoScroll = true;
            this.budgetItemsFlp.BackColor = System.Drawing.Color.Honeydew;
            this.budgetItemsFlp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.budgetItemsFlp.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.budgetItemsFlp.Location = new System.Drawing.Point(3, 131);
            this.budgetItemsFlp.Name = "budgetItemsFlp";
            this.budgetItemsFlp.Size = new System.Drawing.Size(778, 382);
            this.budgetItemsFlp.TabIndex = 1;
            this.budgetItemsFlp.WrapContents = false;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.guna2CustomGradientPanel1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(3, 519);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(778, 39);
            this.panel2.TabIndex = 2;
            // 
            // guna2CustomGradientPanel1
            // 
            this.guna2CustomGradientPanel1.Controls.Add(this.saveChangesBtn);
            this.guna2CustomGradientPanel1.Controls.Add(this.label);
            this.guna2CustomGradientPanel1.Controls.Add(this.budgetPresetTotal);
            this.guna2CustomGradientPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2CustomGradientPanel1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.guna2CustomGradientPanel1.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.guna2CustomGradientPanel1.FillColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.guna2CustomGradientPanel1.FillColor4 = System.Drawing.Color.Olive;
            this.guna2CustomGradientPanel1.Location = new System.Drawing.Point(0, 0);
            this.guna2CustomGradientPanel1.Name = "guna2CustomGradientPanel1";
            this.guna2CustomGradientPanel1.Size = new System.Drawing.Size(778, 39);
            this.guna2CustomGradientPanel1.TabIndex = 6;
            // 
            // saveChangesBtn
            // 
            this.saveChangesBtn.AutoSize = true;
            this.saveChangesBtn.BackColor = System.Drawing.Color.Gold;
            this.saveChangesBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.saveChangesBtn.Location = new System.Drawing.Point(670, 7);
            this.saveChangesBtn.Name = "saveChangesBtn";
            this.saveChangesBtn.Size = new System.Drawing.Size(99, 23);
            this.saveChangesBtn.TabIndex = 5;
            this.saveChangesBtn.Text = "Save Changes";
            this.saveChangesBtn.UseVisualStyleBackColor = false;
            this.saveChangesBtn.Click += new System.EventHandler(this.saveChangesBtn_Click);
            // 
            // label
            // 
            this.label.AutoSize = true;
            this.label.BackColor = System.Drawing.Color.Transparent;
            this.label.ForeColor = System.Drawing.Color.White;
            this.label.Location = new System.Drawing.Point(14, 12);
            this.label.Name = "label";
            this.label.Size = new System.Drawing.Size(101, 13);
            this.label.TabIndex = 4;
            this.label.Text = "Budget Preset Total";
            // 
            // budgetPresetTotal
            // 
            this.budgetPresetTotal.AutoSize = true;
            this.budgetPresetTotal.BackColor = System.Drawing.Color.Transparent;
            this.budgetPresetTotal.ForeColor = System.Drawing.Color.White;
            this.budgetPresetTotal.Location = new System.Drawing.Point(121, 12);
            this.budgetPresetTotal.Name = "budgetPresetTotal";
            this.budgetPresetTotal.Size = new System.Drawing.Size(28, 13);
            this.budgetPresetTotal.TabIndex = 3;
            this.budgetPresetTotal.Text = "0.00";
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox2.Image = global::BudgetTracker.Properties.Resources.pennywise_logo_transparent_mixedcase;
            this.pictureBox2.Location = new System.Drawing.Point(537, 0);
            this.pictureBox2.Margin = new System.Windows.Forms.Padding(2);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(352, 112);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 15;
            this.pictureBox2.TabStop = false;
            // 
            // EditBudgetForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 561);
            this.ControlBox = false;
            this.Controls.Add(this.tableLayoutPanel1);
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(800, 600);
            this.MinimizeBox = false;
            this.Name = "EditBudgetForm";
            this.ShowIcon = false;
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Edit Budget Preset";
            this.Load += new System.EventHandler(this.EditBudgetForm_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.guna2CustomGradientPanel2.ResumeLayout(false);
            this.guna2CustomGradientPanel2.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.guna2CustomGradientPanel1.ResumeLayout(false);
            this.guna2CustomGradientPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.FlowLayoutPanel budgetItemsFlp;
        private System.Windows.Forms.Label label;
        private System.Windows.Forms.Label budgetPresetTotal;
        private System.Windows.Forms.Button addButton;
        private System.Windows.Forms.Button changeNameBtn;
        private System.Windows.Forms.Label presetName;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button saveChangesBtn;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel guna2CustomGradientPanel1;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel guna2CustomGradientPanel2;
        private System.Windows.Forms.PictureBox pictureBox2;
    }
}