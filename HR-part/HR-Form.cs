using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HR_part
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            lblWelcome.Text = "Welcome, " + HRSession.CurrentHR_Name;
        }
        
        private void btnCreateOffer(object sender, EventArgs e)
        {
            CreateOfferForm create = new CreateOfferForm();
            create.Show();
            this.Hide();
        }

        private void btnViewApplications(object sender, EventArgs e)
        {
            ViewApplicationForm view = new ViewApplicationForm();
            view.Show();
            this.Hide();
        }

        private void btnLogout(object sender, EventArgs e)
        {
            Login_Form login = new Login_Form();
            login.Show();
            this.Hide();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
