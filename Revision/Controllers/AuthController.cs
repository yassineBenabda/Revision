
using Revision.Models;
using Revision.Repositories;
using Revision.Security;
using System;

namespace Revision.Controllers
{
    public class AuthController : BaseController
    {
        private readonly UserRepository userRepository =
            new UserRepository();

        // Authenticate user
        public User Login(string email, string password)
        {
            // 1. Validate input
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException(
                    "Please enter your email.");

            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException(
                    "Please enter your password.");

            // 2. Find user
            User user = userRepository.GetByEmail(email.Trim());

            if (user == null)
                throw new Exception(
                    "Invalid email or password.");

            // 3. Check account status
            if (!user.IsActive)
                throw new UnauthorizedAccessException(
                    "This account is disabled.");

            // 4. Verify password
            bool passwordIsValid =
                PasswordHasher.VerifyPassword(
                    password,
                    user.PasswordHash);

            if (!passwordIsValid)
                throw new Exception(
                    "Invalid email or password.");

            // 5. Start user session
            BaseController.StartSession(user);

            // 6. Return authenticated user
            return user;
        }

        // Logout
        public void Logout()
        {
            BaseController.EndSession();
        }
    }
}
