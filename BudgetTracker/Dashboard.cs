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
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        public Users LoggedInUser { get; set; }

        public Dashboard(Users user) : this()
        {
            LoggedInUser = user;

            lblWelcome.Text = "Hi, " + LoggedInUser.Name + "!";
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {

        }
    }
}
