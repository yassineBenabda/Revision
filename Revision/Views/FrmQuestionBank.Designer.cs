
namespace Revision
{
    partial class FrmQuestionBank
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubject;
        private System.Windows.Forms.Label lblQuestion;
        private System.Windows.Forms.Label lblOptionA;
        private System.Windows.Forms.Label lblOptionB;
        private System.Windows.Forms.Label lblOptionC;
        private System.Windows.Forms.Label lblOptionD;
        private System.Windows.Forms.Label lblCorrectAnswer;

        private System.Windows.Forms.ComboBox cmbSubject;
        private System.Windows.Forms.TextBox txtQuestion;
        private System.Windows.Forms.TextBox txtOptionA;
        private System.Windows.Forms.TextBox txtOptionB;
        private System.Windows.Forms.TextBox txtOptionC;
        private System.Windows.Forms.TextBox txtOptionD;

        private System.Windows.Forms.RadioButton rbA;
        private System.Windows.Forms.RadioButton rbB;
        private System.Windows.Forms.RadioButton rbC;
        private System.Windows.Forms.RadioButton rbD;

        private System.Windows.Forms.DataGridView dgvQuestions;

        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubject = new System.Windows.Forms.Label();
            this.lblQuestion = new System.Windows.Forms.Label();
            this.lblOptionA = new System.Windows.Forms.Label();
            this.lblOptionB = new System.Windows.Forms.Label();
            this.lblOptionC = new System.Windows.Forms.Label();
            this.lblOptionD = new System.Windows.Forms.Label();
            this.lblCorrectAnswer = new System.Windows.Forms.Label();

            this.cmbSubject = new System.Windows.Forms.ComboBox();
            this.txtQuestion = new System.Windows.Forms.TextBox();
            this.txtOptionA = new System.Windows.Forms.TextBox();
            this.txtOptionB = new System.Windows.Forms.TextBox();
            this.txtOptionC = new System.Windows.Forms.TextBox();
            this.txtOptionD = new System.Windows.Forms.TextBox();

            this.rbA = new System.Windows.Forms.RadioButton();
            this.rbB = new System.Windows.Forms.RadioButton();
            this.rbC = new System.Windows.Forms.RadioButton();
            this.rbD = new System.Windows.Forms.RadioButton();

