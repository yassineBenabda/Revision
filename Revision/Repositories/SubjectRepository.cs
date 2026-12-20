
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Revision.Data;
using Revision.Models;

namespace Revision.Repositories
{
    public class SubjectRepository
    {
        // GET ALL SUBJECTS
        public List<Subject> GetAll()
        {
            List<Subject> subjects = new List<Subject>();

            string query = @"
                SELECT
                    s.SubjectId,
                    s.Name,
                    s.Description,
                    s.TeacherId,
                    t.Speciality,
                    u.FullName
                FROM Subjects s
                INNER JOIN Teachers t
                    ON s.TeacherId = t.TeacherId
                INNER JOIN Users u
                    ON t.UserId = u.Id
                ORDER BY s.Name";

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        subjects.Add(MapSubject(reader));
                    }
                }
            }

            return subjects;
        }

        // GET SUBJECT BY ID
        public Subject GetById(int id)
        {
            string query = @"
                SELECT
                    s.SubjectId,
                    s.Name,
                    s.Description,
                    s.TeacherId,
                    t.Speciality,
                    u.FullName
                FROM Subjects s
                INNER JOIN Teachers t
                    ON s.TeacherId = t.TeacherId
                INNER JOIN Users u
                    ON t.UserId = u.Id
                WHERE s.SubjectId = @Id";

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return MapSubject(reader);
                    }
                }
            }

            return null;
        }

        // CHECK SUBJECT NAME
        public bool ExistsByName(string name, int excludeId = 0)
        {
            string query = @"
                SELECT COUNT(*)
                FROM Subjects
                WHERE LOWER(Name) = LOWER(@Name)
                AND SubjectId <> @ExcludeId";

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = name;
                command.Parameters.Add("@ExcludeId", SqlDbType.Int).Value = excludeId;

                connection.Open();

                return (int)command.ExecuteScalar() > 0;
            }
        }

        // ADD SUBJECT
        public void Add(Subject subject)
        {
            string query = @"
                INSERT INTO Subjects (Name, Description, TeacherId)
                VALUES (@Name, @Description, @TeacherId)";

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value =
                    subject.Name;

                command.Parameters.Add("@Description", SqlDbType.NVarChar, 500).Value =
                    (object)subject.Description ?? DBNull.Value;

                command.Parameters.Add("@TeacherId", SqlDbType.Int).Value =
                    subject.TeacherId;

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        // UPDATE SUBJECT
        public void Update(Subject subject)
        {
            string query = @"
                UPDATE Subjects
                SET
                    Name = @Name,
                    Description = @Description,
                    TeacherId = @TeacherId
                WHERE SubjectId = @SubjectId";

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@SubjectId", SqlDbType.Int).Value =
                    subject.SubjectId;

                command.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value =
                    subject.Name;

                command.Parameters.Add("@Description", SqlDbType.NVarChar, 500).Value =
                    (object)subject.Description ?? DBNull.Value;

                command.Parameters.Add("@TeacherId", SqlDbType.Int).Value =
                    subject.TeacherId;

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        // DELETE SUBJECT
        public void Delete(int id)
        {
            string query = @"
                DELETE FROM Subjects
                WHERE SubjectId = @Id";

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        // MAP SQL DATA TO SUBJECT OBJECT
        private Subject MapSubject(SqlDataReader reader)
        {
            int teacherId = reader.GetInt32(3);

            return new Subject
            {
                SubjectId = reader.GetInt32(0),
                Name = reader.GetString(1),
                Description = reader.IsDBNull(2)
                    ? null
                    : reader.GetString(2),
                TeacherId = teacherId,

                Teacher = new Teacher
                {
                    TeacherId = teacherId,
                    UserId = teacherId, // See note below
                    Speciality = reader.IsDBNull(4)
                        ? null
                        : reader.GetString(4),
                    FullName = reader.GetString(5)
                }
            };
        }

        // GET SUBJECTS ASSIGNED TO A TEACHER
        public List<Subject> GetByTeacherUserId(int userId)
        {
            List<Subject> subjects = new List<Subject>();

            string query = @"
        SELECT
            s.SubjectId,
            s.Name,
            s.Description,
            s.TeacherId,
            t.UserId,
            t.Speciality,
            u.FullName
        FROM Subjects s
        INNER JOIN Teachers t
            ON s.TeacherId = t.TeacherId
        INNER JOIN Users u
            ON t.UserId = u.Id
        WHERE t.UserId = @UserId
        ORDER BY s.Name";

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int teacherId = reader.GetInt32(3);
                        int teacherUserId = reader.GetInt32(4);

                        subjects.Add(new Subject
                        {
                            SubjectId = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Description = reader.IsDBNull(2)
                                ? null
                                : reader.GetString(2),
                            TeacherId = teacherId,

                            Teacher = new Teacher
                            {
                                TeacherId = teacherId,
                                UserId = teacherUserId,
                                Speciality = reader.IsDBNull(5)
                                    ? null
                                    : reader.GetString(5),
                                FullName = reader.GetString(6)
                            }
                        });
                    }
                }
            }

            return subjects;
        }
    }
}
