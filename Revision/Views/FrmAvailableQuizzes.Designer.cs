
namespace Revision
{
    partial class FrmAvailableQuizzes
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.DataGridView dgvQuizzes;
        private System.Windows.Forms.Button btnStartQuiz;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblInfo = new System.Windows.Forms.Label();
            this.dgvQuizzes = new System.Windows.Forms.DataGridView();
            this.btnStartQuiz = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)
                (this.dgvQuizzes)).BeginInit();
            this.SuspendLayout();

            // Form
            this.Text = "Quiz disponibles";
            this.ClientSize = new System.Drawing.Size(850, 550);
            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterScreen;
            this.BackColor =
                System.Drawing.Color.FromArgb(245, 247, 250);

            // Title
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location =
                new System.Drawing.Point(30, 25);
            this.lblTitle.Font =
                new System.Drawing.Font("Segoe UI", 20F,
                System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor =
                System.Drawing.Color.FromArgb(35, 50, 80);
            this.lblTitle.Text = "Quiz disponibles";

            // Info
            this.lblInfo.AutoSize = true;
            this.lblInfo.Location =
                new System.Drawing.Point(35, 85);
            this.lblInfo.Font =
                new System.Drawing.Font("Segoe UI", 10F);
            this.lblInfo.Text =
                "Sélectionnez un quiz pour commencer.";

            // DataGridView
            this.dgvQuizzes.Location =
                new System.Drawing.Point(35, 125);
            this.dgvQuizzes.Size =
                new System.Drawing.Size(780, 290);
            this.dgvQuizzes.ReadOnly = true;
            this.dgvQuizzes.AllowUserToAddRows = false;
            this.dgvQuizzes.AllowUserToDeleteRows = false;
            this.dgvQuizzes.SelectionMode =
                System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvQuizzes.MultiSelect = false;
            this.dgvQuizzes.AutoSizeColumnsMode =
                System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvQuizzes.BackgroundColor =
                System.Drawing.Color.White;
            this.dgvQuizzes.RowHeadersVisible = false;

            // Start
            this.btnStartQuiz.Location =
                new System.Drawing.Point(35, 455);
            this.btnStartQuiz.Size =
                new System.Drawing.Size(180, 45);
            this.btnStartQuiz.Text = "Commencer le quiz";
            this.btnStartQuiz.Enabled = false;
            this.btnStartQuiz.BackColor =
                System.Drawing.Color.FromArgb(55, 110, 190);
            this.btnStartQuiz.ForeColor =
                System.Drawing.Color.White;
            this.btnStartQuiz.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;

            // Refresh
            this.btnRefresh.Location =
                new System.Drawing.Point(245, 455);
            this.btnRefresh.Size =
                new System.Drawing.Size(130, 45);
            this.btnRefresh.Text = "Actualiser";

            // Close
            this.btnClose.Location =
                new System.Drawing.Point(685, 455);
            this.btnClose.Size =
                new System.Drawing.Size(130, 45);
            this.btnClose.Text = "Fermer";

            this.btnClose.Click +=
                (sender, e) => this.Close();

            // Add controls
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.dgvQuizzes);
            this.Controls.Add(this.btnStartQuiz);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnClose);

            ((System.ComponentModel.ISupportInitialize)
                (this.dgvQuizzes)).EndInit();

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
