
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Revision.Controllers;
using Revision.Models;

namespace Revision
{
    public partial class FrmManageQuizzes : Form
    {
        private readonly QuizController quizController;
        private int selectedQuizId = 0;

        public FrmManageQuizzes()
        {
            InitializeComponent();

            quizController = new QuizController();

            // Événements
            this.Load += FrmManageQuizzes_Load;
            dgvQuizzes.CellClick += dgvQuizzes_CellClick;

            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            btnManageQuestions.Click += btnManageQuestions_Click;

            btnManageQuestions.Enabled = false;
        }

        private void FrmManageQuizzes_Load(object sender, EventArgs e)
        {
            LoadSubjects();
            LoadQuizzes();
        }

        private void LoadSubjects()
        {
            try
            {
                List<Subject> subjects = quizController.GetMySubjects();

                cmbSubject.DataSource = null;
                cmbSubject.DataSource = subjects;
                cmbSubject.DisplayMember = "Name";
                cmbSubject.ValueMember = "SubjectId";
                cmbSubject.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading subjects: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void LoadQuizzes()
        {
            try
            {
                List<Quiz> quizzes = quizController.GetMyQuizzes();

                dgvQuizzes.DataSource = null;
                dgvQuizzes.DataSource = quizzes;

                ConfigureQuizGrid();

                selectedQuizId = 0;
                btnManageQuestions.Enabled = false;
                btnUpdate.Enabled = false;
                btnDelete.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading quizzes: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ConfigureQuizGrid()
        {
            if (dgvQuizzes.Columns.Contains("Subject"))
                dgvQuizzes.Columns["Subject"].Visible = false;

            if (dgvQuizzes.Columns.Contains("QuizId"))
                dgvQuizzes.Columns["QuizId"].HeaderText = "ID";

            if (dgvQuizzes.Columns.Contains("Title"))
                dgvQuizzes.Columns["Title"].HeaderText = "Quiz Title";

            if (dgvQuizzes.Columns.Contains("SubjectId"))
                dgvQuizzes.Columns["SubjectId"].Visible = false;

            if (dgvQuizzes.Columns.Contains("DurationMinutes"))
                dgvQuizzes.Columns["DurationMinutes"].HeaderText = "Duration (min)";

            if (dgvQuizzes.Columns.Contains("Status"))
                dgvQuizzes.Columns["Status"].HeaderText = "Status";

            if (dgvQuizzes.Columns.Contains("CreatedAt"))
                dgvQuizzes.Columns["CreatedAt"].HeaderText = "Created At";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateInputs())
                    return;

                Quiz quiz = new Quiz
                {
                    Title = txtTitle.Text.Trim(),
                    SubjectId = Convert.ToInt32(cmbSubject.SelectedValue),
                    DurationMinutes = Convert.ToInt32(nudDuration.Value)
                };

                quizController.CreateQuiz(quiz);

                MessageBox.Show(
                    "Quiz added successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                ClearFields();
                LoadQuizzes();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error adding quiz: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedQuizId <= 0)
                {
                    MessageBox.Show("Please select a quiz first.");
                    return;
                }

                if (!ValidateInputs())
                    return;

                Quiz quiz = new Quiz
                {
                    QuizId = selectedQuizId,
                    Title = txtTitle.Text.Trim(),
                    SubjectId = Convert.ToInt32(cmbSubject.SelectedValue),
                    DurationMinutes = Convert.ToInt32(nudDuration.Value)
                };

                quizController.UpdateQuiz(quiz);

                MessageBox.Show(
                    "Quiz updated successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                ClearFields();
                LoadQuizzes();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error updating quiz: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedQuizId <= 0)
                {
                    MessageBox.Show("Please select a quiz first.");
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this quiz?",
                    "Confirmation",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result != DialogResult.Yes)
                    return;

                quizController.DeleteQuiz(selectedQuizId);

                MessageBox.Show(
                    "Quiz deleted successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                ClearFields();
                LoadQuizzes();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error deleting quiz: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void dgvQuizzes_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            Quiz quiz = dgvQuizzes.Rows[e.RowIndex].DataBoundItem as Quiz;

            if (quiz == null)
                return;

            selectedQuizId = quiz.QuizId;

            txtTitle.Text = quiz.Title;
            cmbSubject.SelectedValue = quiz.SubjectId;

            nudDuration.Value = Math.Max(
                nudDuration.Minimum,
                Math.Min(nudDuration.Maximum, quiz.DurationMinutes));

            bool isDraft = quiz.Status == Quiz.Draft;

            // Un quiz publié ne peut plus être modifié ou supprimé.
            btnUpdate.Enabled = isDraft;
            btnDelete.Enabled = isDraft;

            // Les questions peuvent être consultées même après publication.
            btnManageQuestions.Enabled = true;
        }

        private void btnManageQuestions_Click(object sender, EventArgs e)
        {
            if (selectedQuizId <= 0)
            {
                MessageBox.Show("Please select a quiz first.");
                return;
            }

            using (FrmManageQuizQuestions form =
                   new FrmManageQuizQuestions(selectedQuizId))
            {
                form.ShowDialog();
            }

            LoadQuizzes();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtTitle.Clear();
            cmbSubject.SelectedIndex = -1;
            nudDuration.Value = nudDuration.Minimum;

            selectedQuizId = 0;

            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
            btnManageQuestions.Enabled = false;

            dgvQuizzes.ClearSelection();
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Please enter the quiz title.");
                txtTitle.Focus();
                return false;
            }

            if (cmbSubject.SelectedValue == null)
            {
                MessageBox.Show("Please select a subject.");
                cmbSubject.Focus();
                return false;
            }

            if (nudDuration.Value <= 0)
            {
                MessageBox.Show("Duration must be greater than zero.");
                nudDuration.Focus();
                return false;
            }

            return true;
        }
    }
}
