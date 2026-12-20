
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Revision.Data;
using Revision.Models;

namespace Revision.Repositories
{
    public class FlashcardRepository
    {
        // =========================================
        // GET FLASHCARDS BY TEACHER
        // =========================================
        public List<Flashcard> GetByTeacher(int teacherUserId)
        {
            List<Flashcard> flashcards = new List<Flashcard>();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                    SELECT
                        f.FlashcardId,
                        f.Front,
                        f.Back,
                        f.SubjectId,
                        f.CreatedAt,
                        s.Name AS SubjectName
                    FROM Flashcards f
                    INNER JOIN Subjects s
                        ON f.SubjectId = s.SubjectId
                    INNER JOIN Teachers t
                        ON s.TeacherId = t.TeacherId
                    WHERE t.UserId = @UserId
                    ORDER BY s.Name, f.CreatedAt DESC";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@UserId", SqlDbType.Int)
                        .Value = teacherUserId;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Flashcard flashcard = new Flashcard
                            {
                                FlashcardId = Convert.ToInt32(reader["FlashcardId"]),
                                Front = reader["Front"].ToString(),
                                Back = reader["Back"].ToString(),
                                SubjectId = Convert.ToInt32(reader["SubjectId"]),
                                CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),
                                Subject = new Subject
                                {
                                    SubjectId = Convert.ToInt32(reader["SubjectId"]),
                                    Name = reader["SubjectName"].ToString()
                                }
                            };

                            flashcards.Add(flashcard);
                        }
                    }
                }
            }

            return flashcards;
        }

        // =========================================
        // GET FLASHCARDS BY SUBJECT (STUDENT)
        // =========================================
        public List<Flashcard> GetBySubject(int subjectId)
        {
            List<Flashcard> flashcards = new List<Flashcard>();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                    SELECT
                        f.FlashcardId,
                        f.Front,
                        f.Back,
                        f.SubjectId,
                        f.CreatedAt,
                        s.Name AS SubjectName
                    FROM Flashcards f
                    INNER JOIN Subjects s
                        ON f.SubjectId = s.SubjectId
                    WHERE f.SubjectId = @SubjectId
                    ORDER BY f.FlashcardId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@SubjectId", SqlDbType.Int)
                        .Value = subjectId;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Flashcard flashcard = new Flashcard
                            {
                                FlashcardId = Convert.ToInt32(reader["FlashcardId"]),
                                Front = reader["Front"].ToString(),
                                Back = reader["Back"].ToString(),
                                SubjectId = Convert.ToInt32(reader["SubjectId"]),
                                CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),
                                Subject = new Subject
                                {
                                    SubjectId = Convert.ToInt32(reader["SubjectId"]),
                                    Name = reader["SubjectName"].ToString()
                                }
                            };

                            flashcards.Add(flashcard);
                        }
                    }
                }
            }

            return flashcards;
        }

        // =========================================
        // ADD FLASHCARD
        // =========================================
        public void Add(Flashcard flashcard, int teacherUserId)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                    INSERT INTO Flashcards (Front, Back, SubjectId)
                    SELECT @Front, @Back, s.SubjectId
                    FROM Subjects s
                    INNER JOIN Teachers t
                        ON s.TeacherId = t.TeacherId
                    WHERE s.SubjectId = @SubjectId
                      AND t.UserId = @UserId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@Front", SqlDbType.NVarChar, 500)
                        .Value = flashcard.Front;

                    command.Parameters.Add("@Back", SqlDbType.NVarChar, 1000)
                        .Value = flashcard.Back;

                    command.Parameters.Add("@SubjectId", SqlDbType.Int)
                        .Value = flashcard.SubjectId;

                    command.Parameters.Add("@UserId", SqlDbType.Int)
                        .Value = teacherUserId;

                    connection.Open();

                    int rows = command.ExecuteNonQuery();

                    if (rows == 0)
                    {
                        throw new Exception(
                            "Vous ne pouvez pas ajouter une flashcard à cette matière.");
                    }
                }
            }
        }

        // =========================================
        // UPDATE FLASHCARD
        // =========================================
        public void Update(Flashcard flashcard, int teacherUserId)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                    UPDATE f
                    SET
                        f.Front = @Front,
                        f.Back = @Back,
                        f.SubjectId = @SubjectId
                    FROM Flashcards f
                    INNER JOIN Subjects s
                        ON f.SubjectId = s.SubjectId
                    INNER JOIN Teachers t
                        ON s.TeacherId = t.TeacherId
                    WHERE f.FlashcardId = @FlashcardId
                      AND t.UserId = @UserId
                      AND EXISTS
                      (
                          SELECT 1
                          FROM Subjects s2
                          INNER JOIN Teachers t2
                              ON s2.TeacherId = t2.TeacherId
                          WHERE s2.SubjectId = @SubjectId
                            AND t2.UserId = @UserId
                      )";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@Front", SqlDbType.NVarChar, 500)
                        .Value = flashcard.Front;

                    command.Parameters.Add("@Back", SqlDbType.NVarChar, 1000)
                        .Value = flashcard.Back;

                    command.Parameters.Add("@SubjectId", SqlDbType.Int)
                        .Value = flashcard.SubjectId;

                    command.Parameters.Add("@FlashcardId", SqlDbType.Int)
                        .Value = flashcard.FlashcardId;

                    command.Parameters.Add("@UserId", SqlDbType.Int)
                        .Value = teacherUserId;

                    connection.Open();

                    int rows = command.ExecuteNonQuery();

                    if (rows == 0)
                    {
                        throw new Exception(
                            "Flashcard introuvable ou vous n'avez pas le droit de la modifier.");
                    }
                }
            }
        }

        // =========================================
        // DELETE FLASHCARD
        // =========================================
        public void Delete(int flashcardId, int teacherUserId)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                    DELETE f
                    FROM Flashcards f
                    INNER JOIN Subjects s
                        ON f.SubjectId = s.SubjectId
                    INNER JOIN Teachers t
                        ON s.TeacherId = t.TeacherId
                    WHERE f.FlashcardId = @FlashcardId
                      AND t.UserId = @UserId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@FlashcardId", SqlDbType.Int)
                        .Value = flashcardId;

                    command.Parameters.Add("@UserId", SqlDbType.Int)
                        .Value = teacherUserId;

                    connection.Open();

                    int rows = command.ExecuteNonQuery();

                    if (rows == 0)
                    {
                        throw new Exception(
                            "Flashcard introuvable ou vous n'avez pas le droit de la supprimer.");
                    }
                }
            }
        }

        public List<Subject> GetSubjectsByTeacher(int teacherUserId)
        {
            List<Subject> subjects = new List<Subject>();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
            SELECT s.SubjectId, s.Name
            FROM Subjects s
            INNER JOIN Teachers t ON s.TeacherId = t.TeacherId
            WHERE t.UserId = @UserId
            ORDER BY s.Name";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@UserId", SqlDbType.Int).Value = teacherUserId;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            subjects.Add(new Subject
                            {
                                SubjectId = Convert.ToInt32(reader["SubjectId"]),
                                Name = reader["Name"].ToString()
                            });
                        }
                    }
                }
            }

            return subjects;
        }

        public List<Subject> GetAllSubjects()
        {
            List<Subject> subjects = new List<Subject>();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
            SELECT SubjectId, Name
            FROM Subjects
            ORDER BY Name";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            subjects.Add(new Subject
                            {
                                SubjectId = Convert.ToInt32(reader["SubjectId"]),
                                Name = reader["Name"].ToString()
                            });
                        }
                    }
                }
            }

            return subjects;
        }
    }
}
