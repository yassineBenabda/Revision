
namespace Revision
{
    partial class FrmAdminDashboard
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Panel pnlContent;

        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Label lblAdmin;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblWelcome;

        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnStudents;
        private System.Windows.Forms.Button btnTeachers;
        private System.Windows.Forms.Button btnSubjects;
        private System.Windows.Forms.Button btnLogout;

        private System.Windows.Forms.Panel pnlStudents;
        private System.Windows.Forms.Panel pnlTeachers;
        private System.Windows.Forms.Panel pnlSubjects;

        private System.Windows.Forms.Label lblStudentsTitle;
        private System.Windows.Forms.Label lblTeachersTitle;
        private System.Windows.Forms.Label lblSubjectsTitle;

        private System.Windows.Forms.Label lblStudentsCount;
        private System.Windows.Forms.Label lblTeachersCount;
        private System.Windows.Forms.Label lblSubjectsCount;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.pnlContent = new System.Windows.Forms.Panel();

            this.lblLogo = new System.Windows.Forms.Label();
            this.lblAdmin = new System.Windows.Forms.Label();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();

            this.btnDashboard = new System.Windows.Forms.Button();
            this.btnStudents = new System.Windows.Forms.Button();
            this.btnTeachers = new System.Windows.Forms.Button();
            this.btnSubjects = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();

            this.pnlStudents = new System.Windows.Forms.Panel();
            this.pnlTeachers = new System.Windows.Forms.Panel();
            this.pnlSubjects = new System.Windows.Forms.Panel();

            this.lblStudentsTitle = new System.Windows.Forms.Label();
            this.lblTeachersTitle = new System.Windows.Forms.Label();
            this.lblSubjectsTitle = new System.Windows.Forms.Label();

            this.lblStudentsCount = new System.Windows.Forms.Label();
            this.lblTeachersCount = new System.Windows.Forms.Label();
            this.lblSubjectsCount = new System.Windows.Forms.Label();

            this.pnlSidebar.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.pnlStudents.SuspendLayout();
            this.pnlTeachers.SuspendLayout();
            this.pnlSubjects.SuspendLayout();
            this.SuspendLayout();

