
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Revision.Models;
using Revision.Data;

namespace Revision.Repositories
{
    public class StudentQuizRepository
    {
        // Récupérer les quiz publiés
        public List<Quiz> GetPublishedQuizzes()
        {
            List<Quiz> quizzes = new List<Quiz>();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                    SELECT
                        q.QuizId,
                        q.Title,
                        q.SubjectId,
                        q.DurationMinutes,
                        q.Status,
                        q.CreatedAt,
                        s.Name AS SubjectName
                    FROM Quizzes q
                    INNER JOIN Subjects s ON q.SubjectId = s.SubjectId
                    WHERE q.Status = 'Published'
                    ORDER BY q.CreatedAt DESC";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Quiz quiz = new Quiz
                            {
                                QuizId = Convert.ToInt32(reader["QuizId"]),
                                Title = reader["Title"].ToString(),
                                SubjectId = Convert.ToInt32(reader["SubjectId"]),
                                DurationMinutes = Convert.ToInt32(reader["DurationMinutes"]),
                                Status = reader["Status"].ToString(),
                                CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),
                                Subject = new Subject
                                {
                                    SubjectId = Convert.ToInt32(reader["SubjectId"]),
                                    Name = reader["SubjectName"].ToString()
                                }
                            };

                            quizzes.Add(quiz);
                        }
                    }
                }
            }

            return quizzes;
        }

        // Récupérer les questions d'un quiz publié
        public List<StudentQuizQuestion> GetQuestionsByQuiz(int quizId)
        {
            List<StudentQuizQuestion> questions =
                new List<StudentQuizQuestion>();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                    SELECT
                        qu.QuestionId,
                        qu.QuestionText,
                        qu.OptionA,
                        qu.OptionB,
                        qu.OptionC,
                        qu.OptionD
                    FROM QuizQuestions qq
                    INNER JOIN Questions qu
                        ON qq.QuestionId = qu.QuestionId
                    INNER JOIN Quizzes q
                        ON qq.QuizId = q.QuizId
                    WHERE q.QuizId = @QuizId
                      AND q.Status = 'Published'
                      AND qu.SubjectId = q.SubjectId
                    ORDER BY qu.QuestionId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@QuizId", quizId);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            StudentQuizQuestion question =
                                new StudentQuizQuestion
                                {
                                    QuestionId = Convert.ToInt32(reader["QuestionId"]),
                                    QuestionText = reader["QuestionText"].ToString(),
                                    OptionA = reader["OptionA"].ToString(),
                                    OptionB = reader["OptionB"].ToString(),
                                    OptionC = reader["OptionC"].ToString(),
                                    OptionD = reader["OptionD"].ToString()
                                };

                            questions.Add(question);
                        }
                    }
                }
            }

            return questions;
        }
    }
}
