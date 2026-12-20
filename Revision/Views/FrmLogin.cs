
using Revision.Controllers;
using Revision.Models;
using System;
using System.Windows.Forms;

namespace Revision
{
    public partial class FrmLogin : Form
    {
        private readonly AuthController authController =
            new AuthController();

        public FrmLogin()
        {
            InitializeComponent();

            btnLogin.Click += btnLogin_Click;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                // Authenticate the user
                User user = authController.Login(
                    txtEmail.Text,
                    txtPassword.Text
                );

                MessageBox.Show(
                    "Welcome, " + user.FullName + "!",
                    "Login Successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // Redirect according to the user's role
                switch (user.Role)
                {
                    case UserRoles.Admin:

                        this.Hide();

                        using (FrmAdminDashboard dashboard =
                            new FrmAdminDashboard())
                        {
                            dashboard.ShowDialog();
                        }

                        authController.Logout();

                        this.Show();
                        break;

                    case UserRoles.Teacher:

                        this.Hide();

                        using (FrmTeacherDashboard dashboard =
                            new FrmTeacherDashboard(user))
                        {
                            dashboard.ShowDialog();
                        }

                        authController.Logout();

                        this.Show();
                        break;

                    case UserRoles.Student:
                        this.Hide();

                        using (FrmStudentDashboard dashboard =
                            new FrmStudentDashboard(user))
                        {
                            dashboard.ShowDialog();
                        }

                        this.Show();
                        break;

                    default:

                        authController.Logout();

                        MessageBox.Show(
                            "Unknown user role.",
                            "Access Denied",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                        break;
                }

                txtPassword.Clear();
                txtEmail.Focus();
            }
            catch (Exception ex)
            {
                // End session if an error occurs after authentication
                authController.Logout();

                this.Show();

                MessageBox.Show(
                    ex.Message,
                    "Login Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                txtPassword.Clear();
                txtPassword.Focus();
            }
        }
    }
}
