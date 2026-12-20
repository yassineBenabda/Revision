
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Revision.Models;
using Revision.Controllers;

namespace Revision
{
    public partial class FrmTakeQuiz : Form
    {
        private readonly Quiz selectedQuiz;
        private readonly StudentQuizController controller;
        private readonly QuizAttempt attempt;

        private List<StudentQuizQuestion> questions;
        private Dictionary<int, string> answers;

        private int currentQuestionIndex;
        private int remainingSeconds;

        private System.Windows.Forms.Timer quizTimer;

        public FrmTakeQuiz(Quiz quiz)
        {
            InitializeComponent();

            selectedQuiz = quiz;
            controller = new StudentQuizController();
            answers = new Dictionary<int, string>();

            currentQuestionIndex = 0;

            // Charger les questions avant de démarrer la tentative
            questions = controller.GetQuestions(selectedQuiz.QuizId);

            if (questions.Count == 0)
                throw new Exception("Ce quiz ne contient aucune question.");

            // Démarrer la tentative
            attempt = controller.StartQuiz(selectedQuiz.QuizId);

            remainingSeconds = selectedQuiz.DurationMinutes * 60;

            lblQuizTitle.Text = selectedQuiz.Title;

            quizTimer = new System.Windows.Forms.Timer();
            quizTimer.Interval = 1000;
            quizTimer.Tick += QuizTimer_Tick;

            DisplayQuestion();
            UpdateTimer();

            quizTimer.Start();
        }

        private void DisplayQuestion()
        {
            if (questions == null || questions.Count == 0)
                return;

            StudentQuizQuestion question =
                questions[currentQuestionIndex];

            lblQuestionNumber.Text =
                "Question " + (currentQuestionIndex + 1) +
                " / " + questions.Count;

            lblQuestion.Text = question.QuestionText;

            rbOptionA.Text = "A. " + question.OptionA;
            rbOptionB.Text = "B. " + question.OptionB;
            rbOptionC.Text = "C. " + question.OptionC;
            rbOptionD.Text = "D. " + question.OptionD;

            rbOptionA.Checked = false;
            rbOptionB.Checked = false;
            rbOptionC.Checked = false;
            rbOptionD.Checked = false;

            string selectedAnswer;

            if (answers.TryGetValue(
                question.QuestionId, out selectedAnswer))
            {
                switch (selectedAnswer)
                {
                    case "A":
                        rbOptionA.Checked = true;
                        break;

                    case "B":
                        rbOptionB.Checked = true;
                        break;

                    case "C":
                        rbOptionC.Checked = true;
                        break;

                    case "D":
                        rbOptionD.Checked = true;
                        break;
                }
            }

            btnPrevious.Enabled = currentQuestionIndex > 0;

            btnNext.Text =
                currentQuestionIndex == questions.Count - 1
                    ? "Dernière question"
                    : "Question suivante";
        }

        private void SaveCurrentAnswer()
        {
            StudentQuizQuestion question =
                questions[currentQuestionIndex];

            string selectedAnswer = null;

            if (rbOptionA.Checked)
                selectedAnswer = "A";
            else if (rbOptionB.Checked)
                selectedAnswer = "B";
            else if (rbOptionC.Checked)
                selectedAnswer = "C";
            else if (rbOptionD.Checked)
                selectedAnswer = "D";

            if (selectedAnswer != null)
                answers[question.QuestionId] = selectedAnswer;
            else
                answers.Remove(question.QuestionId);
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            SaveCurrentAnswer();

            if (currentQuestionIndex < questions.Count - 1)
            {
                currentQuestionIndex++;
                DisplayQuestion();
            }
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            SaveCurrentAnswer();

            if (currentQuestionIndex > 0)
            {
                currentQuestionIndex--;
                DisplayQuestion();
            }
        }

        private void QuizTimer_Tick(object sender, EventArgs e)
        {
            remainingSeconds--;

            UpdateTimer();

            if (remainingSeconds <= 0)
            {
                quizTimer.Stop();

                MessageBox.Show(
                    "Le temps est écoulé. Votre quiz sera soumis automatiquement.",
                    "Temps écoulé",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                SubmitQuiz();
            }
        }

        private void UpdateTimer()
        {
            int minutes = remainingSeconds / 60;
            int seconds = remainingSeconds % 60;

            lblTimer.Text = string.Format(
                "Temps restant : {0:00}:{1:00}",
                minutes,
                seconds);
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            SaveCurrentAnswer();

            int unanswered = questions.Count - answers.Count;

            string message =
                "Voulez-vous vraiment soumettre votre quiz ?";

            if (unanswered > 0)
            {
                message += "\n\nIl reste " + unanswered +
                           " question(s) sans réponse.";
            }

            DialogResult result = MessageBox.Show(
                message,
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
                SubmitQuiz();
        }

        private void SubmitQuiz()
        {
            try
            {
                quizTimer.Stop();

                QuizAttempt result = controller.SubmitQuiz(
                    attempt.AttemptId,
                    answers);

                MessageBox.Show(
                    "Quiz soumis avec succès !\n\n" +
                    "Votre note : " + result.Score + " / 100\n" +
                    "Questions : " + result.TotalQuestions,
                    "Résultat",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                btnSubmit.Enabled = false;

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Erreur de soumission",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                if (remainingSeconds > 0)
                    quizTimer.Start();
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (quizTimer != null)
            {
                quizTimer.Stop();
                quizTimer.Dispose();
            }

            base.OnFormClosed(e);
        }
    }
}