            this.dgvQuestions = new System.Windows.Forms.DataGridView();

            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvQuestions)).BeginInit();
            this.SuspendLayout();

            // Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 850);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Question Bank";
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.Load += new System.EventHandler(this.FrmQuestionBank_Load);

            // Main title
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font(
                "Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblTitle.Location = new System.Drawing.Point(30, 20);
            this.lblTitle.Text = "Question Bank";

            // Subject
            this.lblSubject.AutoSize = true;
            this.lblSubject.Location = new System.Drawing.Point(35, 85);
            this.lblSubject.Text = "Subject";

            this.cmbSubject.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSubject.Location = new System.Drawing.Point(160, 80);
            this.cmbSubject.Size = new System.Drawing.Size(300, 28);

            // Question
            this.lblQuestion.AutoSize = true;
            this.lblQuestion.Location = new System.Drawing.Point(35, 130);
            this.lblQuestion.Text = "Question";

            this.txtQuestion.Location = new System.Drawing.Point(160, 125);
            this.txtQuestion.Size = new System.Drawing.Size(800, 27);
            this.txtQuestion.Multiline = true;
            this.txtQuestion.Height = 55;
            this.txtQuestion.ScrollBars =
                System.Windows.Forms.ScrollBars.Vertical;

            // Option A
            this.lblOptionA.AutoSize = true;
            this.lblOptionA.Location = new System.Drawing.Point(35, 205);
            this.lblOptionA.Text = "Option A";

            this.txtOptionA.Location = new System.Drawing.Point(160, 200);
            this.txtOptionA.Size = new System.Drawing.Size(350, 27);

            // Option B
            this.lblOptionB.AutoSize = true;
            this.lblOptionB.Location = new System.Drawing.Point(550, 205);
            this.lblOptionB.Text = "Option B";

            this.txtOptionB.Location = new System.Drawing.Point(650, 200);
            this.txtOptionB.Size = new System.Drawing.Size(350, 27);

            // Option C
            this.lblOptionC.AutoSize = true;
            this.lblOptionC.Location = new System.Drawing.Point(35, 250);
            this.lblOptionC.Text = "Option C";

            this.txtOptionC.Location = new System.Drawing.Point(160, 245);
            this.txtOptionC.Size = new System.Drawing.Size(350, 27);

            // Option D
            this.lblOptionD.AutoSize = true;
            this.lblOptionD.Location = new System.Drawing.Point(550, 250);
            this.lblOptionD.Text = "Option D";

            this.txtOptionD.Location = new System.Drawing.Point(650, 245);
            this.txtOptionD.Size = new System.Drawing.Size(350, 27);

            // Correct answer label
            this.lblCorrectAnswer.AutoSize = true;
            this.lblCorrectAnswer.Location = new System.Drawing.Point(35, 300);
            this.lblCorrectAnswer.Text = "Correct answer";

            // Radio buttons
            this.rbA.Text = "A";
            this.rbA.Location = new System.Drawing.Point(160, 295);
            this.rbA.AutoSize = true;

            this.rbB.Text = "B";
            this.rbB.Location = new System.Drawing.Point(220, 295);
            this.rbB.AutoSize = true;

            this.rbC.Text = "C";
            this.rbC.Location = new System.Drawing.Point(280, 295);
            this.rbC.AutoSize = true;

            this.rbD.Text = "D";
            this.rbD.Location = new System.Drawing.Point(340, 295);
            this.rbD.AutoSize = true;

            // Add button
            this.btnAdd.Text = "Add Question";
            this.btnAdd.Location = new System.Drawing.Point(160, 345);
            this.btnAdd.Size = new System.Drawing.Size(150, 40);
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Click +=
                new System.EventHandler(this.btnAdd_Click);

            // Update button
            this.btnUpdate.Text = "Update";
            this.btnUpdate.Location = new System.Drawing.Point(330, 345);
            this.btnUpdate.Size = new System.Drawing.Size(130, 40);
            this.btnUpdate.Enabled = false;
            this.btnUpdate.Click +=
                new System.EventHandler(this.btnUpdate_Click);

            // Delete button
            this.btnDelete.Text = "Delete";
            this.btnDelete.Location = new System.Drawing.Point(480, 345);
            this.btnDelete.Size = new System.Drawing.Size(130, 40);
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Enabled = false;
            this.btnDelete.Click +=
                new System.EventHandler(this.btnDelete_Click);

            // Clear button
            this.btnClear.Text = "Clear";
            this.btnClear.Location = new System.Drawing.Point(630, 345);
            this.btnClear.Size = new System.Drawing.Size(130, 40);
            this.btnClear.Click +=
                new System.EventHandler(this.btnClear_Click);

            // Questions grid
            this.dgvQuestions.Location = new System.Drawing.Point(35, 420);
            this.dgvQuestions.Size = new System.Drawing.Size(1025, 380);
            this.dgvQuestions.BackgroundColor = System.Drawing.Color.White;
            this.dgvQuestions.BorderStyle =
                System.Windows.Forms.BorderStyle.None;
            this.dgvQuestions.AutoSizeColumnsMode =
                System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvQuestions.SelectionMode =
                System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvQuestions.MultiSelect = false;
            this.dgvQuestions.ReadOnly = true;
            this.dgvQuestions.AllowUserToAddRows = false;
            this.dgvQuestions.RowHeadersVisible = false;
            this.dgvQuestions.CellClick +=
                new System.Windows.Forms.DataGridViewCellEventHandler(
                    this.dgvQuestions_CellClick);

            // Add controls
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSubject);
            this.Controls.Add(this.cmbSubject);
            this.Controls.Add(this.lblQuestion);
            this.Controls.Add(this.txtQuestion);
            this.Controls.Add(this.lblOptionA);
            this.Controls.Add(this.txtOptionA);
            this.Controls.Add(this.lblOptionB);
            this.Controls.Add(this.txtOptionB);
            this.Controls.Add(this.lblOptionC);
            this.Controls.Add(this.txtOptionC);
            this.Controls.Add(this.lblOptionD);
            this.Controls.Add(this.txtOptionD);
            this.Controls.Add(this.lblCorrectAnswer);
            this.Controls.Add(this.rbA);
            this.Controls.Add(this.rbB);
            this.Controls.Add(this.rbC);
            this.Controls.Add(this.rbD);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.dgvQuestions);

            ((System.ComponentModel.ISupportInitialize)(this.dgvQuestions)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
