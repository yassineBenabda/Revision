
using System;
using System.Windows.Forms;
using Revision.Controllers;
using Revision.Models;

namespace Revision
{
    public partial class FrmAdminDashboard : Form
    {
        private readonly DashboardController dashboardController =
            new DashboardController();

        public FrmAdminDashboard()
        {
            InitializeComponent();

            btnLogout.Click += btnLogout_Click;
            btnStudents.Click += btnStudents_Click;
            btnTeachers.Click += btnTeachers_Click;
            btnSubjects.Click += btnSubjects_Click;

            LoadDashboardStatistics();
        }

        private void LoadDashboardStatistics()
        {
            try
            {
                DashboardStatistics statistics =
                    dashboardController.GetStatistics();

                lblStudentsCount.Text =
                    statistics.TotalStudents.ToString();

                lblTeachersCount.Text =
                    statistics.TotalTeachers.ToString();

                lblSubjectsCount.Text =
                    statistics.TotalSubjects.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load dashboard statistics: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to logout?",
                "Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void btnStudents_Click(object sender, EventArgs e)
        {
            using (FrmManageStudents form =
                new FrmManageStudents())
            {
                form.ShowDialog();
            }

            if (!this.IsDisposed)
                LoadDashboardStatistics();
        }

        private void btnTeachers_Click(object sender, EventArgs e)
        {
            using (FrmManageTeachers form =
                new FrmManageTeachers())
            {
                form.ShowDialog();
            }

            if (!this.IsDisposed)
                LoadDashboardStatistics();
        }

        private void btnSubjects_Click(object sender, EventArgs e)
        {
            using (FrmManageSubjects form =
                new FrmManageSubjects())
            {
                form.ShowDialog();
            }

            if (!this.IsDisposed)
                LoadDashboardStatistics();
        }
    }
}
