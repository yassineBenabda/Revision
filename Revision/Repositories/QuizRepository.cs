
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Revision.Models;

namespace Revision.Repositories
{
    public class QuizRepository
    {
        private readonly string connectionString =
            System.Configuration.ConfigurationManager
                .ConnectionStrings["RevisionDB"].ConnectionString;

        // Get all quizzes belonging to a teacher
        public List<Quiz> GetAllByTeacher(int teacherUserId)
        {
            List<Quiz> quizzes = new List<Quiz>();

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
                INNER JOIN Teachers t ON s.TeacherId = t.TeacherId
                WHERE t.UserId = @TeacherUserId
                ORDER BY q.CreatedAt DESC;";

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@TeacherUserId", SqlDbType.Int).Value =
                    teacherUserId;

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        quizzes.Add(MapQuiz(reader));
                    }
                }
            }

            return quizzes;
        }

        // Get one quiz, only if it belongs to the teacher
        public Quiz GetById(int quizId, int teacherUserId)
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
                INNER JOIN Teachers t ON s.TeacherId = t.TeacherId
                WHERE q.QuizId = @QuizId
                  AND t.UserId = @TeacherUserId;";

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@QuizId", SqlDbType.Int).Value = quizId;
                command.Parameters.Add("@TeacherUserId", SqlDbType.Int).Value =
                    teacherUserId;

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                        return MapQuiz(reader);
                }
            }

            return null;
        }

        // Create a quiz for one of the teacher's subjects
        public int Add(Quiz quiz, int teacherUserId)
        {
            string query = @"
                INSERT INTO Quizzes
                    (Title, SubjectId, DurationMinutes, Status)
                SELECT
                    @Title, s.SubjectId, @DurationMinutes, @Status
                FROM Subjects s
                INNER JOIN Teachers t ON s.TeacherId = t.TeacherId
                WHERE s.SubjectId = @SubjectId
                  AND t.UserId = @TeacherUserId;

                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                AddQuizParameters(command, quiz);

                command.Parameters.Add("@TeacherUserId", SqlDbType.Int).Value =
                    teacherUserId;

                connection.Open();

                object result = command.ExecuteScalar();

                if (result == null || result == DBNull.Value)
                {
                    throw new UnauthorizedAccessException(
                        "You cannot create a quiz for this subject.");
                }

                return Convert.ToInt32(result);
            }
        }

        // Update a draft quiz
        public bool Update(Quiz quiz, int teacherUserId)
        {
            string query = @"
                UPDATE q
                SET
                    q.Title = @Title,
                    q.SubjectId = s.SubjectId,
                    q.DurationMinutes = @DurationMinutes
                FROM Quizzes q
                INNER JOIN Subjects oldSubject
                    ON q.SubjectId = oldSubject.SubjectId
                INNER JOIN Teachers oldTeacher
                    ON oldSubject.TeacherId = oldTeacher.TeacherId
                INNER JOIN Subjects s
                    ON s.SubjectId = @SubjectId
                INNER JOIN Teachers newTeacher
                    ON s.TeacherId = newTeacher.TeacherId
                WHERE q.QuizId = @QuizId
                  AND q.Status = 'Draft'
                  AND oldTeacher.UserId = @TeacherUserId
                  AND newTeacher.UserId = @TeacherUserId;";

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@QuizId", SqlDbType.Int).Value =
                    quiz.QuizId;

                command.Parameters.Add("@Title", SqlDbType.NVarChar, 150).Value =
                    quiz.Title;

                command.Parameters.Add("@SubjectId", SqlDbType.Int).Value =
                    quiz.SubjectId;

                command.Parameters.Add("@DurationMinutes", SqlDbType.Int).Value =
                    quiz.DurationMinutes;

                command.Parameters.Add("@TeacherUserId", SqlDbType.Int).Value =
                    teacherUserId;

                connection.Open();

                return command.ExecuteNonQuery() > 0;
            }
        }

        // Delete a draft quiz
        public bool Delete(int quizId, int teacherUserId)
        {
            string query = @"
                DELETE q
                FROM Quizzes q
                INNER JOIN Subjects s ON q.SubjectId = s.SubjectId
                INNER JOIN Teachers t ON s.TeacherId = t.TeacherId
                WHERE q.QuizId = @QuizId
                  AND t.UserId = @TeacherUserId
                  AND q.Status = 'Draft';";

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@QuizId", SqlDbType.Int).Value = quizId;
                command.Parameters.Add("@TeacherUserId", SqlDbType.Int).Value =
                    teacherUserId;

                connection.Open();

                return command.ExecuteNonQuery() > 0;
            }
        }

        // Publish a draft quiz only if it has at least one valid question
        public bool Publish(int quizId, int teacherUserId)
        {
            string query = @"
                UPDATE q
                SET q.Status = 'Published'
                FROM Quizzes q
                INNER JOIN Subjects s ON q.SubjectId = s.SubjectId
                INNER JOIN Teachers t ON s.TeacherId = t.TeacherId
                WHERE q.QuizId = @QuizId
                  AND t.UserId = @TeacherUserId
                  AND q.Status = 'Draft'
                  AND EXISTS
                  (
                      SELECT 1
                      FROM QuizQuestions qq
                      INNER JOIN Questions question
                          ON qq.QuestionId = question.QuestionId
                      WHERE qq.QuizId = q.QuizId
                        AND question.SubjectId = q.SubjectId
                  );";

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@QuizId", SqlDbType.Int).Value = quizId;
                command.Parameters.Add("@TeacherUserId", SqlDbType.Int).Value =
                    teacherUserId;

                connection.Open();

                return command.ExecuteNonQuery() > 0;
            }
        }

        // Add parameters for quiz insertion
        private void AddQuizParameters(SqlCommand command, Quiz quiz)
        {
            command.Parameters.Add("@Title", SqlDbType.NVarChar, 150).Value =
                quiz.Title;

            command.Parameters.Add("@SubjectId", SqlDbType.Int).Value =
                quiz.SubjectId;

            command.Parameters.Add("@DurationMinutes", SqlDbType.Int).Value =
                quiz.DurationMinutes;

            command.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value =
                Quiz.Draft;
        }

        // Convert database row to Quiz object
        private Quiz MapQuiz(SqlDataReader reader)
        {
            return new Quiz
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
        }
    }
}
