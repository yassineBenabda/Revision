
using System.Configuration;
using System.Data.SqlClient;

namespace Revision.Data
{
    public class DatabaseConnection
    {
        private static readonly string connectionString =
            ConfigurationManager
                .ConnectionStrings["RevisionDB"]
                .ConnectionString;

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
