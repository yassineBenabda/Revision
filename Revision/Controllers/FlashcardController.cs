
using System;
using System.Collections.Generic;
using Revision.Models;
using Revision.Repositories;

namespace Revision.Controllers
{
    public class FlashcardController : BaseController
    {
        private readonly FlashcardRepository repository;

        public FlashcardController()
        {
            repository = new FlashcardRepository();
        }

        // =========================================
        // TEACHER: GET MY FLASHCARDS
        // =========================================
        public List<Flashcard> GetMyFlashcards()
        {
            RequireTeacher();

            return repository.GetByTeacher(CurrentUser.Id);
        }

        // =========================================
        // TEACHER: ADD FLASHCARD
        // =========================================
        public void AddFlashcard(Flashcard flashcard)
        {
            RequireTeacher();

            ValidateFlashcard(flashcard);

            repository.Add(flashcard, CurrentUser.Id);
        }

        // =========================================
        // TEACHER: UPDATE FLASHCARD
        // =========================================
        public void UpdateFlashcard(Flashcard flashcard)
        {
            RequireTeacher();

            ValidateFlashcard(flashcard);

            if (flashcard.FlashcardId <= 0)
                throw new Exception("Flashcard invalide.");

            repository.Update(flashcard, CurrentUser.Id);
        }

        // =========================================
        // TEACHER: DELETE FLASHCARD
        // =========================================
        public void DeleteFlashcard(int flashcardId)
        {
            RequireTeacher();

            if (flashcardId <= 0)
                throw new Exception("Flashcard invalide.");

            repository.Delete(flashcardId, CurrentUser.Id);
        }

        // =========================================
        // STUDENT: GET FLASHCARDS BY SUBJECT
        // =========================================
        public List<Flashcard> GetFlashcardsBySubject(int subjectId)
        {
            RequireStudent();

            if (subjectId <= 0)
                throw new Exception("Veuillez sélectionner une matière.");

            return repository.GetBySubject(subjectId);
        }

        // =========================================
        // VALIDATION
        // =========================================
        private void ValidateFlashcard(Flashcard flashcard)
        {
            if (flashcard == null)
                throw new Exception("Flashcard invalide.");

            if (string.IsNullOrWhiteSpace(flashcard.Front))
                throw new Exception("Le recto est obligatoire.");

            if (string.IsNullOrWhiteSpace(flashcard.Back))
                throw new Exception("Le verso est obligatoire.");

            if (flashcard.Front.Length > 500)
                throw new Exception("Le recto ne doit pas dépasser 500 caractères.");

            if (flashcard.Back.Length > 1000)
                throw new Exception("Le verso ne doit pas dépasser 1000 caractères.");

            if (flashcard.SubjectId <= 0)
                throw new Exception("Veuillez sélectionner une matière.");
        }

        public List<Subject> GetMySubjects()
        {
            RequireTeacher();

            return repository.GetSubjectsByTeacher(CurrentUser.Id);
        }

        public List<Subject> GetAvailableSubjects()
        {
            RequireStudent();
            return repository.GetAllSubjects();
        }
    }
}
