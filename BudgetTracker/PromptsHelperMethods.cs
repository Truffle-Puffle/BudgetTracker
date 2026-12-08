using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BudgetTracker
{
    public class PromptsHelperMethods
    {
        // --------------------------------------------------------------------------
        //      {Public helper methods to create controls for the prompt forms}
        // --------------------------------------------------------------------------

        // Helper method to create a new form for prompts
        public static Form CreatePromptForm(string title, int width, int height)
        {
            return new Form
            {
                ClientSize = new Size(width, height),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = title,
                StartPosition = FormStartPosition.CenterScreen,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.FromArgb(245, 246, 238),
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(38, 59, 50)
            };
        }

        // Helper method to create a label for prompts
        public static Guna2HtmlLabel CreatePromptLabel(string text, int left, int top)
        {
            return new Guna2HtmlLabel
            {
                Left = left,
                Top = top,
                Text = text,
                AutoSize = true,
                BackColor = Color.Transparent,
                ForeColor = Color.FromArgb(38, 59, 50),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
        }

        // Helper method to create a text box for prompts
        public static Guna2TextBox CreatePromptTextBox(int left, int top, int width, string placeholder)
        {
            return new Guna2TextBox
            {
                Left = left,
                Top = top,
                Width = width,
                Height = 36,
                BorderRadius = 8,
                FillColor = Color.White,
                ForeColor = Color.FromArgb(38, 59, 50),
                Font = new Font("Segoe UI", 9F),
                PlaceholderText = placeholder
            };
        }

        // Helper method to create a numeric up-down control for prompts
        public static Guna2NumericUpDown CreatePromptNumericUpDown(int left, int top, int width,
            decimal minimum, decimal maximum, int decimalPlaces, decimal value)
        {
            return new Guna2NumericUpDown
            {
                Left = left,
                Top = top,
                Width = width,
                Height = 36,
                Minimum = minimum,
                Maximum = maximum,
                DecimalPlaces = decimalPlaces,
                Value = value,
                BorderRadius = 8,
                FillColor = Color.White,
                ForeColor = Color.FromArgb(38, 59, 50),
                Font = new Font("Segoe UI", 9F),
                UpDownButtonFillColor = Color.FromArgb(0, 64, 0),
                UpDownButtonForeColor = Color.Gold
            };
        }

        // Helper method to create a date-time picker for prompts
        public static Guna2DateTimePicker CreatePromptDateTimePicker(int left, int top, int width, DateTime value)
        {
            return new Guna2DateTimePicker
            {
                Left = left,
                Top = top,
                Width = width,
                Height = 36,
                Format = DateTimePickerFormat.Short,
                Value = value,
                BorderRadius = 8,
                FillColor = Color.White,
                ForeColor = Color.FromArgb(38, 59, 50),
                Font = new Font("Segoe UI", 9F)
            };
        }

        // Helper method to create a button for prompts
        public static Guna2Button CreatePromptButton(string text, int left, int top, DialogResult dialogResult)
        {
            return new Guna2Button
            {
                Text = text,
                Left = left,
                Top = top,
                Width = 110,
                Height = 38,
                BorderRadius = 18,
                FillColor = Color.FromArgb(0, 64, 0),
                ForeColor = Color.FromArgb(255, 255, 153),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                DialogResult = dialogResult
            };
        }
    }
}
