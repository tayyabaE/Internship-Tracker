using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.Odbc;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HR_part
{
    public partial class ViewApplicationForm : Form
    {
        public ViewApplicationForm()
        {
            InitializeComponent();
        }
        private void ViewApplicationsForm_Load(object sender, EventArgs e)
        {
            LoadApplications();
        }

        private void LoadApplications()
        {
            using (SqlConnection con = DbCon.GetConnection())
            {
                string query = @"SELECT ApplicationID, StudentID, OfferID, ResumePath, Status
                         FROM Applications
                         WHERE OfferID IN (
                                SELECT OfferID FROM InternshipOffers
                                WHERE HR_ID = @HR
                         )";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@HR", HRSession.CurrentHR_ID);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvApplications.DataSource = dt;
            }
        }

        private void btnAccept(object sender, EventArgs e)
        {
            if (dgvApplications.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an application!");
                return;
            }

            int appID = Convert.ToInt32(dgvApplications.SelectedRows[0].Cells["ApplicationID"].Value);

            using (SqlConnection con = DbCon.GetConnection())
            {
                string query = "UPDATE Applications SET Status='Accepted' WHERE ApplicationID=@ID";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@ID", appID);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Application Accepted!");
            LoadApplications();
        }

        private void btnReject(object sender, EventArgs e)
        {
            if (dgvApplications.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an application!");
                return;
            }

            int appID = Convert.ToInt32(dgvApplications.SelectedRows[0].Cells["ApplicationID"].Value);

            using (SqlConnection con = DbCon.GetConnection())
            {
                string query = "UPDATE Applications SET Status='Rejected' WHERE ApplicationID=@ID";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@ID", appID);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Application Rejected!");
            LoadApplications();
        }

        private void btnBack(object sender, EventArgs e)
        {
            Form1 home = new Form1();
            home.Show();
            this.Hide();
        }
    }
}
