
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Revision.Data;
using Revision.Models;

namespace Revision.Repositories
{
    public class TeacherRepository
    {
        // Get all teachers
        public List<Teacher> GetAll()
        {
            List<Teacher> teachers = new List<Teacher>();

            string query = @"
                SELECT t.TeacherId, t.UserId, t.Speciality,
                       u.FullName, u.Email, u.PasswordHash, u.Role
                FROM Teachers t
                INNER JOIN Users u ON t.UserId = u.Id";

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        teachers.Add(MapTeacher(reader));
                    }
                }
            }

            return teachers;
        }

        // Get teacher by ID
        public Teacher GetById(int id)
        {
            string query = @"
                SELECT t.TeacherId, t.UserId, t.Speciality,
                       u.FullName, u.Email, u.PasswordHash, u.Role
                FROM Teachers t
                INNER JOIN Users u ON t.UserId = u.Id
                WHERE t.TeacherId = @Id";

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return MapTeacher(reader);
                    }
                }
            }

            return null;
        }

        // Add teacher and associated User
        public void Add(Teacher teacher)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string userQuery = @"
                            INSERT INTO Users (FullName, Email, PasswordHash, Role)
                            VALUES (@FullName, @Email, @PasswordHash, @Role);

                            SELECT CAST(SCOPE_IDENTITY() AS INT);";

                        int userId;

                        using (SqlCommand command =
                               new SqlCommand(userQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@FullName", teacher.FullName);
                            command.Parameters.AddWithValue("@Email", teacher.Email);
                            command.Parameters.AddWithValue("@PasswordHash", teacher.PasswordHash);
                            command.Parameters.AddWithValue("@Role", teacher.Role);

                            userId = (int)command.ExecuteScalar();
                        }

                        string teacherQuery = @"
                            INSERT INTO Teachers (UserId, Speciality)
                            VALUES (@UserId, @Speciality)";

                        using (SqlCommand command =
                               new SqlCommand(teacherQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@UserId", userId);
                            command.Parameters.AddWithValue("@Speciality",
                                (object)teacher.Speciality ?? DBNull.Value);

                            command.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        // Update teacher and associated User
        public void Update(Teacher teacher)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string userQuery = @"
                            UPDATE Users
                            SET FullName = @FullName,
                                Email = @Email
                            WHERE Id = @UserId";

                        using (SqlCommand command =
                               new SqlCommand(userQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@FullName", teacher.FullName);
                            command.Parameters.AddWithValue("@Email", teacher.Email);
                            command.Parameters.AddWithValue("@UserId", teacher.UserId);

                            command.ExecuteNonQuery();
                        }

                        // Update password only if a new hash is supplied
                        if (!string.IsNullOrWhiteSpace(teacher.PasswordHash))
                        {
                            string passwordQuery = @"
                                UPDATE Users
                                SET PasswordHash = @PasswordHash
                                WHERE Id = @UserId";

                            using (SqlCommand command =
                                   new SqlCommand(passwordQuery, connection, transaction))
                            {
                                command.Parameters.AddWithValue(
                                    "@PasswordHash", teacher.PasswordHash);

                                command.Parameters.AddWithValue("@UserId", teacher.UserId);

                                command.ExecuteNonQuery();
                            }
                        }

                        string teacherQuery = @"
                            UPDATE Teachers
                            SET Speciality = @Speciality
                            WHERE TeacherId = @TeacherId";

                        using (SqlCommand command =
                               new SqlCommand(teacherQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@Speciality",
                                (object)teacher.Speciality ?? DBNull.Value);

                            command.Parameters.AddWithValue("@TeacherId", teacher.TeacherId);

                            command.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        // Delete teacher and associated User
        public void Delete(int id)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string selectQuery = @"
                            SELECT UserId
                            FROM Teachers
                            WHERE TeacherId = @Id";

                        int userId;

                        using (SqlCommand command =
                               new SqlCommand(selectQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@Id", id);

                            object result = command.ExecuteScalar();

                            if (result == null)
                                throw new Exception("Teacher not found.");

                            userId = (int)result;
                        }

                        // Check whether the teacher has assigned subjects
                        string checkSubjectsQuery = @"
                            SELECT COUNT(*)
                            FROM Subjects
                            WHERE TeacherId = @Id";

                        using (SqlCommand command =
                               new SqlCommand(checkSubjectsQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@Id", id);

                            int subjectCount = (int)command.ExecuteScalar();

                            if (subjectCount > 0)
                            {
                                throw new InvalidOperationException(
                                    "Cannot delete this teacher because they are assigned " +
                                    "to one or more subjects. Reassign or delete those " +
                                    "subjects first.");
                            }
                        }

                        // Delete teacher
                        string deleteTeacherQuery = @"
                            DELETE FROM Teachers
                            WHERE TeacherId = @Id";

                        using (SqlCommand command =
                               new SqlCommand(deleteTeacherQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@Id", id);
                            command.ExecuteNonQuery();
                        }

                        // Delete associated User
                        string deleteUserQuery = @"
                            DELETE FROM Users
                            WHERE Id = @UserId";

                        using (SqlCommand command =
                               new SqlCommand(deleteUserQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@UserId", userId);
                            command.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        // Convert database row into Teacher object
        private Teacher MapTeacher(SqlDataReader reader)
        {
            int userId = reader.GetInt32(1);

            return new Teacher
            {
                TeacherId = reader.GetInt32(0),
                UserId = userId,
                Id = userId,

                Speciality = reader.IsDBNull(2) ? null : reader.GetString(2),

                // Inherited properties from User
                FullName = reader.GetString(3),
                Email = reader.GetString(4),
                PasswordHash = reader.GetString(5),
                Role = reader.GetString(6)
            };
        }
    }
}
