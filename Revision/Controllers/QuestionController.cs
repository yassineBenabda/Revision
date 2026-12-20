
using System;
using System.Collections.Generic;
using Revision.Models;
using Revision.Repositories;

namespace Revision.Controllers
{
    public class QuestionController : BaseController
    {
        private readonly QuestionRepository questionRepository =
            new QuestionRepository();

        private readonly SubjectRepository subjectRepository =
            new SubjectRepository();

        // Get all questions belonging to the connected teacher
        public List<Question> GetMyQuestions()
        {
            RequireTeacher();

            return questionRepository.GetAllByTeacher(CurrentUser.Id);
        }

        // Get subjects assigned to the connected teacher
        public List<Subject> GetMySubjects()
        {
            RequireTeacher();

            return subjectRepository.GetByTeacherUserId(CurrentUser.Id);
        }

        // Get one question
        public Question GetQuestionById(int questionId)
        {
            RequireTeacher();

            if (questionId <= 0)
                throw new ArgumentException("Invalid question ID.");

            Question question = questionRepository.GetById(
                questionId,
                CurrentUser.Id
            );

            if (question == null)
                throw new Exception(
                    "Question not found or access denied."
                );

            return question;
        }

        // Create a question
        public int AddQuestion(Question question)
        {
            RequireTeacher();

            ValidateQuestion(question);

            return questionRepository.Add(
                question,
                CurrentUser.Id
            );
        }

        // Update a question
        public bool UpdateQuestion(Question question)
        {
            RequireTeacher();

            if (question == null)
                throw new ArgumentNullException(nameof(question));

            if (question.QuestionId <= 0)
                throw new ArgumentException("Invalid question ID.");

            ValidateQuestion(question);

            Question existingQuestion = questionRepository.GetById(
                question.QuestionId,
                CurrentUser.Id
            );

            if (existingQuestion == null)
                throw new Exception(
                    "Question not found or access denied."
                );

            return questionRepository.Update(
                question,
                CurrentUser.Id
            );
        }

        // Delete a question
        public bool DeleteQuestion(int questionId)
        {
            RequireTeacher();

            if (questionId <= 0)
                throw new ArgumentException("Invalid question ID.");

            Question question = questionRepository.GetById(
                questionId,
                CurrentUser.Id
            );

            if (question == null)
                throw new Exception(
                    "Question not found or access denied."
                );

            return questionRepository.Delete(
                questionId,
                CurrentUser.Id
            );
        }

        // Validate question information
        private void ValidateQuestion(Question question)
        {
            if (question == null)
                throw new ArgumentNullException(nameof(question));

            if (string.IsNullOrWhiteSpace(question.QuestionText))
                throw new ArgumentException(
                    "Question text is required."
                );

            if (question.QuestionText.Trim().Length > 1000)
                throw new ArgumentException(
                    "Question text cannot exceed 1000 characters."
                );

            if (question.SubjectId <= 0)
                throw new ArgumentException(
                    "Please select a subject."
                );

            ValidateOption(question.OptionA, "A");
            ValidateOption(question.OptionB, "B");
            ValidateOption(question.OptionC, "C");
            ValidateOption(question.OptionD, "D");

            question.CorrectAnswer =
                question.CorrectAnswer?.Trim().ToUpperInvariant();

            if (question.CorrectAnswer != "A" &&
                question.CorrectAnswer != "B" &&
                question.CorrectAnswer != "C" &&
                question.CorrectAnswer != "D")
            {
                throw new ArgumentException(
                    "Please select a valid correct answer (A, B, C or D)."
                );
            }

            question.QuestionText = question.QuestionText.Trim();
            question.OptionA = question.OptionA.Trim();
            question.OptionB = question.OptionB.Trim();
            question.OptionC = question.OptionC.Trim();
            question.OptionD = question.OptionD.Trim();
        }

        private void ValidateOption(string option, string optionName)
        {
            if (string.IsNullOrWhiteSpace(option))
                throw new ArgumentException(
                    "Option " + optionName + " is required."
                );

            if (option.Trim().Length > 500)
                throw new ArgumentException(
                    "Option " + optionName +
                    " cannot exceed 500 characters."
                );
        }
    }
}
