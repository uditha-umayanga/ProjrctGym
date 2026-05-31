using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace ProjrctGym
{
    class DBConnection
    {
        public SqlConnection getDBConnection()
        {
            // The @ symbol allows us to use backslashes (\) in the server name safely
            string connectionString = @"Data Source=localhost;Initial Catalog=GymCareDB;Integrated Security=True";

            SqlConnection con = new SqlConnection(connectionString);
            return con;
        }
    }
}
