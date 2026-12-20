
using System;
using System.Collections.Generic;
using System.Net.Mail;
using Revision.Models;
using Revision.Repositories;
using Revision.Security;

namespace Revision.Controllers
{
    public class TeacherController : BaseController
    {
        private readonly TeacherRepository repository =
            new TeacherRepository();

        // GET ALL TEACHERS
        public List<Teacher> GetAllTeachers()
        {
            RequireAdmin();

            return repository.GetAll();
        }

        // GET TEACHER BY ID
        public Teacher GetTeacherById(int id)
        {
            RequireAdmin();

            if (id <= 0)
                throw new ArgumentException("Invalid teacher ID.");

            return repository.GetById(id);
        }

        // ADD TEACHER
        public void AddTeacher(
            string fullName,
            string email,
            string password,
            string speciality)
        {
            RequireAdmin();

            ValidateTeacher(fullName, email, speciality);

            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Password is required.");

            if (password.Length < 8)
                throw new ArgumentException(
                    "Password must contain at least 8 characters.");

            Teacher teacher = new Teacher
            {
                FullName = fullName.Trim(),
                Email = email.Trim(),
                PasswordHash = PasswordHasher.HashPassword(password),
                Role = UserRoles.Teacher,
                Speciality = speciality.Trim()
            };

            repository.Add(teacher);
        }

        // UPDATE TEACHER
        public void UpdateTeacher(
            int teacherId,
            string fullName,
            string email,
            string speciality,
            string password = null)
        {
            RequireAdmin();

            if (teacherId <= 0)
                throw new ArgumentException("Invalid teacher ID.");

            ValidateTeacher(fullName, email, speciality);

            Teacher teacher = repository.GetById(teacherId);

            if (teacher == null)
                throw new ArgumentException("Teacher not found.");

            teacher.FullName = fullName.Trim();
            teacher.Email = email.Trim();
            teacher.Speciality = speciality.Trim();

            // Update password only if provided
            if (!string.IsNullOrWhiteSpace(password))
            {
                if (password.Length < 8)
                    throw new ArgumentException(
                        "Password must contain at least 8 characters.");

                teacher.PasswordHash =
                    PasswordHasher.HashPassword(password);
            }

            repository.Update(teacher);
        }

        // DELETE TEACHER
        public void DeleteTeacher(int teacherId)
        {
            RequireAdmin();

            if (teacherId <= 0)
                throw new ArgumentException("Invalid teacher ID.");

            Teacher teacher = repository.GetById(teacherId);

            if (teacher == null)
                throw new ArgumentException("Teacher not found.");

            repository.Delete(teacherId);
        }

        // VALIDATION
        private void ValidateTeacher(
            string fullName,
            string email,
            string speciality)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                throw new ArgumentException("Full name is required.");

            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email is required.");

            if (string.IsNullOrWhiteSpace(speciality))
                throw new ArgumentException("Speciality is required.");

            try
            {
                MailAddress address = new MailAddress(email.Trim());

                if (address.Address != email.Trim())
                    throw new ArgumentException("Invalid email address.");
            }
            catch (FormatException)
            {
                throw new ArgumentException("Invalid email address.");
            }
        }
    }
}
