
using System;
using System.Collections.Generic;
using Revision.Models;
using Revision.Repositories;

namespace Revision.Controllers
{
    public class SubjectController : BaseController
    {
        private readonly SubjectRepository repository =
            new SubjectRepository();

        private readonly TeacherRepository teacherRepository =
            new TeacherRepository();

        // GET ALL SUBJECTS
        public List<Subject> GetAllSubjects()
        {
            RequireAdmin();

            return repository.GetAll();
        }

        // GET ALL TEACHERS FOR COMBOBOX
        public List<Teacher> GetAllTeachers()
        {
            RequireAdmin();

            return teacherRepository.GetAll();
        }

        // GET SUBJECT BY ID
        public Subject GetSubjectById(int id)
        {
            RequireAdmin();

            if (id <= 0)
                throw new ArgumentException("Invalid subject ID.");

            Subject subject = repository.GetById(id);

            if (subject == null)
                throw new Exception("Subject not found.");

            return subject;
        }

        // ADD SUBJECT
        public void AddSubject(
            string name,
            string description,
            int teacherId)
        {
            RequireAdmin();

            ValidateSubject(name, description);
            ValidateTeacher(teacherId);

            if (repository.ExistsByName(name))
                throw new Exception("This subject already exists.");

            Subject subject = new Subject
            {
                Name = name.Trim(),
                Description = string.IsNullOrWhiteSpace(description)
                    ? null : description.Trim(),
                TeacherId = teacherId
            };

            repository.Add(subject);
        }

        // UPDATE SUBJECT
        public void UpdateSubject(
            int subjectId,
            string name,
            string description,
            int teacherId)
        {
            RequireAdmin();

            if (subjectId <= 0)
                throw new ArgumentException("Please select a subject.");

            ValidateSubject(name, description);
            ValidateTeacher(teacherId);

            Subject existing = repository.GetById(subjectId);

            if (existing == null)
                throw new Exception("Subject not found.");

            if (repository.ExistsByName(name, subjectId))
                throw new Exception(
                    "Another subject already uses this name.");

            existing.Name = name.Trim();

            existing.Description =
                string.IsNullOrWhiteSpace(description)
                    ? null : description.Trim();

            existing.TeacherId = teacherId;

            repository.Update(existing);
        }

        // DELETE SUBJECT
        public void DeleteSubject(int subjectId)
        {
            RequireAdmin();

            if (subjectId <= 0)
                throw new ArgumentException("Please select a subject.");

            Subject existing = repository.GetById(subjectId);

            if (existing == null)
                throw new Exception("Subject not found.");

            repository.Delete(subjectId);
        }

        // VALIDATE TEACHER
        private void ValidateTeacher(int teacherId)
        {
            if (teacherId <= 0)
                throw new Exception("Please select a teacher.");

            Teacher teacher = teacherRepository.GetById(teacherId);

            if (teacher == null)
                throw new Exception("Selected teacher does not exist.");
        }

        // VALIDATE SUBJECT INFORMATION
        private void ValidateSubject(
            string name,
            string description)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new Exception("Subject name is required.");

            if (name.Trim().Length > 100)
                throw new Exception(
                    "Subject name cannot exceed 100 characters.");

            if (description != null &&
                description.Trim().Length > 500)
                throw new Exception(
                    "Description cannot exceed 500 characters.");
        }
    }
}
