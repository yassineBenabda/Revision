
using System;
using System.Collections.Generic;
using System.Net.Mail;
using Revision.Models;
using Revision.Repositories;
using Revision.Security;

namespace Revision.Controllers
{
    public class StudentController : BaseController
    {
        private readonly StudentRepository repository =
            new StudentRepository();

        // GET ALL STUDENTS
        public List<Student> GetAllStudents()
        {
            RequireAdmin();

            return repository.GetAll();
        }

        // GET STUDENT BY ID
        public Student GetStudentById(int id)
        {
            RequireAdmin();

            if (id <= 0)
                throw new ArgumentException("Invalid student ID.");

            return repository.GetById(id);
        }

        // ADD STUDENT
        public void AddStudent(
            string fullName,
            string email,
            string password,
            string className)
        {
            RequireAdmin();

            ValidateStudent(fullName, email, className);

            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Password is required.");

            if (password.Length < 8)
                throw new ArgumentException(
                    "Password must contain at least 8 characters.");

            Student student = new Student
            {
                FullName = fullName.Trim(),
                Email = email.Trim(),
                PasswordHash = PasswordHasher.HashPassword(password),
                Role = UserRoles.Student,
                ClassName = className.Trim()
            };

            repository.Add(student);
        }

        // UPDATE STUDENT
        public void UpdateStudent(
            int studentId,
            string fullName,
            string email,
            string className,
            string password = null)
        {
            RequireAdmin();

            if (studentId <= 0)
                throw new ArgumentException("Invalid student ID.");

            ValidateStudent(fullName, email, className);

            Student student = repository.GetById(studentId);

            if (student == null)
                throw new ArgumentException("Student not found.");

            student.FullName = fullName.Trim();
            student.Email = email.Trim();
            student.ClassName = className.Trim();

            if (!string.IsNullOrWhiteSpace(password))
            {
                if (password.Length < 8)
                    throw new ArgumentException(
                        "Password must contain at least 8 characters.");

                student.PasswordHash =
                    PasswordHasher.HashPassword(password);
            }

            repository.Update(student);
        }

        // DELETE STUDENT
        public void DeleteStudent(int studentId)
        {
            RequireAdmin();

            if (studentId <= 0)
                throw new ArgumentException("Invalid student ID.");

            Student student = repository.GetById(studentId);

            if (student == null)
                throw new ArgumentException("Student not found.");

            repository.Delete(studentId);
        }

        // VALIDATION
        private void ValidateStudent(
            string fullName,
            string email,
            string className)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                throw new ArgumentException("Full name is required.");

            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email is required.");

            if (string.IsNullOrWhiteSpace(className))
                throw new ArgumentException("Class name is required.");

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
