using System;
using System.Windows.Forms;

namespace HR_part
{
    public partial class CreateOfferForm : Form
    {
        public CreateOfferForm()
        {
            InitializeComponent();
        }

        private void ClearFields()
        {
            txtTitle.Text = "";
            txtDescription.Text = "";
            txtLocation.Text = "";
            txtStipend.Text = "";
            dateTimePicker.Value = DateTime.Now;
        }

        
        private void btnsave(object sender, EventArgs e)
        {
            if (txtTitle.Text == "" || txtDescription.Text == "" ||
                txtLocation.Text == "" || txtStipend.Text == "")
            {
                MessageBox.Show("Please fill all fields!");
                return;
            }

            
            int stipend;
            if (!int.TryParse(txtStipend.Text.Trim(), out stipend)) 
            { 
                MessageBox.Show("Please enter a valid number for stipend!"); 
                txtStipend.Focus(); return; 
            }

            InternshipOffer offer = new InternshipOffer();
            offer.HR_ID = HRSession.CurrentHR_ID;
            offer.Title = txtTitle.Text;
            offer.Description = txtDescription.Text;
            offer.Location = txtLocation.Text;
            offer.Stipend = stipend;
            offer.Deadline = dateTimePicker.Value;

            offer.Save();
            MessageBox.Show("Internship Offer Created Successfully!");
            ClearFields();
        }

        private void btnBack(object sender, EventArgs e)
        {
            Form1 home = new Form1();
            home.Show();
            this.Hide();
        }
        private void btnClear(object sender, EventArgs e)
        {
            ClearFields();
        }
    }
}
