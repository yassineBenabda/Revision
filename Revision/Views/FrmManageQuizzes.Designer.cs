
namespace Revision
{
    partial class FrmManageQuizzes
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblQuizTitle;
        private System.Windows.Forms.Label lblSubject;
        private System.Windows.Forms.Label lblDuration;

        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.ComboBox cmbSubject;
        private System.Windows.Forms.NumericUpDown nudDuration;

        private System.Windows.Forms.DataGridView dgvQuizzes;

        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnManageQuestions;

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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblQuizTitle = new System.Windows.Forms.Label();
            this.lblSubject = new System.Windows.Forms.Label();
            this.lblDuration = new System.Windows.Forms.Label();

            this.txtTitle = new System.Windows.Forms.TextBox();
            this.cmbSubject = new System.Windows.Forms.ComboBox();
            this.nudDuration = new System.Windows.Forms.NumericUpDown();

            this.dgvQuizzes = new System.Windows.Forms.DataGridView();

            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnManageQuestions = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.nudDuration)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvQuizzes)).BeginInit();

            this.SuspendLayout();

            // Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 650);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Manage Quizzes";
            this.BackColor = System.Drawing.Color.White;

            // Title
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font(
                "Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(30, 20);
            this.lblTitle.Text = "Manage Quizzes";

            // Quiz title label
            this.lblQuizTitle.AutoSize = true;
            this.lblQuizTitle.Location = new System.Drawing.Point(35, 85);
            this.lblQuizTitle.Text = "Quiz Title:";

            // Quiz title textbox
            this.txtTitle.Location = new System.Drawing.Point(150, 80);
            this.txtTitle.Size = new System.Drawing.Size(300, 25);

            // Subject label
            this.lblSubject.AutoSize = true;
            this.lblSubject.Location = new System.Drawing.Point(35, 130);
            this.lblSubject.Text = "Subject:";

            // Subject combo
            this.cmbSubject.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSubject.Location = new System.Drawing.Point(150, 125);
            this.cmbSubject.Size = new System.Drawing.Size(300, 25);

            // Duration label
            this.lblDuration.AutoSize = true;
            this.lblDuration.Location = new System.Drawing.Point(35, 175);
            this.lblDuration.Text = "Duration (minutes):";

            // Duration NumericUpDown
            this.nudDuration.Location = new System.Drawing.Point(150, 170);
            this.nudDuration.Size = new System.Drawing.Size(120, 25);
            this.nudDuration.Minimum = 1;
            this.nudDuration.Maximum = 300;
            this.nudDuration.Value = 30;

            // Add button
            this.btnAdd.Location = new System.Drawing.Point(35, 225);
            this.btnAdd.Size = new System.Drawing.Size(100, 35);
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;

            // Update button
            this.btnUpdate.Location = new System.Drawing.Point(150, 225);
            this.btnUpdate.Size = new System.Drawing.Size(100, 35);
            this.btnUpdate.Text = "Update";
            this.btnUpdate.Enabled = false;
            this.btnUpdate.UseVisualStyleBackColor = true;

            // Delete button
            this.btnDelete.Location = new System.Drawing.Point(265, 225);
            this.btnDelete.Size = new System.Drawing.Size(100, 35);
            this.btnDelete.Text = "Delete";
            this.btnDelete.Enabled = false;
            this.btnDelete.UseVisualStyleBackColor = true;

            // Clear button
            this.btnClear.Location = new System.Drawing.Point(380, 225);
            this.btnClear.Size = new System.Drawing.Size(100, 35);
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;

            // Manage Questions button
            this.btnManageQuestions.Location = new System.Drawing.Point(750, 225);
            this.btnManageQuestions.Size = new System.Drawing.Size(190, 35);
            this.btnManageQuestions.Text = "Manage Questions";
            this.btnManageQuestions.Enabled = false;
            this.btnManageQuestions.UseVisualStyleBackColor = true;

            // DataGridView
            this.dgvQuizzes.Location = new System.Drawing.Point(35, 290);
            this.dgvQuizzes.Size = new System.Drawing.Size(905, 320);
            this.dgvQuizzes.ReadOnly = true;
            this.dgvQuizzes.AllowUserToAddRows = false;
            this.dgvQuizzes.AllowUserToDeleteRows = false;
            this.dgvQuizzes.AutoSizeColumnsMode =
                System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvQuizzes.SelectionMode =
                System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvQuizzes.MultiSelect = false;
            this.dgvQuizzes.RowHeadersVisible = false;
            this.dgvQuizzes.BackgroundColor = System.Drawing.Color.White;

            // Add controls
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblQuizTitle);
            this.Controls.Add(this.txtTitle);
            this.Controls.Add(this.lblSubject);
            this.Controls.Add(this.cmbSubject);
            this.Controls.Add(this.lblDuration);
            this.Controls.Add(this.nudDuration);

            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnManageQuestions);

            this.Controls.Add(this.dgvQuizzes);

            ((System.ComponentModel.ISupportInitialize)(this.nudDuration)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvQuizzes)).EndInit();

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
