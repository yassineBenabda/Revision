
using System.Drawing;
using System.Windows.Forms;

namespace Revision
{
    partial class FrmStudentDashboard
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitle;
        private Label lblWelcome;
        private Label lblClassName;

        private Button btnAvailableQuizzes;
        private Button btnMyResults;
        private Button btnFlashcards;
        private Button btnLogout;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new Label();
            this.lblWelcome = new Label();
            this.lblClassName = new Label();

            this.btnAvailableQuizzes = new Button();
            this.btnMyResults = new Button();
            this.btnFlashcards = new Button();
            this.btnLogout = new Button();

            // Form
            this.SuspendLayout();

            this.Text = "Student Dashboard";
            this.ClientSize = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(245, 247, 252);

            // Title
            this.lblTitle.Text = "STUDENT DASHBOARD";
            this.lblTitle.Font = new Font("Segoe UI", 23, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.FromArgb(35, 45, 75);
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new Point(245, 40);

            // Welcome
            this.lblWelcome.Text = "Bienvenue, Student";
            this.lblWelcome.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            this.lblWelcome.ForeColor = Color.FromArgb(70, 80, 100);
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Location = new Point(320, 100);

            // Class name
            this.lblClassName.Text = "Classe : ";
            this.lblClassName.Font = new Font("Segoe UI", 11);
            this.lblClassName.ForeColor = Color.Gray;
            this.lblClassName.AutoSize = true;
            this.lblClassName.Location = new Point(370, 130);

            // Available Quizzes
            this.btnAvailableQuizzes.Text = "Available Quizzes";
            this.btnAvailableQuizzes.Location = new Point(250, 190);
            this.btnAvailableQuizzes.Size = new Size(400, 55);
            StyleButton(this.btnAvailableQuizzes,
                Color.FromArgb(65, 105, 225));

            // My Results
            this.btnMyResults.Text = "My Results";
            this.btnMyResults.Location = new Point(250, 270);
            this.btnMyResults.Size = new Size(400, 55);
            StyleButton(this.btnMyResults,
                Color.FromArgb(46, 139, 87));

            // Flashcards
            this.btnFlashcards.Text = "Flashcards";
            this.btnFlashcards.Location = new Point(250, 350);
            this.btnFlashcards.Size = new Size(400, 55);
            StyleButton(this.btnFlashcards,
                Color.FromArgb(138, 85, 210));

            // Logout
            this.btnLogout.Text = "Logout";
            this.btnLogout.Location = new Point(250, 450);
            this.btnLogout.Size = new Size(400, 55);
            StyleButton(this.btnLogout,
                Color.FromArgb(210, 65, 65));

            // Add controls
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.lblClassName);

            this.Controls.Add(this.btnAvailableQuizzes);
            this.Controls.Add(this.btnMyResults);
            this.Controls.Add(this.btnFlashcards);
            this.Controls.Add(this.btnLogout);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void StyleButton(Button button, Color color)
        {
            button.BackColor = color;
            button.ForeColor = Color.White;
            button.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Cursor = Cursors.Hand;
        }
    }
}
