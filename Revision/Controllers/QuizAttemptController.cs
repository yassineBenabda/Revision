
using System;
using System.Collections.Generic;
using Revision.Models;
using Revision.Repositories;

namespace Revision.Controllers
{
    public class QuizAttemptController : BaseController
    {
        private readonly QuizAttemptRepository repository;

        public QuizAttemptController()
        {
            repository = new QuizAttemptRepository();
        }

        public List<QuizAttempt> GetMyResults()
        {
            RequireStudent();

            return repository.GetMyResults(CurrentUser.Id);
        }
    }
}
