
using System;
using Revision.Models;

namespace Revision.Controllers
{
    public class BaseController
    {
        // Store the currently connected user
        protected static User CurrentUser { get; private set; }

        // Start user session
        public static void StartSession(User user)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));

            if (string.IsNullOrWhiteSpace(user.Role))
                throw new UnauthorizedAccessException(
                    "User role is not defined.");

            if (!user.IsActive)
                throw new UnauthorizedAccessException(
                    "This account is disabled.");

            CurrentUser = user;
        }

        // End user session
        public static void EndSession()
        {
            CurrentUser = null;
        }

        // Check authentication
        protected void RequireAuthentication()
        {
            if (CurrentUser == null)
                throw new UnauthorizedAccessException(
                    "You must log in first.");
        }

        // Check role
        protected void RequireRole(string role)
        {
            RequireAuthentication();

            if (!string.Equals(
                CurrentUser.Role,
                role,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new UnauthorizedAccessException(
                    "Access denied. Insufficient permissions.");
            }
        }

        // Admin authorization
        protected void RequireAdmin()
        {
            RequireRole(UserRoles.Admin);
        }

        // Teacher authorization
        protected void RequireTeacher()
        {
            RequireRole(UserRoles.Teacher);
        }

        // Student authorization
        protected void RequireStudent()
        {
            RequireRole(UserRoles.Student);
        }
    }
}
