using HR_part;
using System;
using System.Data.Common;
using System.Data.SqlClient;

public class InternshipOffer
{
    public int HR_ID;
    public string Title;
    public string Description;
    public string Location;
    public int Stipend;
    public DateTime Deadline;

    public void Save()
    {
        using (SqlConnection con = DbCon.GetConnection())
        {
            string query = @"INSERT INTO InternshipOffers 
                             (HR_ID, Title, Description, Location, Stipend, Deadline)
                             VALUES (@HR, @T, @D, @L, @S, @DL)";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@HR", HR_ID);
            cmd.Parameters.AddWithValue("@T", Title);
            cmd.Parameters.AddWithValue("@D", Description);
            cmd.Parameters.AddWithValue("@L", Location);
            cmd.Parameters.AddWithValue("@S", Stipend);
            cmd.Parameters.AddWithValue("@DL", Deadline);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
        }
    }
}
