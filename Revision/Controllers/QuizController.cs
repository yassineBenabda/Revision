
using System;
using System.Collections.Generic;
using Revision.Models;
using Revision.Repositories;

namespace Revision.Controllers
{
    public class QuizController : BaseController
    {
        private readonly QuizRepository quizRepository =
            new QuizRepository();

        private readonly SubjectRepository subjectRepository =
            new SubjectRepository();

        private readonly QuizQuestionRepository quizQuestionRepository =
            new QuizQuestionRepository();

        // Get all quizzes belonging to the logged-in teacher
        public List<Quiz> GetMyQuizzes()
        {
            RequireTeacher();

            return quizRepository.GetAllByTeacher(CurrentUser.Id);
        }

        // Get subjects assigned to the logged-in teacher
        public List<Subject> GetMySubjects()
        {
            RequireTeacher();

            return subjectRepository.GetByTeacherUserId(CurrentUser.Id);
        }

        // Get one quiz belonging to the logged-in teacher
        public Quiz GetQuizById(int quizId)
        {
            RequireTeacher();
            ValidateQuizId(quizId);

            Quiz quiz = quizRepository.GetById(
                quizId, CurrentUser.Id);

            if (quiz == null)
            {
                throw new UnauthorizedAccessException(
                    "Quiz not found or access denied.");
            }

            return quiz;
        }

        // Create a new quiz
        public int CreateQuiz(Quiz quiz)
        {
            RequireTeacher();
            ValidateQuiz(quiz);

            quiz.Title = quiz.Title.Trim();
            quiz.Status = Quiz.Draft;

            return quizRepository.Add(quiz, CurrentUser.Id);
        }

        // Update an existing draft quiz
        public bool UpdateQuiz(Quiz quiz)
        {
            RequireTeacher();
            ValidateQuiz(quiz);
            ValidateQuizId(quiz.QuizId);

            Quiz existingQuiz = GetQuizById(quiz.QuizId);

            if (existingQuiz.Status == Quiz.Published)
            {
                throw new InvalidOperationException(
                    "Published quizzes cannot be modified.");
            }

            quiz.Title = quiz.Title.Trim();

            bool updated = quizRepository.Update(
                quiz, CurrentUser.Id);

            if (!updated)
            {
                throw new InvalidOperationException(
                    "The quiz could not be updated.");
            }

            return true;
        }

        // Delete a draft quiz
        public bool DeleteQuiz(int quizId)
        {
            RequireTeacher();
            ValidateQuizId(quizId);

            Quiz quiz = GetQuizById(quizId);

            if (quiz.Status == Quiz.Published)
            {
                throw new InvalidOperationException(
                    "Published quizzes cannot be deleted.");
            }

            bool deleted = quizRepository.Delete(
                quizId, CurrentUser.Id);

            if (!deleted)
            {
                throw new InvalidOperationException(
                    "The quiz could not be deleted.");
            }

            return true;
        }

        // Publish a quiz
        public void PublishQuiz(int quizId)
        {
            RequireTeacher();
            ValidateQuizId(quizId);

            Quiz quiz = GetQuizById(quizId);

            if (quiz.Status == Quiz.Published)
            {
                throw new InvalidOperationException(
                    "This quiz is already published.");
            }

            int questionCount =
                quizQuestionRepository.CountQuestions(
                    quizId, CurrentUser.Id);

            if (questionCount == 0)
            {
                throw new InvalidOperationException(
                    "You must add at least one question before publishing.");
            }

            bool published = quizRepository.Publish(
                quizId, CurrentUser.Id);

            if (!published)
            {
                throw new InvalidOperationException(
                    "The quiz could not be published.");
            }
        }

        // Validate quiz information
        private void ValidateQuiz(Quiz quiz)
        {
            if (quiz == null)
            {
                throw new ArgumentNullException(nameof(quiz));
            }

            if (string.IsNullOrWhiteSpace(quiz.Title))
            {
                throw new ArgumentException(
                    "Quiz title is required.");
            }

            if (quiz.Title.Trim().Length > 150)
            {
                throw new ArgumentException(
                    "Quiz title cannot exceed 150 characters.");
            }

            if (quiz.SubjectId <= 0)
            {
                throw new ArgumentException(
                    "Please select a valid subject.");
            }

            if (quiz.DurationMinutes <= 0)
            {
                throw new ArgumentException(
                    "Quiz duration must be greater than zero.");
            }
        }

        // Validate quiz ID
        private void ValidateQuizId(int quizId)
        {
            if (quizId <= 0)
            {
                throw new ArgumentException(
                    "Invalid quiz ID.");
            }
        }
    }
}
