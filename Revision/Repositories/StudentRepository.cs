
using Revision.Data;
using Revision.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Revision.Repositories
{
    public class StudentRepository
    {
        // Get all students
        public List<Student> GetAll()
        {
            List<Student> students = new List<Student>();

            string query = @"
                SELECT s.StudentId, s.UserId, s.ClassName,
                       u.FullName, u.Email, u.PasswordHash, u.Role
                FROM Students s
                INNER JOIN Users u ON s.UserId = u.Id";

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        students.Add(MapStudent(reader));
                    }
                }
            }

            return students;
        }

        // Get student by ID
        public Student GetById(int id)
        {
            string query = @"
                SELECT s.StudentId, s.UserId, s.ClassName,
                       u.FullName, u.Email, u.PasswordHash, u.Role
                FROM Students s
                INNER JOIN Users u ON s.UserId = u.Id
                WHERE s.StudentId = @Id";

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return MapStudent(reader);
                    }
                }
            }

            return null;
        }

        // Add student and associated User
        public void Add(Student student)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string userQuery = @"
                            INSERT INTO Users
                                (FullName, Email, PasswordHash, Role)
                            VALUES
                                (@FullName, @Email, @PasswordHash, @Role);

                            SELECT CAST(SCOPE_IDENTITY() AS INT);";

                        int userId;

                        using (SqlCommand command =
                               new SqlCommand(userQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@FullName", student.FullName);
                            command.Parameters.AddWithValue("@Email", student.Email);
                            command.Parameters.AddWithValue("@PasswordHash", student.PasswordHash);
                            command.Parameters.AddWithValue("@Role", student.Role);

                            userId = (int)command.ExecuteScalar();
                        }

                        string studentQuery = @"
                            INSERT INTO Students (UserId, ClassName)
                            VALUES (@UserId, @ClassName)";

                        using (SqlCommand command =
                               new SqlCommand(studentQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@UserId", userId);
                            command.Parameters.AddWithValue("@ClassName",
                                (object)student.ClassName ?? DBNull.Value);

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

        // Update student and associated User
        public void Update(Student student)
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
                            command.Parameters.AddWithValue("@FullName", student.FullName);
                            command.Parameters.AddWithValue("@Email", student.Email);
                            command.Parameters.AddWithValue("@UserId", student.UserId);

                            command.ExecuteNonQuery();
                        }

                        // Update password only when a new hash is supplied
                        if (!string.IsNullOrWhiteSpace(student.PasswordHash))
                        {
                            string passwordQuery = @"
                                UPDATE Users
                                SET PasswordHash = @PasswordHash
                                WHERE Id = @UserId";

                            using (SqlCommand command =
                                   new SqlCommand(passwordQuery, connection, transaction))
                            {
                                command.Parameters.AddWithValue(
                                    "@PasswordHash", student.PasswordHash);

                                command.Parameters.AddWithValue("@UserId", student.UserId);

                                command.ExecuteNonQuery();
                            }
                        }

                        string studentQuery = @"
                            UPDATE Students
                            SET ClassName = @ClassName
                            WHERE StudentId = @StudentId";

                        using (SqlCommand command =
                               new SqlCommand(studentQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@ClassName",
                                (object)student.ClassName ?? DBNull.Value);

                            command.Parameters.AddWithValue("@StudentId", student.StudentId);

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

        // Delete student and associated User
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
                            FROM Students
                            WHERE StudentId = @Id";

                        int userId;

                        using (SqlCommand command =
                               new SqlCommand(selectQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@Id", id);

                            object result = command.ExecuteScalar();

                            if (result == null)
                                throw new Exception("Student not found.");

                            userId = (int)result;
                        }

                        string deleteStudentQuery = @"
                            DELETE FROM Students
                            WHERE StudentId = @Id";

                        using (SqlCommand command =
                               new SqlCommand(deleteStudentQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@Id", id);
                            command.ExecuteNonQuery();
                        }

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

        public string GetClassNameByUserId(int userId)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
            SELECT ClassName
            FROM Students
            WHERE UserId = @UserId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;

                    connection.Open();

                    object result = command.ExecuteScalar();

                    return result == null || result == DBNull.Value
                        ? "Non définie"
                        : result.ToString();
                }
            }
        }


        // Convert database row into Student object
        private Student MapStudent(SqlDataReader reader)
        {
            int userId = reader.GetInt32(1);

            return new Student
            {
                StudentId = reader.GetInt32(0),
                UserId = userId,
                Id = userId,

                ClassName = reader.IsDBNull(2) ? null : reader.GetString(2),

                // Inherited properties from User
                FullName = reader.GetString(3),
                Email = reader.GetString(4),
                PasswordHash = reader.GetString(5),
                Role = reader.GetString(6)
            };
        }
    }
}
