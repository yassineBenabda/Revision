
using System.Data.SqlClient;
using Revision.Data;
using Revision.Models;

namespace Revision.Repositories
{
    public class UserRepository
    {
        public User GetByEmail(string email)
        {
            User user = null;

            string query = @"
                SELECT Id, FullName, Email, PasswordHash, Role
                FROM Users
                WHERE Email = @Email";

            using (SqlConnection connection =
                   DatabaseConnection.GetConnection())
            {
                using (SqlCommand command =
                       new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Email", email);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            user = new User
                            {
                                Id = reader.GetInt32(0),
                                FullName = reader.GetString(1),
                                Email = reader.GetString(2),
                                PasswordHash = reader.GetString(3),
                                Role = reader.GetString(4)
                            };
                        }
                    }
                }
            }

            return user;
        }
    }
}
