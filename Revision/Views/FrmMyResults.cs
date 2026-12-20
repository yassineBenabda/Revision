
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Revision.Models;
using Revision.Controllers;

namespace Revision
{
    public partial class FrmMyResults : Form
    {
        private readonly QuizAttemptController controller;

        public FrmMyResults()
        {
            InitializeComponent();

            controller = new QuizAttemptController();

            btnRefresh.Click += btnRefresh_Click;
            btnClose.Click += btnClose_Click;

            LoadResults();
        }

        private void LoadResults()
        {
            try
            {
                List<QuizAttempt> results = controller.GetMyResults();

                dgvResults.DataSource = null;
                dgvResults.Rows.Clear();
                dgvResults.Columns.Clear();

                dgvResults.Columns.Add("QuizTitle", "Quiz");
                dgvResults.Columns.Add("SubjectName", "Matière");
                dgvResults.Columns.Add("Score", "Note / 100");
                dgvResults.Columns.Add("TotalQuestions", "Questions");
                dgvResults.Columns.Add("StartedAt", "Date de début");
                dgvResults.Columns.Add("SubmittedAt", "Date de soumission");
                dgvResults.Columns.Add("Status", "Statut");

                foreach (QuizAttempt attempt in results)
                {
                    string quizTitle = attempt.Quiz != null
                        ? attempt.Quiz.Title
                        : "";

                    string subjectName =
                        attempt.Quiz != null &&
                        attempt.Quiz.Subject != null
                            ? attempt.Quiz.Subject.Name
                            : "";

                    string submittedAt =
                        attempt.SubmittedAt.HasValue
                            ? attempt.SubmittedAt.Value.ToString("dd/MM/yyyy HH:mm")
                            : "-";

                    string status =
                        attempt.Status == QuizAttempt.Submitted
                            ? "Terminé"
                            : "En cours";

                    dgvResults.Rows.Add(
                        quizTitle,
                        subjectName,
                        attempt.Score.ToString("0.00"),
                        attempt.TotalQuestions,
                        attempt.StartedAt.ToString("dd/MM/yyyy HH:mm"),
                        submittedAt,
                        status
                    );
                }

                lblInfo.Text = results.Count == 0
                    ? "Vous n'avez encore passé aucun quiz."
                    : results.Count + " tentative(s) trouvée(s).";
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
            LoadResults();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
