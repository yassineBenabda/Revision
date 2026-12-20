
namespace Revision
{
    partial class FrmManageQuizQuestions
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblQuizTitle;
        private System.Windows.Forms.Label lblQuizSubject;
        private System.Windows.Forms.Label lblAvailableTitle;
        private System.Windows.Forms.Label lblSelectedTitle;
        private System.Windows.Forms.Label lblQuestionCount;

        private System.Windows.Forms.DataGridView dgvAvailableQuestions;
        private System.Windows.Forms.DataGridView dgvQuizQuestions;

        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Button btnPublish;
        private System.Windows.Forms.Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblQuizTitle = new System.Windows.Forms.Label();
            this.lblQuizSubject = new System.Windows.Forms.Label();
            this.lblAvailableTitle = new System.Windows.Forms.Label();
            this.lblSelectedTitle = new System.Windows.Forms.Label();
            this.lblQuestionCount = new System.Windows.Forms.Label();

            this.dgvAvailableQuestions = new System.Windows.Forms.DataGridView();
            this.dgvQuizQuestions = new System.Windows.Forms.DataGridView();

            this.btnAdd = new System.Windows.Forms.Button();
            this.btnRemove = new System.Windows.Forms.Button();
            this.btnPublish = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvAvailableQuestions)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvQuizQuestions)).BeginInit();
            this.SuspendLayout();

            // Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.ClientSize = new System.Drawing.Size(1150, 700);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Manage Quiz Questions";
            this.Load += new System.EventHandler(this.FrmManageQuizQuestions_Load);

            // Main title
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font(
                "Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblTitle.Location = new System.Drawing.Point(30, 20);
            this.lblTitle.Text = "Manage Quiz Questions";

            // Quiz title
            this.lblQuizTitle.AutoSize = true;
            this.lblQuizTitle.Font = new System.Drawing.Font(
                "Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblQuizTitle.Location = new System.Drawing.Point(35, 75);
            this.lblQuizTitle.Text = "Quiz";

            // Quiz subject
            this.lblQuizSubject.AutoSize = true;
            this.lblQuizSubject.Font = new System.Drawing.Font(
                "Segoe UI", 10F);
            this.lblQuizSubject.ForeColor =
                System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblQuizSubject.Location = new System.Drawing.Point(35, 105);
            this.lblQuizSubject.Text = "Subject";

            // Available questions title
            this.lblAvailableTitle.AutoSize = true;
            this.lblAvailableTitle.Font = new System.Drawing.Font(
                "Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblAvailableTitle.Location = new System.Drawing.Point(35, 155);
            this.lblAvailableTitle.Text = "Available Questions";

            // Selected questions title
            this.lblSelectedTitle.AutoSize = true;
            this.lblSelectedTitle.Font = new System.Drawing.Font(
                "Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblSelectedTitle.Location = new System.Drawing.Point(585, 155);
            this.lblSelectedTitle.Text = "Questions in Quiz";

            // Available questions grid
            this.dgvAvailableQuestions.Location =
                new System.Drawing.Point(35, 190);
            this.dgvAvailableQuestions.Size =
                new System.Drawing.Size(500, 380);
            this.dgvAvailableQuestions.BackgroundColor =
                System.Drawing.Color.White;
            this.dgvAvailableQuestions.BorderStyle =
                System.Windows.Forms.BorderStyle.None;
            this.dgvAvailableQuestions.AllowUserToAddRows = false;
            this.dgvAvailableQuestions.AllowUserToDeleteRows = false;
            this.dgvAvailableQuestions.ReadOnly = true;
            this.dgvAvailableQuestions.SelectionMode =
                System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAvailableQuestions.MultiSelect = false;
            this.dgvAvailableQuestions.AutoSizeColumnsMode =
                System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            // Selected questions grid
            this.dgvQuizQuestions.Location =
                new System.Drawing.Point(585, 190);
            this.dgvQuizQuestions.Size =
                new System.Drawing.Size(530, 380);
            this.dgvQuizQuestions.BackgroundColor =
                System.Drawing.Color.White;
            this.dgvQuizQuestions.BorderStyle =
                System.Windows.Forms.BorderStyle.None;
            this.dgvQuizQuestions.AllowUserToAddRows = false;
            this.dgvQuizQuestions.AllowUserToDeleteRows = false;
            this.dgvQuizQuestions.ReadOnly = true;
            this.dgvQuizQuestions.SelectionMode =
                System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvQuizQuestions.MultiSelect = false;
            this.dgvQuizQuestions.AutoSizeColumnsMode =
                System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            // Add button
            this.btnAdd.Location = new System.Drawing.Point(420, 585);
            this.btnAdd.Size = new System.Drawing.Size(115, 40);
            this.btnAdd.Text = "Add >>";
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            // Remove button
            this.btnRemove.Location = new System.Drawing.Point(585, 585);
            this.btnRemove.Size = new System.Drawing.Size(115, 40);
            this.btnRemove.Text = "<< Remove";
            this.btnRemove.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnRemove.ForeColor = System.Drawing.Color.White;
            this.btnRemove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemove.FlatAppearance.BorderSize = 0;
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);

            // Question count
            this.lblQuestionCount.AutoSize = true;
            this.lblQuestionCount.Font = new System.Drawing.Font(
                "Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblQuestionCount.Location = new System.Drawing.Point(35, 645);
            this.lblQuestionCount.Text = "Questions in quiz: 0";

            // Publish button
            this.btnPublish.Location = new System.Drawing.Point(850, 625);
            this.btnPublish.Size = new System.Drawing.Size(125, 40);
            this.btnPublish.Text = "Publish Quiz";
            this.btnPublish.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnPublish.ForeColor = System.Drawing.Color.White;
            this.btnPublish.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPublish.FlatAppearance.BorderSize = 0;
            this.btnPublish.Click += new System.EventHandler(this.btnPublish_Click);

            // Close button
            this.btnClose.Location = new System.Drawing.Point(990, 625);
            this.btnClose.Size = new System.Drawing.Size(125, 40);
            this.btnClose.Text = "Close";
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            // Add controls
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblQuizTitle);
            this.Controls.Add(this.lblQuizSubject);
            this.Controls.Add(this.lblAvailableTitle);
            this.Controls.Add(this.lblSelectedTitle);
            this.Controls.Add(this.lblQuestionCount);

            this.Controls.Add(this.dgvAvailableQuestions);
            this.Controls.Add(this.dgvQuizQuestions);

            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnRemove);
            this.Controls.Add(this.btnPublish);
            this.Controls.Add(this.btnClose);

            ((System.ComponentModel.ISupportInitialize)(this.dgvAvailableQuestions)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvQuizQuestions)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
