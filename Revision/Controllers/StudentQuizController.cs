
using System;
using System.Collections.Generic;
using Revision.Models;
using Revision.Repositories;

namespace Revision.Controllers
{
    public class StudentQuizController : BaseController
    {
        private readonly StudentQuizRepository quizRepository;
        private readonly QuizAttemptRepository attemptRepository;

        public StudentQuizController()
        {
            quizRepository = new StudentQuizRepository();
            attemptRepository = new QuizAttemptRepository();
        }

        // Récupérer les quiz publiés
        public List<Quiz> GetPublishedQuizzes()
        {
            RequireStudent();

            return quizRepository.GetPublishedQuizzes();
        }

        // Récupérer les questions d'un quiz
        public List<StudentQuizQuestion> GetQuestions(int quizId)
        {
            RequireStudent();

            if (quizId <= 0)
                throw new Exception("Identifiant du quiz invalide.");

            return quizRepository.GetQuestionsByQuiz(quizId);
        }

        // Démarrer une tentative
        public QuizAttempt StartQuiz(int quizId)
        {
            RequireStudent();

            if (quizId <= 0)
                throw new Exception("Identifiant du quiz invalide.");

            return attemptRepository.StartAttempt(
                CurrentUser.Id,
                quizId
            );
        }

        // Soumettre les réponses
        public QuizAttempt SubmitQuiz(
            int attemptId,
            Dictionary<int, string> answers)
        {
            RequireStudent();

            if (attemptId <= 0)
                throw new Exception("Identifiant de tentative invalide.");

            return attemptRepository.SubmitAttempt(
                CurrentUser.Id,
                attemptId,
                answers
            );
        }
    }
}
