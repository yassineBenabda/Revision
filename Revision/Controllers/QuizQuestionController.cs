
using System;
using System.Collections.Generic;
using Revision.Models;
using Revision.Repositories;

namespace Revision.Controllers
{
    public class QuizQuestionController : BaseController
    {
        private readonly QuizQuestionRepository quizQuestionRepository =
            new QuizQuestionRepository();

        private readonly QuizRepository quizRepository =
            new QuizRepository();

        // Get questions already associated with a quiz
        public List<Question> GetQuizQuestions(int quizId)
        {
            RequireTeacher();
            ValidateQuizId(quizId);

            Quiz quiz = GetOwnedQuiz(quizId);

            return quizQuestionRepository.GetQuestionsByQuiz(
                quiz.QuizId,
                CurrentUser.Id
            );
        }

        // Get questions available for a quiz
        public List<Question> GetAvailableQuestions(int quizId)
        {
            RequireTeacher();
            ValidateQuizId(quizId);

            Quiz quiz = GetOwnedQuiz(quizId);

            if (quiz.Status != Quiz.Draft)
                throw new InvalidOperationException(
                    "Questions can only be added to draft quizzes."
                );

            return quizQuestionRepository.GetAvailableQuestions(
                quizId,
                CurrentUser.Id
            );
        }

        // Add a question to a quiz
        public bool AddQuestion(int quizId, int questionId)
        {
            RequireTeacher();

            ValidateQuizId(quizId);

            if (questionId <= 0)
                throw new ArgumentException("Invalid question ID.");

            Quiz quiz = GetOwnedQuiz(quizId);

            if (quiz.Status != Quiz.Draft)
                throw new InvalidOperationException(
                    "Questions can only be added to draft quizzes."
                );

            bool added =
                quizQuestionRepository.AddQuestionToQuiz(
                    quizId,
                    questionId,
                    CurrentUser.Id
                );

            if (!added)
            {
                throw new InvalidOperationException(
                    "The question could not be added. " +
                    "Check that it belongs to the quiz subject " +
                    "and has not already been added."
                );
            }

            return true;
        }

        // Remove a question from a quiz
        public bool RemoveQuestion(int quizId, int questionId)
        {
            RequireTeacher();

            ValidateQuizId(quizId);

            if (questionId <= 0)
                throw new ArgumentException("Invalid question ID.");

            Quiz quiz = GetOwnedQuiz(quizId);

            if (quiz.Status != Quiz.Draft)
                throw new InvalidOperationException(
                    "Questions cannot be removed from published quizzes."
                );

            bool removed =
                quizQuestionRepository.RemoveQuestionFromQuiz(
                    quizId,
                    questionId,
                    CurrentUser.Id
                );

            if (!removed)
                throw new Exception(
                    "Question not found or could not be removed."
                );

            return true;
        }

        // Count questions associated with a quiz
        public int CountQuestions(int quizId)
        {
            RequireTeacher();
            ValidateQuizId(quizId);

            GetOwnedQuiz(quizId);

            return quizQuestionRepository.CountQuestions(
                quizId,
                CurrentUser.Id
            );
        }

        // Verify that the quiz belongs to the connected teacher
        private Quiz GetOwnedQuiz(int quizId)
        {
            Quiz quiz = quizRepository.GetById(
                quizId,
                CurrentUser.Id
            );

            if (quiz == null)
                throw new UnauthorizedAccessException(
                    "Quiz not found or access denied."
                );

            return quiz;
        }

        private void ValidateQuizId(int quizId)
        {
            if (quizId <= 0)
                throw new ArgumentException("Invalid quiz ID.");
        }
    }
}
