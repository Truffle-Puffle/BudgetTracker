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
            this.addButton = new System.Windows.Forms.Button();
            this.changeNameBtn = new System.Windows.Forms.Button();
            this.presetName = new System.Windows.Forms.Label();
            this.budgetItemsFlp = new System.Windows.Forms.FlowLayoutPanel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.saveChangesBtn = new System.Windows.Forms.Button();
            this.label = new System.Windows.Forms.Label();
            this.budgetPresetTotal = new System.Windows.Forms.Label();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(236)))), ((int)(((byte)(216)))));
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
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(69)))), ((int)(((byte)(18)))));
            this.panel1.Controls.Add(this.addButton);
            this.panel1.Controls.Add(this.changeNameBtn);
            this.panel1.Controls.Add(this.presetName);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(778, 122);
            this.panel1.TabIndex = 0;
            // 
            // addButton
            // 
            this.addButton.AutoSize = true;
            this.addButton.BackColor = System.Drawing.Color.Green;
            this.addButton.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.addButton.ForeColor = System.Drawing.Color.White;
            this.addButton.Location = new System.Drawing.Point(30, 60);
            this.addButton.Name = "addButton";
            this.addButton.Size = new System.Drawing.Size(123, 29);
            this.addButton.TabIndex = 2;
            this.addButton.Text = "Add Item/Service";
            this.addButton.UseVisualStyleBackColor = false;
            this.addButton.Click += new System.EventHandler(this.addBtn_Click);
            // 
            // changeNameBtn
            // 
            this.changeNameBtn.AutoSize = true;
            this.changeNameBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(236)))), ((int)(((byte)(216)))));
            this.changeNameBtn.Location = new System.Drawing.Point(30, 20);
            this.changeNameBtn.Name = "changeNameBtn";
            this.changeNameBtn.Size = new System.Drawing.Size(85, 23);
            this.changeNameBtn.TabIndex = 1;
            this.changeNameBtn.Text = "Change Name";
            this.changeNameBtn.UseVisualStyleBackColor = false;
            // 
            // presetName
            // 
            this.presetName.AutoSize = true;
            this.presetName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.presetName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(185)))), ((int)(((byte)(46)))));
            this.presetName.Location = new System.Drawing.Point(135, 24);
            this.presetName.Name = "presetName";
            this.presetName.Size = new System.Drawing.Size(87, 19);
            this.presetName.TabIndex = 0;
            this.presetName.Text = "Preset Name";
            // 
            // budgetItemsFlp
            // 
            this.budgetItemsFlp.AutoScroll = true;
            this.budgetItemsFlp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(236)))), ((int)(((byte)(216)))));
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
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(90)))), ((int)(((byte)(40)))));
            this.panel2.Controls.Add(this.saveChangesBtn);
            this.panel2.Controls.Add(this.label);
            this.panel2.Controls.Add(this.budgetPresetTotal);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(3, 519);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(778, 39);
            this.panel2.TabIndex = 2;
            // 
            // saveChangesBtn
            // 
            this.saveChangesBtn.AutoSize = true;
            this.saveChangesBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(185)))), ((int)(((byte)(46)))));
            this.saveChangesBtn.Location = new System.Drawing.Point(665, 9);
            this.saveChangesBtn.Name = "saveChangesBtn";
            this.saveChangesBtn.Size = new System.Drawing.Size(87, 23);
            this.saveChangesBtn.TabIndex = 5;
            this.saveChangesBtn.Text = "Save Changes";
            this.saveChangesBtn.UseVisualStyleBackColor = false;
            this.saveChangesBtn.Click += new System.EventHandler(this.saveChangesBtn_Click);
            // 
            // label
            // 
            this.label.AutoSize = true;
            this.label.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this.label.ForeColor = System.Drawing.Color.White;
            this.label.Location = new System.Drawing.Point(13, 10);
            this.label.Name = "label";
            this.label.Size = new System.Drawing.Size(128, 19);
            this.label.TabIndex = 4;
            this.label.Text = "Budget Preset Total";
            // 
            // budgetPresetTotal
            // 
            this.budgetPresetTotal.AutoSize = true;
            this.budgetPresetTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(185)))), ((int)(((byte)(46)))));
            this.budgetPresetTotal.Location = new System.Drawing.Point(147, 14);
            this.budgetPresetTotal.Name = "budgetPresetTotal";
            this.budgetPresetTotal.Size = new System.Drawing.Size(28, 13);
            this.budgetPresetTotal.TabIndex = 3;
            this.budgetPresetTotal.Text = "0.00";
            // 
            // EditBudgetForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 561);
            this.ControlBox = false;
            this.Controls.Add(this.tableLayoutPanel1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "EditBudgetForm";
            this.ShowIcon = false;
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.Text = "Edit Budget Preset";
            this.Load += new System.EventHandler(this.EditBudgetForm_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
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
    }
}