            // FORM
            this.ClientSize = new System.Drawing.Size(1100, 700);
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 252);
            this.Text = "Revision - Administration Dashboard";
            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle =
                System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // SIDEBAR
            this.pnlSidebar.BackColor =
                System.Drawing.Color.FromArgb(30, 27, 75);
            this.pnlSidebar.Location =
                new System.Drawing.Point(0, 0);
            this.pnlSidebar.Size =
                new System.Drawing.Size(230, 700);

            // LOGO
            this.lblLogo.Font = new System.Drawing.Font(
                "Segoe UI", 23F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.White;
            this.lblLogo.Location =
                new System.Drawing.Point(25, 35);
            this.lblLogo.Size =
                new System.Drawing.Size(190, 50);
            this.lblLogo.Text = "REVISION";

            // DASHBOARD BUTTON
            this.btnDashboard.Location =
                new System.Drawing.Point(15, 145);
            this.btnDashboard.Size =
                new System.Drawing.Size(200, 48);
            this.btnDashboard.Text = "Dashboard";
            this.btnDashboard.BackColor =
                System.Drawing.Color.FromArgb(109, 40, 217);
            this.btnDashboard.ForeColor = System.Drawing.Color.White;
            this.btnDashboard.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.FlatAppearance.BorderSize = 0;
            this.btnDashboard.Font = new System.Drawing.Font(
                "Segoe UI", 11F, System.Drawing.FontStyle.Bold);

            // STUDENTS BUTTON
            this.btnStudents.Location =
                new System.Drawing.Point(15, 210);
            this.btnStudents.Size =
                new System.Drawing.Size(200, 48);
            this.btnStudents.Text = "Manage Students";
            this.btnStudents.BackColor =
                System.Drawing.Color.FromArgb(30, 27, 75);
            this.btnStudents.ForeColor = System.Drawing.Color.White;
            this.btnStudents.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;
            this.btnStudents.FlatAppearance.BorderSize = 0;
            this.btnStudents.Font =
                new System.Drawing.Font("Segoe UI", 10F);

            // TEACHERS BUTTON
            this.btnTeachers.Location =
                new System.Drawing.Point(15, 275);
            this.btnTeachers.Size =
                new System.Drawing.Size(200, 48);
            this.btnTeachers.Text = "Manage Teachers";
            this.btnTeachers.BackColor =
                System.Drawing.Color.FromArgb(30, 27, 75);
            this.btnTeachers.ForeColor = System.Drawing.Color.White;
            this.btnTeachers.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;
            this.btnTeachers.FlatAppearance.BorderSize = 0;
            this.btnTeachers.Font =
                new System.Drawing.Font("Segoe UI", 10F);

            // SUBJECTS BUTTON
            this.btnSubjects.Location =
                new System.Drawing.Point(15, 340);
            this.btnSubjects.Size =
                new System.Drawing.Size(200, 48);
            this.btnSubjects.Text = "Manage Subjects";
            this.btnSubjects.BackColor =
                System.Drawing.Color.FromArgb(30, 27, 75);
            this.btnSubjects.ForeColor = System.Drawing.Color.White;
            this.btnSubjects.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;
            this.btnSubjects.FlatAppearance.BorderSize = 0;
            this.btnSubjects.Font =
                new System.Drawing.Font("Segoe UI", 10F);

            // LOGOUT BUTTON
            this.btnLogout.Location =
                new System.Drawing.Point(15, 620);
            this.btnLogout.Size =
                new System.Drawing.Size(200, 45);
            this.btnLogout.Text = "Logout";
            this.btnLogout.BackColor =
                System.Drawing.Color.FromArgb(185, 28, 28);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.Font = new System.Drawing.Font(
                "Segoe UI", 10F, System.Drawing.FontStyle.Bold);

            // ADD SIDEBAR CONTROLS
            this.pnlSidebar.Controls.Add(this.lblLogo);
            this.pnlSidebar.Controls.Add(this.btnDashboard);
            this.pnlSidebar.Controls.Add(this.btnStudents);
            this.pnlSidebar.Controls.Add(this.btnTeachers);
            this.pnlSidebar.Controls.Add(this.btnSubjects);
            this.pnlSidebar.Controls.Add(this.btnLogout);

            // HEADER
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Location =
                new System.Drawing.Point(230, 0);
            this.pnlHeader.Size =
                new System.Drawing.Size(870, 80);

            this.lblPageTitle.Font = new System.Drawing.Font(
                "Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor =
                System.Drawing.Color.FromArgb(30, 27, 75);
            this.lblPageTitle.Location =
                new System.Drawing.Point(30, 20);
            this.lblPageTitle.Size =
                new System.Drawing.Size(300, 40);
            this.lblPageTitle.Text = "Dashboard";

            this.lblAdmin.Font = new System.Drawing.Font(
                "Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblAdmin.ForeColor =
                System.Drawing.Color.FromArgb(109, 40, 217);
            this.lblAdmin.Location =
                new System.Drawing.Point(620, 28);
            this.lblAdmin.Size =
                new System.Drawing.Size(220, 30);
            this.lblAdmin.Text = "Administrator";

            this.pnlHeader.Controls.Add(this.lblPageTitle);
            this.pnlHeader.Controls.Add(this.lblAdmin);

            // MAIN CONTENT
            this.pnlContent.BackColor =
                System.Drawing.Color.FromArgb(245, 247, 252);
            this.pnlContent.Location =
                new System.Drawing.Point(230, 80);
            this.pnlContent.Size =
                new System.Drawing.Size(870, 620);

            // WELCOME
            this.lblWelcome.Font = new System.Drawing.Font(
                "Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            this.lblWelcome.ForeColor =
                System.Drawing.Color.FromArgb(30, 27, 75);
            this.lblWelcome.Location =
                new System.Drawing.Point(30, 35);
            this.lblWelcome.Size =
                new System.Drawing.Size(600, 45);
            this.lblWelcome.Text = "Welcome to Revision!";

            // STUDENTS CARD
            this.pnlStudents.BackColor =
                System.Drawing.Color.White;
            this.pnlStudents.Location =
                new System.Drawing.Point(30, 120);
            this.pnlStudents.Size =
                new System.Drawing.Size(240, 160);

            this.lblStudentsTitle.Font = new System.Drawing.Font(
                "Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblStudentsTitle.ForeColor =
                System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblStudentsTitle.Location =
                new System.Drawing.Point(20, 20);
            this.lblStudentsTitle.Size =
                new System.Drawing.Size(200, 30);
            this.lblStudentsTitle.Text = "Total Students";

            this.lblStudentsCount.Font = new System.Drawing.Font(
                "Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblStudentsCount.ForeColor =
                System.Drawing.Color.FromArgb(109, 40, 217);
            this.lblStudentsCount.Location =
                new System.Drawing.Point(20, 65);
            this.lblStudentsCount.Size =
                new System.Drawing.Size(200, 55);
            this.lblStudentsCount.Text = "0";

            this.pnlStudents.Controls.Add(this.lblStudentsTitle);
            this.pnlStudents.Controls.Add(this.lblStudentsCount);

            // TEACHERS CARD
            this.pnlTeachers.BackColor =
                System.Drawing.Color.White;
            this.pnlTeachers.Location =
                new System.Drawing.Point(300, 120);
            this.pnlTeachers.Size =
                new System.Drawing.Size(240, 160);

            this.lblTeachersTitle.Font = new System.Drawing.Font(
                "Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTeachersTitle.ForeColor =
                System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblTeachersTitle.Location =
                new System.Drawing.Point(20, 20);
            this.lblTeachersTitle.Size =
                new System.Drawing.Size(200, 30);
            this.lblTeachersTitle.Text = "Total Teachers";

            this.lblTeachersCount.Font = new System.Drawing.Font(
                "Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblTeachersCount.ForeColor =
                System.Drawing.Color.FromArgb(37, 99, 235);
            this.lblTeachersCount.Location =
                new System.Drawing.Point(20, 65);
            this.lblTeachersCount.Size =
                new System.Drawing.Size(200, 55);
            this.lblTeachersCount.Text = "0";

            this.pnlTeachers.Controls.Add(this.lblTeachersTitle);
            this.pnlTeachers.Controls.Add(this.lblTeachersCount);

            // SUBJECTS CARD
            this.pnlSubjects.BackColor =
                System.Drawing.Color.White;
            this.pnlSubjects.Location =
                new System.Drawing.Point(570, 120);
            this.pnlSubjects.Size =
                new System.Drawing.Size(240, 160);

            this.lblSubjectsTitle.Font = new System.Drawing.Font(
                "Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblSubjectsTitle.ForeColor =
                System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblSubjectsTitle.Location =
                new System.Drawing.Point(20, 20);
            this.lblSubjectsTitle.Size =
                new System.Drawing.Size(200, 30);
            this.lblSubjectsTitle.Text = "Total Subjects";

            this.lblSubjectsCount.Font = new System.Drawing.Font(
                "Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblSubjectsCount.ForeColor =
                System.Drawing.Color.FromArgb(22, 163, 74);
            this.lblSubjectsCount.Location =
                new System.Drawing.Point(20, 65);
            this.lblSubjectsCount.Size =
                new System.Drawing.Size(200, 55);
            this.lblSubjectsCount.Text = "0";

            this.pnlSubjects.Controls.Add(this.lblSubjectsTitle);
            this.pnlSubjects.Controls.Add(this.lblSubjectsCount);

            // ADD CONTENT CONTROLS
            this.pnlContent.Controls.Add(this.lblWelcome);
            this.pnlContent.Controls.Add(this.pnlStudents);
            this.pnlContent.Controls.Add(this.pnlTeachers);
            this.pnlContent.Controls.Add(this.pnlSubjects);

            // ADD PANELS TO FORM
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlSidebar);

            // RESUME LAYOUT
            this.pnlSidebar.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlContent.ResumeLayout(false);
            this.pnlStudents.ResumeLayout(false);
            this.pnlTeachers.ResumeLayout(false);
            this.pnlSubjects.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
