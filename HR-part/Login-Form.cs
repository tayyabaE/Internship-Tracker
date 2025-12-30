using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HR_part
{
    public partial class Login_Form : Form
    {
        public Login_Form()
        {
            InitializeComponent();
        }

        private void btnLogin(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string pass = txtPass.Text.Trim();

            if (email == "" || pass == "")
            {
                MessageBox.Show("Please enter all fields!");
                return;
            }

            using (SqlConnection con = DbCon.GetConnection())
            {
                string query = "SELECT HR_ID, Name FROM HR WHERE Email=@E AND Password=@P";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@E", email);
                cmd.Parameters.AddWithValue("@P", pass);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    int hrID = dr.GetInt32(0);
                    string hrName = dr.GetString(1);

                    MessageBox.Show("Login Successful! Welcome " + hrName);

                    HRSession.CurrentHR_ID = hrID;
                    HRSession.CurrentHR_Name = dr.GetString(1);

                    Form1 hrForm = new Form1();
                    hrForm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid email or password!");
                }

                con.Close();
            }
        }

    }
}
