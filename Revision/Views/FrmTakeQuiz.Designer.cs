
namespace Revision
{
    partial class FrmTakeQuiz
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblQuizTitle;
        private System.Windows.Forms.Label lblTimer;
        private System.Windows.Forms.Label lblQuestionNumber;
        private System.Windows.Forms.Label lblQuestion;

        private System.Windows.Forms.RadioButton rbOptionA;
        private System.Windows.Forms.RadioButton rbOptionB;
        private System.Windows.Forms.RadioButton rbOptionC;
        private System.Windows.Forms.RadioButton rbOptionD;

        private System.Windows.Forms.Button btnPrevious;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Button btnSubmit;

        private System.Windows.Forms.Panel panelQuestion;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblQuizTitle = new System.Windows.Forms.Label();
            this.lblTimer = new System.Windows.Forms.Label();
            this.lblQuestionNumber = new System.Windows.Forms.Label();
            this.lblQuestion = new System.Windows.Forms.Label();

            this.rbOptionA = new System.Windows.Forms.RadioButton();
            this.rbOptionB = new System.Windows.Forms.RadioButton();
            this.rbOptionC = new System.Windows.Forms.RadioButton();
            this.rbOptionD = new System.Windows.Forms.RadioButton();

            this.btnPrevious = new System.Windows.Forms.Button();
            this.btnNext = new System.Windows.Forms.Button();
            this.btnSubmit = new System.Windows.Forms.Button();

            this.panelQuestion = new System.Windows.Forms.Panel();

            this.panelQuestion.SuspendLayout();
            this.SuspendLayout();

            // Form
            this.Text = "Passer un quiz";
            this.ClientSize = new System.Drawing.Size(850, 600);
            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterScreen;
            this.BackColor =
                System.Drawing.Color.FromArgb(245, 247, 250);
            this.FormBorderStyle =
                System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Quiz title
            this.lblQuizTitle.AutoSize = true;
            this.lblQuizTitle.Location =
                new System.Drawing.Point(30, 25);
            this.lblQuizTitle.Font =
                new System.Drawing.Font("Segoe UI", 20F,
                System.Drawing.FontStyle.Bold);
            this.lblQuizTitle.ForeColor =
                System.Drawing.Color.FromArgb(35, 50, 80);
            this.lblQuizTitle.Text = "Quiz";

            // Timer
            this.lblTimer.AutoSize = true;
            this.lblTimer.Location =
                new System.Drawing.Point(620, 35);
            this.lblTimer.Font =
                new System.Drawing.Font("Segoe UI", 12F,
                System.Drawing.FontStyle.Bold);
            this.lblTimer.ForeColor =
                System.Drawing.Color.FromArgb(190, 65, 65);
            this.lblTimer.Text = "Temps restant : 00:00";

            // Question number
            this.lblQuestionNumber.AutoSize = true;
            this.lblQuestionNumber.Location =
                new System.Drawing.Point(35, 100);
            this.lblQuestionNumber.Font =
                new System.Drawing.Font("Segoe UI", 11F,
                System.Drawing.FontStyle.Bold);
            this.lblQuestionNumber.ForeColor =
                System.Drawing.Color.FromArgb(55, 110, 190);

            // Question panel
            this.panelQuestion.Location =
                new System.Drawing.Point(35, 140);
            this.panelQuestion.Size =
                new System.Drawing.Size(780, 320);
            this.panelQuestion.BackColor =
                System.Drawing.Color.White;
            this.panelQuestion.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;

            // Question text
            this.lblQuestion.Location =
                new System.Drawing.Point(25, 25);
            this.lblQuestion.Size =
                new System.Drawing.Size(720, 75);
            this.lblQuestion.Font =
                new System.Drawing.Font("Segoe UI", 13F,
                System.Drawing.FontStyle.Bold);
            this.lblQuestion.Text = "Question";

            // Option A
            this.rbOptionA.Location =
                new System.Drawing.Point(30, 120);
            this.rbOptionA.Size =
                new System.Drawing.Size(700, 35);
            this.rbOptionA.Font =
                new System.Drawing.Font("Segoe UI", 11F);

            // Option B
            this.rbOptionB.Location =
                new System.Drawing.Point(30, 170);
            this.rbOptionB.Size =
                new System.Drawing.Size(700, 35);
            this.rbOptionB.Font =
                new System.Drawing.Font("Segoe UI", 11F);

            // Option C
            this.rbOptionC.Location =
                new System.Drawing.Point(30, 220);
            this.rbOptionC.Size =
                new System.Drawing.Size(700, 35);
            this.rbOptionC.Font =
                new System.Drawing.Font("Segoe UI", 11F);

            // Option D
            this.rbOptionD.Location =
                new System.Drawing.Point(30, 270);
            this.rbOptionD.Size =
                new System.Drawing.Size(700, 35);
            this.rbOptionD.Font =
                new System.Drawing.Font("Segoe UI", 11F);

            this.panelQuestion.Controls.Add(this.lblQuestion);
            this.panelQuestion.Controls.Add(this.rbOptionA);
            this.panelQuestion.Controls.Add(this.rbOptionB);
            this.panelQuestion.Controls.Add(this.rbOptionC);
            this.panelQuestion.Controls.Add(this.rbOptionD);

            // Previous
            this.btnPrevious.Location =
                new System.Drawing.Point(35, 495);
            this.btnPrevious.Size =
                new System.Drawing.Size(150, 45);
            this.btnPrevious.Text = "Précédent";
            this.btnPrevious.Enabled = false;
            this.btnPrevious.Click +=
                new System.EventHandler(this.btnPrevious_Click);

            // Next
            this.btnNext.Location =
                new System.Drawing.Point(205, 495);
            this.btnNext.Size =
                new System.Drawing.Size(180, 45);
            this.btnNext.Text = "Question suivante";
            this.btnNext.Click +=
                new System.EventHandler(this.btnNext_Click);

            // Submit
            this.btnSubmit.Location =
                new System.Drawing.Point(635, 495);
            this.btnSubmit.Size =
                new System.Drawing.Size(180, 45);
            this.btnSubmit.Text = "Soumettre le quiz";
            this.btnSubmit.BackColor =
                System.Drawing.Color.FromArgb(40, 150, 120);
            this.btnSubmit.ForeColor =
                System.Drawing.Color.White;
            this.btnSubmit.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;
            this.btnSubmit.Click +=
                new System.EventHandler(this.btnSubmit_Click);

            // Add controls
            this.Controls.Add(this.lblQuizTitle);
            this.Controls.Add(this.lblTimer);
            this.Controls.Add(this.lblQuestionNumber);
            this.Controls.Add(this.panelQuestion);
            this.Controls.Add(this.btnPrevious);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.btnSubmit);

            this.panelQuestion.ResumeLayout(false);
            this.panelQuestion.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
