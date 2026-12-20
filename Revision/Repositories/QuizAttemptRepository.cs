
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Revision.Data;
using Revision.Models;

namespace Revision.Repositories
{
    public class QuizAttemptRepository
    {
        // Démarrer une tentative de quiz
        public QuizAttempt StartAttempt(int studentUserId, int quizId)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT
                        s.StudentId,
                        q.QuizId,
                        COUNT(qq.QuestionId) AS TotalQuestions
                    FROM Students s
                    CROSS JOIN Quizzes q
                    INNER JOIN QuizQuestions qq ON q.QuizId = qq.QuizId
                    INNER JOIN Questions qu ON qq.QuestionId = qu.QuestionId
                    WHERE s.UserId = @UserId
                      AND q.QuizId = @QuizId
                      AND q.Status = 'Published'
                      AND qu.SubjectId = q.SubjectId
                    GROUP BY s.StudentId, q.QuizId";

                int studentId;
                int totalQuestions;

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserId", studentUserId);
                    command.Parameters.AddWithValue("@QuizId", quizId);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                            throw new Exception(
                                "Quiz introuvable ou étudiant non autorisé.");

                        studentId = Convert.ToInt32(reader["StudentId"]);
                        totalQuestions = Convert.ToInt32(reader["TotalQuestions"]);
                    }
                }

                if (totalQuestions == 0)
                    throw new Exception("Ce quiz ne contient aucune question.");

                string insertQuery = @"
                    INSERT INTO QuizAttempts
                    (StudentId, QuizId, Score, TotalQuestions, Status)
                    OUTPUT INSERTED.AttemptId, INSERTED.StartedAt
                    VALUES
                    (@StudentId, @QuizId, 0, @TotalQuestions, 'InProgress')";

                using (SqlCommand command =
                    new SqlCommand(insertQuery, connection))
                {
                    command.Parameters.AddWithValue("@StudentId", studentId);
                    command.Parameters.AddWithValue("@QuizId", quizId);
                    command.Parameters.AddWithValue(
                        "@TotalQuestions", totalQuestions);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        reader.Read();

                        return new QuizAttempt
                        {
                            AttemptId = Convert.ToInt32(reader["AttemptId"]),
                            StudentId = studentId,
                            QuizId = quizId,
                            Score = 0,
                            TotalQuestions = totalQuestions,
                            StartedAt = Convert.ToDateTime(reader["StartedAt"]),
                            Status = QuizAttempt.InProgress
                        };
                    }
                }
            }
        }

        // Soumettre les réponses et calculer la note
        public QuizAttempt SubmitAttempt(
            int studentUserId,
            int attemptId,
            Dictionary<int, string> answers)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (SqlTransaction transaction =
                    connection.BeginTransaction())
                {
                    try
                    {
                        int studentId;
                        int quizId;
                        int totalQuestions;
                        string status;

                        // Vérifier que la tentative appartient à l'étudiant
                        string attemptQuery = @"
                            SELECT
                                a.StudentId,
                                a.QuizId,
                                a.TotalQuestions,
                                a.Status
                            FROM QuizAttempts a
                            INNER JOIN Students s
                                ON a.StudentId = s.StudentId
                            WHERE a.AttemptId = @AttemptId
                              AND s.UserId = @UserId";

                        using (SqlCommand command =
                            new SqlCommand(attemptQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@AttemptId", attemptId);
                            command.Parameters.AddWithValue("@UserId", studentUserId);

                            using (SqlDataReader reader = command.ExecuteReader())
                            {
                                if (!reader.Read())
                                    throw new Exception("Tentative introuvable.");

                                studentId = Convert.ToInt32(reader["StudentId"]);
                                quizId = Convert.ToInt32(reader["QuizId"]);
                                totalQuestions = Convert.ToInt32(reader["TotalQuestions"]);
                                status = reader["Status"].ToString();
                            }
                        }

                        if (status != QuizAttempt.InProgress)
                            throw new Exception("Cette tentative est déjà terminée.");

                        // Récupérer les bonnes réponses depuis la base
                        List<KeyValuePair<int, string>> questions =
                            new List<KeyValuePair<int, string>>();

                        string questionsQuery = @"
                            SELECT qu.QuestionId, qu.CorrectAnswer
                            FROM QuizQuestions qq
                            INNER JOIN Questions qu
                                ON qq.QuestionId = qu.QuestionId
                            INNER JOIN Quizzes q
                                ON qq.QuizId = q.QuizId
                            WHERE qq.QuizId = @QuizId
                              AND q.Status = 'Published'
                              AND qu.SubjectId = q.SubjectId";

                        using (SqlCommand command =
                            new SqlCommand(questionsQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@QuizId", quizId);

                            using (SqlDataReader reader = command.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    questions.Add(
                                        new KeyValuePair<int, string>(
                                            Convert.ToInt32(reader["QuestionId"]),
                                            reader["CorrectAnswer"].ToString()
                                        )
                                    );
                                }
                            }
                        }

                        if (questions.Count != totalQuestions || totalQuestions == 0)
                            throw new Exception(
                                "Le contenu du quiz a changé. Impossible de soumettre.");

                        int correctAnswers = 0;

                        // Enregistrer chaque réponse
                        foreach (KeyValuePair<int, string> question in questions)
                        {
                            string selectedAnswer = null;

                            if (answers != null &&
                                answers.ContainsKey(question.Key))
                            {
                                selectedAnswer = answers[question.Key];

                                if (selectedAnswer != null)
                                {
                                    selectedAnswer = selectedAnswer.ToUpper();

                                    if (selectedAnswer != "A" &&
                                        selectedAnswer != "B" &&
                                        selectedAnswer != "C" &&
                                        selectedAnswer != "D")
                                    {
                                        throw new Exception(
                                            "Une réponse sélectionnée est invalide.");
                                    }
                                }
                            }

                            bool isCorrect =
                                selectedAnswer != null &&
                                selectedAnswer == question.Value;

                            if (isCorrect)
                                correctAnswers++;

                            string insertAnswerQuery = @"
                                INSERT INTO StudentAnswers
                                (AttemptId, QuestionId, SelectedAnswer, IsCorrect)
                                VALUES
                                (@AttemptId, @QuestionId, @SelectedAnswer, @IsCorrect)";

                            using (SqlCommand command =
                                new SqlCommand(insertAnswerQuery, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@AttemptId", attemptId);
                                command.Parameters.AddWithValue(
                                    "@QuestionId", question.Key);

                                SqlParameter answerParameter =
                                    command.Parameters.Add(
                                        "@SelectedAnswer", SqlDbType.Char, 1);

                                answerParameter.Value = selectedAnswer == null
                                    ? (object)DBNull.Value
                                    : selectedAnswer;

                                command.Parameters.AddWithValue(
                                    "@IsCorrect", isCorrect);

                                command.ExecuteNonQuery();
                            }
                        }

                        // Calculer une note sur 100
                        decimal score = Math.Round(
                            (decimal)correctAnswers / totalQuestions * 100,
                            2);

                        // Terminer la tentative
                        string updateQuery = @"
                            UPDATE QuizAttempts
                            SET Score = @Score,
                                Status = 'Submitted',
                                SubmittedAt = GETDATE()
                            WHERE AttemptId = @AttemptId";

                        using (SqlCommand command =
                            new SqlCommand(updateQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@Score", score);
                            command.Parameters.AddWithValue("@AttemptId", attemptId);

                            command.ExecuteNonQuery();
                        }

                        transaction.Commit();

                        return new QuizAttempt
                        {
                            AttemptId = attemptId,
                            StudentId = studentId,
                            QuizId = quizId,
                            Score = score,
                            TotalQuestions = totalQuestions,
                            Status = QuizAttempt.Submitted,
                            SubmittedAt = DateTime.Now
                        };
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }


        public List<QuizAttempt> GetMyResults(int studentUserId)
        {
            List<QuizAttempt> results = new List<QuizAttempt>();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
            SELECT
                a.AttemptId,
                a.StudentId,
                a.QuizId,
                a.Score,
                a.TotalQuestions,
                a.StartedAt,
                a.SubmittedAt,
                a.Status,
                q.Title AS QuizTitle,
                s.Name AS SubjectName
            FROM QuizAttempts a
            INNER JOIN Students st
                ON a.StudentId = st.StudentId
            INNER JOIN Quizzes q
                ON a.QuizId = q.QuizId
            INNER JOIN Subjects s
                ON q.SubjectId = s.SubjectId
            WHERE st.UserId = @UserId
            ORDER BY a.StartedAt DESC";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserId", studentUserId);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            QuizAttempt attempt = new QuizAttempt
                            {
                                AttemptId = Convert.ToInt32(reader["AttemptId"]),
                                StudentId = Convert.ToInt32(reader["StudentId"]),
                                QuizId = Convert.ToInt32(reader["QuizId"]),
                                Score = Convert.ToDecimal(reader["Score"]),
                                TotalQuestions = Convert.ToInt32(reader["TotalQuestions"]),
                                StartedAt = Convert.ToDateTime(reader["StartedAt"]),
                                SubmittedAt = reader["SubmittedAt"] == DBNull.Value
                                    ? (DateTime?)null
                                    : Convert.ToDateTime(reader["SubmittedAt"]),
                                Status = reader["Status"].ToString(),

                                Quiz = new Quiz
                                {
                                    QuizId = Convert.ToInt32(reader["QuizId"]),
                                    Title = reader["QuizTitle"].ToString(),
                                    Subject = new Subject
                                    {
                                        Name = reader["SubjectName"].ToString()
                                    }
                                }
                            };

                            results.Add(attempt);
                        }
                    }
                }
            }

            return results;
        }

    }
}
