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
            this.Load += Form1_Load;
            panelOverlay.BackColor = Color.FromArgb(120, 0, 0, 0);


        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            MessageBox.Show("Form Load Event is Working!");

            DBConnection db = new DBConnection();

            bool connected = await db.TestConnectionAsync();

            MessageBox.Show(connected ? "MongoDB Connected!" : "Connection Failed!");
        }
    }
}
