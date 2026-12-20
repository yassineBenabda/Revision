
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Revision.Models;
using Revision.Controllers;

namespace Revision
{
    public partial class FrmAvailableQuizzes : Form
    {
        private readonly StudentQuizController controller;

        public FrmAvailableQuizzes()
        {
            InitializeComponent();

            controller = new StudentQuizController();

            btnStartQuiz.Click += btnStartQuiz_Click;
            btnRefresh.Click += btnRefresh_Click;
            dgvQuizzes.CellClick += dgvQuizzes_CellClick;

            btnStartQuiz.Enabled = false;

            LoadQuizzes();
        }

        private void LoadQuizzes()
        {
            try
            {
                List<Quiz> quizzes = controller.GetPublishedQuizzes();

                // Bind data
                dgvQuizzes.DataSource = null;
                dgvQuizzes.AutoGenerateColumns = true;
                dgvQuizzes.DataSource = quizzes;

                // Hide unnecessary columns
                if (dgvQuizzes.Columns["QuizId"] != null)
                    dgvQuizzes.Columns["QuizId"].Visible = false;

                if (dgvQuizzes.Columns["Subject"] != null)
                    dgvQuizzes.Columns["Subject"].Visible = false;

                if (dgvQuizzes.Columns["SubjectId"] != null)
                    dgvQuizzes.Columns["SubjectId"].Visible = false;

                if (dgvQuizzes.Columns["Status"] != null)
                    dgvQuizzes.Columns["Status"].Visible = false;

                if (dgvQuizzes.Columns["CreatedAt"] != null)
                    dgvQuizzes.Columns["CreatedAt"].Visible = false;

                // Configure visible columns
                if (dgvQuizzes.Columns["Title"] != null)
                    dgvQuizzes.Columns["Title"].HeaderText = "Quiz";

                if (dgvQuizzes.Columns["SubjectName"] != null)
                    dgvQuizzes.Columns["SubjectName"].HeaderText = "Matière";

                if (dgvQuizzes.Columns["DurationMinutes"] != null)
                    dgvQuizzes.Columns["DurationMinutes"].HeaderText = "Durée (minutes)";

                // Update information label
                if (quizzes.Count == 0)
                {
                    lblInfo.Text = "Aucun quiz disponible pour le moment.";
                }
                else
                {
                    lblInfo.Text = "Sélectionnez un quiz pour commencer.";
                }

                btnStartQuiz.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur lors du chargement des quiz : " + ex.Message,
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void dgvQuizzes_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                btnStartQuiz.Enabled = true;
            }
        }

        private void btnStartQuiz_Click(object sender, EventArgs e)
        {
            if (dgvQuizzes.CurrentRow == null)
            {
                MessageBox.Show("Veuillez sélectionner un quiz.");
                return;
            }

            Quiz selectedQuiz =
                dgvQuizzes.CurrentRow.DataBoundItem as Quiz;

            if (selectedQuiz == null)
            {
                MessageBox.Show("Quiz invalide.");
                return;
            }

            DialogResult confirmation = MessageBox.Show(
                "Voulez-vous commencer le quiz : " +
                selectedQuiz.Title + " ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmation != DialogResult.Yes)
                return;

            try
            {
                using (FrmTakeQuiz form = new FrmTakeQuiz(selectedQuiz))
                {
                    form.ShowDialog();
                }

                LoadQuizzes();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadQuizzes();
        }
    }
}
