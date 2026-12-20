
namespace Revision
{
    partial class FrmTeacherDashboard
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.FlowLayoutPanel pnlCards;

        private System.Windows.Forms.Label lblAppName;
        private System.Windows.Forms.Label lblTeacherPortal;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblTeacherName;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblModules;

        private System.Windows.Forms.Button btnQuestions;
        private System.Windows.Forms.Button btnQuizzes;
        private System.Windows.Forms.Button btnFlashcards;
        private System.Windows.Forms.Button btnLogout;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.pnlCards = new System.Windows.Forms.FlowLayoutPanel();

            this.lblAppName = new System.Windows.Forms.Label();
            this.lblTeacherPortal = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblTeacherName = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblModules = new System.Windows.Forms.Label();

            this.btnQuestions = new System.Windows.Forms.Button();
            this.btnQuizzes = new System.Windows.Forms.Button();
            this.btnFlashcards = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();

            this.pnlSidebar.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();

            // FORM
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 700);
            this.MinimumSize = new System.Drawing.Size(900, 600);
            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Teacher Dashboard";
            this.BackColor =
                System.Drawing.Color.FromArgb(245, 247, 251);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);

            // SIDEBAR
            this.pnlSidebar.Dock =
                System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Width = 230;
            this.pnlSidebar.BackColor =
                System.Drawing.Color.FromArgb(28, 35, 65);

            // APP NAME
            this.lblAppName.Text = "REVISION";
            this.lblAppName.ForeColor =
                System.Drawing.Color.White;
            this.lblAppName.Font =
                new System.Drawing.Font("Segoe UI", 19F,
                    System.Drawing.FontStyle.Bold);
            this.lblAppName.Location =
                new System.Drawing.Point(25, 35);
            this.lblAppName.Size =
                new System.Drawing.Size(180, 40);

            // TEACHER PORTAL
            this.lblTeacherPortal.Text = "TEACHER PORTAL";
            this.lblTeacherPortal.ForeColor =
                System.Drawing.Color.FromArgb(165, 175, 205);
            this.lblTeacherPortal.Font =
                new System.Drawing.Font("Segoe UI", 9F,
                    System.Drawing.FontStyle.Bold);
            this.lblTeacherPortal.Location =
                new System.Drawing.Point(27, 78);
            this.lblTeacherPortal.Size =
                new System.Drawing.Size(180, 25);

            // QUESTIONS
            ConfigureMenuButton(
                this.btnQuestions, "Question Bank", 145);
            this.btnQuestions.Click +=
                new System.EventHandler(this.btnQuestions_Click);

            // QUIZZES
            ConfigureMenuButton(
                this.btnQuizzes, "Manage Quizzes", 205);
            this.btnQuizzes.Click +=
                new System.EventHandler(this.btnQuizzes_Click);

            // FLASHCARDS
            ConfigureMenuButton(
                this.btnFlashcards, "Flashcards", 265);
            this.btnFlashcards.Click +=
                new System.EventHandler(this.btnFlashcards_Click);

            // LOGOUT BUTTON
            this.btnLogout.Text = "Logout";
            this.btnLogout.Size =
                new System.Drawing.Size(180, 42);
            this.btnLogout.Location =
                new System.Drawing.Point(25, 0);
            this.btnLogout.Anchor =
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Bottom;
            this.btnLogout.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.BackColor =
                System.Drawing.Color.FromArgb(190, 65, 75);
            this.btnLogout.ForeColor =
                System.Drawing.Color.White;
            this.btnLogout.Font =
                new System.Drawing.Font("Segoe UI", 10F,
                    System.Drawing.FontStyle.Bold);
            this.btnLogout.Cursor =
                System.Windows.Forms.Cursors.Hand;
            this.btnLogout.Click +=
                new System.EventHandler(this.btnLogout_Click);

            this.pnlSidebar.Controls.Add(this.lblAppName);
            this.pnlSidebar.Controls.Add(this.lblTeacherPortal);
            this.pnlSidebar.Controls.Add(this.btnQuestions);
            this.pnlSidebar.Controls.Add(this.btnQuizzes);
            this.pnlSidebar.Controls.Add(this.btnFlashcards);
            this.pnlSidebar.Controls.Add(this.btnLogout);

            // HEADER
            this.pnlHeader.Dock =
                System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Height = 150;
            this.pnlHeader.BackColor =
                System.Drawing.Color.White;

            // WELCOME
            this.lblWelcome.Text = "Welcome back,";
            this.lblWelcome.ForeColor =
                System.Drawing.Color.FromArgb(100, 110, 130);
            this.lblWelcome.Font =
                new System.Drawing.Font("Segoe UI", 12F);
            this.lblWelcome.Location =
                new System.Drawing.Point(30, 25);
            this.lblWelcome.AutoSize = true;

            // TEACHER NAME
            this.lblTeacherName.Text = "Teacher Name";
            this.lblTeacherName.ForeColor =
                System.Drawing.Color.FromArgb(28, 35, 65);
            this.lblTeacherName.Font =
                new System.Drawing.Font("Segoe UI", 22F,
                    System.Drawing.FontStyle.Bold);
            this.lblTeacherName.Location =
                new System.Drawing.Point(28, 55);
            this.lblTeacherName.AutoSize = true;

            // SUBTITLE
            this.lblSubtitle.Text =
                "Manage your educational content and assessments.";
            this.lblSubtitle.ForeColor =
                System.Drawing.Color.FromArgb(110, 120, 140);
            this.lblSubtitle.Font =
                new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitle.Location =
                new System.Drawing.Point(32, 105);
            this.lblSubtitle.AutoSize = true;

            this.pnlHeader.Controls.Add(this.lblWelcome);
            this.pnlHeader.Controls.Add(this.lblTeacherName);
            this.pnlHeader.Controls.Add(this.lblSubtitle);

            // MODULES TITLE
            this.lblModules.Text = "TEACHING MODULES";
            this.lblModules.ForeColor =
                System.Drawing.Color.FromArgb(28, 35, 65);
            this.lblModules.Font =
                new System.Drawing.Font("Segoe UI", 13F,
                    System.Drawing.FontStyle.Bold);
            this.lblModules.Dock =
                System.Windows.Forms.DockStyle.Top;
            this.lblModules.Height = 65;
            this.lblModules.TextAlign =
                System.Drawing.ContentAlignment.MiddleLeft;

            // MODULE CARDS
            this.pnlCards.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.pnlCards.FlowDirection =
                System.Windows.Forms.FlowDirection.LeftToRight;
            this.pnlCards.WrapContents = true;
            this.pnlCards.AutoScroll = true;
            this.pnlCards.Padding =
                new System.Windows.Forms.Padding(0, 15, 0, 0);
            this.pnlCards.BackColor =
                System.Drawing.Color.FromArgb(245, 247, 251);

            this.pnlCards.Controls.Add(
                CreateModuleCard(
                    "Question Bank",
                    "Create and manage questions for your quizzes.",
                    "Open Questions",
                    this.btnQuestions_Click));

            this.pnlCards.Controls.Add(
                CreateModuleCard(
                    "Quiz Management",
                    "Create, edit and publish quizzes for your subjects.",
                    "Manage Quizzes",
                    this.btnQuizzes_Click));

            this.pnlCards.Controls.Add(
                CreateModuleCard(
                    "Flashcards",
                    "Prepare flashcards to help students revise.",
                    "Open Flashcards",
                    this.btnFlashcards_Click));

            this.pnlMain.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.BackColor =
                System.Drawing.Color.FromArgb(245, 247, 251);
            this.pnlMain.Padding =
                new System.Windows.Forms.Padding(30);

            this.pnlMain.Controls.Add(this.pnlCards);
            this.pnlMain.Controls.Add(this.lblModules);
            this.pnlMain.Controls.Add(this.pnlHeader);

            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlSidebar);

            // Keep Logout at the bottom when the sidebar resizes
            this.pnlSidebar.Resize += (sender, e) =>
            {
                this.btnLogout.Location =
                    new System.Drawing.Point(
                        25,
                        this.pnlSidebar.ClientSize.Height
                        - this.btnLogout.Height - 20);
            };

            this.pnlSidebar.ResumeLayout(false);
            this.pnlMain.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);

            // Initial Logout position
            this.btnLogout.Location =
                new System.Drawing.Point(
                    25,
                    this.pnlSidebar.ClientSize.Height
                    - this.btnLogout.Height - 20);
        }

        private void ConfigureMenuButton(
            System.Windows.Forms.Button button,
            string text,
            int top)
        {
            button.Text = text;
            button.Location =
                new System.Drawing.Point(20, top);
            button.Size =
                new System.Drawing.Size(190, 45);
            button.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor =
                System.Drawing.Color.FromArgb(28, 35, 65);
            button.ForeColor =
                System.Drawing.Color.White;
            button.Font =
                new System.Drawing.Font("Segoe UI", 10F);
            button.TextAlign =
                System.Drawing.ContentAlignment.MiddleLeft;
            button.Padding =
                new System.Windows.Forms.Padding(15, 0, 0, 0);
            button.Cursor =
                System.Windows.Forms.Cursors.Hand;

            button.MouseEnter += (sender, e) =>
            {
                button.BackColor =
                    System.Drawing.Color.FromArgb(55, 65, 105);
            };

            button.MouseLeave += (sender, e) =>
            {
                button.BackColor =
                    System.Drawing.Color.FromArgb(28, 35, 65);
            };

            this.pnlSidebar.Controls.Add(button);
        }

        private System.Windows.Forms.Panel CreateModuleCard(
            string title,
            string description,
            string buttonText,
            System.EventHandler clickHandler)
        {
            System.Windows.Forms.Panel card =
                new System.Windows.Forms.Panel();

            card.Size = new System.Drawing.Size(270, 220);
            card.BackColor = System.Drawing.Color.White;
            card.Margin =
                new System.Windows.Forms.Padding(0, 0, 20, 20);
            card.Padding =
                new System.Windows.Forms.Padding(18);

            System.Windows.Forms.Label lblTitle =
                new System.Windows.Forms.Label();

            lblTitle.Text = title;
            lblTitle.Font =
                new System.Drawing.Font("Segoe UI", 13F,
                    System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor =
                System.Drawing.Color.FromArgb(28, 35, 65);
            lblTitle.Location =
                new System.Drawing.Point(18, 22);
            lblTitle.Size =
                new System.Drawing.Size(230, 30);

            System.Windows.Forms.Label lblDescription =
                new System.Windows.Forms.Label();

            lblDescription.Text = description;
            lblDescription.Font =
                new System.Drawing.Font("Segoe UI", 9.5F);
            lblDescription.ForeColor =
                System.Drawing.Color.FromArgb(105, 115, 135);
            lblDescription.Location =
                new System.Drawing.Point(18, 65);
            lblDescription.Size =
                new System.Drawing.Size(230, 65);

            System.Windows.Forms.Button btnOpen =
                new System.Windows.Forms.Button();

            btnOpen.Text = buttonText;
            btnOpen.Location =
                new System.Drawing.Point(18, 150);
            btnOpen.Size =
                new System.Drawing.Size(225, 40);
            btnOpen.BackColor =
                System.Drawing.Color.FromArgb(91, 85, 220);
            btnOpen.ForeColor =
                System.Drawing.Color.White;
            btnOpen.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;
            btnOpen.FlatAppearance.BorderSize = 0;
            btnOpen.Font =
                new System.Drawing.Font("Segoe UI", 9.5F,
                    System.Drawing.FontStyle.Bold);
            btnOpen.Cursor =
                System.Windows.Forms.Cursors.Hand;
            btnOpen.Click += clickHandler;

            card.Controls.Add(lblTitle);
            card.Controls.Add(lblDescription);
            card.Controls.Add(btnOpen);

            return card;
        }
    }
}
