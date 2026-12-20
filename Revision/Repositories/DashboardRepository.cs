
using System.Data.SqlClient;
using Revision.Data;
using Revision.Models;

namespace Revision.Repositories
{
    public class DashboardRepository
    {
        public DashboardStatistics GetStatistics()
        {
            DashboardStatistics statistics =
                new DashboardStatistics();

            string query = @"
                SELECT
                    (SELECT COUNT(*) FROM Students) AS TotalStudents,
                    (SELECT COUNT(*) FROM Teachers) AS TotalTeachers,
                    (SELECT COUNT(*) FROM Subjects) AS TotalSubjects";

            using (SqlConnection connection =
                   DatabaseConnection.GetConnection())
            using (SqlCommand command =
                   new SqlCommand(query, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        statistics.TotalStudents = reader.GetInt32(0);
                        statistics.TotalTeachers = reader.GetInt32(1);
                        statistics.TotalSubjects = reader.GetInt32(2);
                    }
                }
            }

            return statistics;
        }
    }
}
