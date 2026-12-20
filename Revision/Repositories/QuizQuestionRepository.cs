
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using Revision.Models;

namespace Revision.Repositories
{
    public class QuizQuestionRepository
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["RevisionDB"]
                .ConnectionString;

        // Get all questions associated with a quiz
        public List<Question> GetQuestionsByQuiz(
            int quizId,
            int teacherUserId)
        {
            List<Question> questions = new List<Question>();

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT q.*, s.Name AS SubjectName
                    FROM QuizQuestions qq
                    INNER JOIN Quizzes quiz
                        ON qq.QuizId = quiz.QuizId
                    INNER JOIN Subjects quizSubject
                        ON quiz.SubjectId = quizSubject.SubjectId
                    INNER JOIN Teachers t
                        ON quizSubject.TeacherId = t.TeacherId
                    INNER JOIN Questions q
                        ON qq.QuestionId = q.QuestionId
                    INNER JOIN Subjects s
                        ON q.SubjectId = s.SubjectId
                    WHERE quiz.QuizId = @QuizId
                      AND t.UserId = @TeacherUserId
                      AND q.SubjectId = quiz.SubjectId
                    ORDER BY q.CreatedAt DESC";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@QuizId", SqlDbType.Int
                    ).Value = quizId;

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

        // Get available questions for a quiz's subject
        public List<Question> GetAvailableQuestions(
            int quizId,
            int teacherUserId)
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
                    INNER JOIN Quizzes quiz
                        ON quiz.SubjectId = s.SubjectId
                    INNER JOIN Teachers t
                        ON s.TeacherId = t.TeacherId
                    WHERE quiz.QuizId = @QuizId
                      AND t.UserId = @TeacherUserId
                      AND NOT EXISTS
                      (
                          SELECT 1
                          FROM QuizQuestions qq
                          WHERE qq.QuizId = quiz.QuizId
                            AND qq.QuestionId = q.QuestionId
                      )
                    ORDER BY q.CreatedAt DESC";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@QuizId", SqlDbType.Int
                    ).Value = quizId;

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

        // Add a question to a quiz
        public bool AddQuestionToQuiz(
            int quizId,
            int questionId,
            int teacherUserId)
        {
            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                string query = @"
                    INSERT INTO QuizQuestions (QuizId, QuestionId)
                    SELECT quiz.QuizId, q.QuestionId
                    FROM Quizzes quiz
                    INNER JOIN Subjects quizSubject
                        ON quiz.SubjectId = quizSubject.SubjectId
                    INNER JOIN Teachers quizTeacher
                        ON quizSubject.TeacherId = quizTeacher.TeacherId
                    INNER JOIN Questions q
                        ON q.QuestionId = @QuestionId
                    INNER JOIN Subjects questionSubject
                        ON q.SubjectId = questionSubject.SubjectId
                    INNER JOIN Teachers questionTeacher
                        ON questionSubject.TeacherId = questionTeacher.TeacherId
                    WHERE quiz.QuizId = @QuizId
                      AND quizTeacher.UserId = @TeacherUserId
                      AND questionTeacher.UserId = @TeacherUserId
                      AND quiz.SubjectId = q.SubjectId
                      AND quiz.Status = 'Draft'
                      AND NOT EXISTS
                      (
                          SELECT 1
                          FROM QuizQuestions existing
                          WHERE existing.QuizId = quiz.QuizId
                            AND existing.QuestionId = q.QuestionId
                      )";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@QuizId", SqlDbType.Int
                    ).Value = quizId;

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

        // Remove a question from a quiz
        public bool RemoveQuestionFromQuiz(
            int quizId,
            int questionId,
            int teacherUserId)
        {
            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                string query = @"
                    DELETE qq
                    FROM QuizQuestions qq
                    INNER JOIN Quizzes quiz
                        ON qq.QuizId = quiz.QuizId
                    INNER JOIN Subjects s
                        ON quiz.SubjectId = s.SubjectId
                    INNER JOIN Teachers t
                        ON s.TeacherId = t.TeacherId
                    WHERE qq.QuizId = @QuizId
                      AND qq.QuestionId = @QuestionId
                      AND t.UserId = @TeacherUserId
                      AND quiz.Status = 'Draft'";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@QuizId", SqlDbType.Int
                    ).Value = quizId;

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

        // Count questions associated with a quiz
        public int CountQuestions(int quizId, int teacherUserId)
        {
            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT COUNT(*)
                    FROM QuizQuestions qq
                    INNER JOIN Quizzes quiz
                        ON qq.QuizId = quiz.QuizId
                    INNER JOIN Subjects s
                        ON quiz.SubjectId = s.SubjectId
                    INNER JOIN Teachers t
                        ON s.TeacherId = t.TeacherId
                    INNER JOIN Questions q
                        ON qq.QuestionId = q.QuestionId
                       AND q.SubjectId = quiz.SubjectId
                    WHERE quiz.QuizId = @QuizId
                      AND t.UserId = @TeacherUserId";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@QuizId", SqlDbType.Int
                    ).Value = quizId;

                    command.Parameters.Add(
                        "@TeacherUserId", SqlDbType.Int
                    ).Value = teacherUserId;

                    connection.Open();

                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        // Map database row to Question object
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
