
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using Revision.Models;

namespace Revision.Repositories
{
    public class QuestionRepository
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["RevisionDB"]
                .ConnectionString;

        // Get all questions belonging to a teacher
        public List<Question> GetAllByTeacher(int teacherUserId)
        {
            List<Question> questions = new List<Question>();

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT q.*, s.Name AS SubjectName
                    FROM Questions q
                    INNER JOIN Subjects s
                        ON q.SubjectId = s.SubjectId
                    INNER JOIN Teachers t
                        ON s.TeacherId = t.TeacherId
                    WHERE t.UserId = @TeacherUserId
                    ORDER BY q.CreatedAt DESC";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@TeacherUserId", SqlDbType.Int
                    ).Value = teacherUserId;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            questions.Add(MapQuestion(reader));
                        }
                    }
                }
            }

            return questions;
        }

        // Get one question, checking teacher ownership
        public Question GetById(int questionId, int teacherUserId)
        {
            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT q.*, s.Name AS SubjectName
                    FROM Questions q
                    INNER JOIN Subjects s
                        ON q.SubjectId = s.SubjectId
                    INNER JOIN Teachers t
                        ON s.TeacherId = t.TeacherId
                    WHERE q.QuestionId = @QuestionId
                      AND t.UserId = @TeacherUserId";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@QuestionId", SqlDbType.Int
                    ).Value = questionId;

                    command.Parameters.Add(
                        "@TeacherUserId", SqlDbType.Int
                    ).Value = teacherUserId;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                            return MapQuestion(reader);
                    }
                }
            }

            return null;
        }

        // Add a question to one of the teacher's subjects
        public int Add(Question question, int teacherUserId)
        {
            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                string query = @"
                    INSERT INTO Questions
                    (
                        SubjectId,
                        QuestionText,
                        OptionA,
                        OptionB,
                        OptionC,
                        OptionD,
                        CorrectAnswer
                    )
                    SELECT
                        s.SubjectId,
                        @QuestionText,
                        @OptionA,
                        @OptionB,
                        @OptionC,
                        @OptionD,
                        @CorrectAnswer
                    FROM Subjects s
                    INNER JOIN Teachers t
                        ON s.TeacherId = t.TeacherId
                    WHERE s.SubjectId = @SubjectId
                      AND t.UserId = @TeacherUserId;

                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    AddQuestionParameters(command, question);

                    command.Parameters.Add(
                        "@TeacherUserId", SqlDbType.Int
                    ).Value = teacherUserId;

                    connection.Open();

                    object result = command.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                    {
                        throw new UnauthorizedAccessException(
                            "You cannot add questions to this subject."
                        );
                    }

                    return Convert.ToInt32(result);
                }
            }
        }

        // Update a question, checking ownership of its current and new subject
        public bool Update(Question question, int teacherUserId)
        {
            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                string query = @"
                    UPDATE q
                    SET
                        q.SubjectId = newSubject.SubjectId,
                        q.QuestionText = @QuestionText,
                        q.OptionA = @OptionA,
                        q.OptionB = @OptionB,
                        q.OptionC = @OptionC,
                        q.OptionD = @OptionD,
                        q.CorrectAnswer = @CorrectAnswer
                    FROM Questions q
                    INNER JOIN Subjects oldSubject
                        ON q.SubjectId = oldSubject.SubjectId
                    INNER JOIN Teachers oldTeacher
                        ON oldSubject.TeacherId = oldTeacher.TeacherId
                    INNER JOIN Subjects newSubject
                        ON newSubject.SubjectId = @SubjectId
                    INNER JOIN Teachers newTeacher
                        ON newSubject.TeacherId = newTeacher.TeacherId
                    WHERE q.QuestionId = @QuestionId
                      AND oldTeacher.UserId = @TeacherUserId
                      AND newTeacher.UserId = @TeacherUserId";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    AddQuestionParameters(command, question);

                    command.Parameters.Add(
                        "@QuestionId", SqlDbType.Int
                    ).Value = question.QuestionId;

                    command.Parameters.Add(
                        "@TeacherUserId", SqlDbType.Int
                    ).Value = teacherUserId;

                    connection.Open();

                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        // Delete a question, checking teacher ownership
        public bool Delete(int questionId, int teacherUserId)
        {
            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                string query = @"
                    DELETE q
                    FROM Questions q
                    INNER JOIN Subjects s
                        ON q.SubjectId = s.SubjectId
                    INNER JOIN Teachers t
                        ON s.TeacherId = t.TeacherId
                    WHERE q.QuestionId = @QuestionId
                      AND t.UserId = @TeacherUserId";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@QuestionId", SqlDbType.Int
                    ).Value = questionId;

                    command.Parameters.Add(
                        "@TeacherUserId", SqlDbType.Int
                    ).Value = teacherUserId;

                    connection.Open();

                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        // Add parameters shared by INSERT and UPDATE
        private void AddQuestionParameters(
            SqlCommand command,
            Question question)
        {
            command.Parameters.Add(
                "@SubjectId", SqlDbType.Int
            ).Value = question.SubjectId;

            command.Parameters.Add(
                "@QuestionText", SqlDbType.NVarChar, 1000
            ).Value = question.QuestionText;

            command.Parameters.Add(
                "@OptionA", SqlDbType.NVarChar, 500
            ).Value = question.OptionA;

            command.Parameters.Add(
                "@OptionB", SqlDbType.NVarChar, 500
            ).Value = question.OptionB;

            command.Parameters.Add(
                "@OptionC", SqlDbType.NVarChar, 500
            ).Value = question.OptionC;

            command.Parameters.Add(
                "@OptionD", SqlDbType.NVarChar, 500
            ).Value = question.OptionD;

            command.Parameters.Add(
                "@CorrectAnswer", SqlDbType.Char, 1
            ).Value = question.CorrectAnswer;
        }

        // Convert database row into Question object
        private Question MapQuestion(SqlDataReader reader)
        {
            return new Question
            {
                QuestionId = Convert.ToInt32(reader["QuestionId"]),
                SubjectId = Convert.ToInt32(reader["SubjectId"]),
                QuestionText = reader["QuestionText"].ToString(),
                OptionA = reader["OptionA"].ToString(),
                OptionB = reader["OptionB"].ToString(),
                OptionC = reader["OptionC"].ToString(),
                OptionD = reader["OptionD"].ToString(),
                CorrectAnswer = reader["CorrectAnswer"].ToString(),
                CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),

                Subject = new Subject
                {
                    SubjectId = Convert.ToInt32(reader["SubjectId"]),
                    Name = reader["SubjectName"].ToString()
                }
            };
        }
    }
}
