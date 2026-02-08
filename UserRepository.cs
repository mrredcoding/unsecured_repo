using System.Data.SqlClient;

namespace Demo
{
    public class UserRepository
    {
        public void GetUser(string username)
        {
            string connectionString =
                "Server=localhost;Database=Users;User Id=sa;Password=Password1!;";

            string query = "SELECT * FROM Users WHERE username = '" + username + "'";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                cmd.ExecuteReader();
            }
        }
    }
}