using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BudgetTracker
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
            panelOverlay.BackColor = Color.FromArgb(120, 0, 0, 0);


        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void linkSignUp_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            SignUp signup = new SignUp();
            signup.Show();

            this.Hide();
        }
    }
}
