using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HR_part
{
    public class DbCon
    {
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(
                @"Data Source=DESKTOP-R3502UG\SQLEXPRESS;Initial Catalog=InternshipDB;Integrated Security=True;TrustServerCertificate=True");
        }
    }
}
