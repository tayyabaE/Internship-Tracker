using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR_part
{
    public class ApplicationRecord
    {
        public int ApplicationID;

        public void UpdateStatus(string newStatus)
        {
            using (SqlConnection con = DbCon.GetConnection())
            {
                string q = "UPDATE Applications SET Status=@ST WHERE ApplicationID=@ID";
                SqlCommand cmd = new SqlCommand(q, con);

                cmd.Parameters.AddWithValue("@ST", newStatus);
                cmd.Parameters.AddWithValue("@ID", ApplicationID);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }

}
