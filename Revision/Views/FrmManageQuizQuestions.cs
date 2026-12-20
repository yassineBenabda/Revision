
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Revision.Controllers;
using Revision.Models;

namespace Revision
{
    public partial class FrmManageQuizQuestions : Form
    {
        private readonly int quizId;

        private readonly QuizQuestionController questionController =
            new QuizQuestionController();

        private readonly QuizController quizController =
            new QuizController();

        public FrmManageQuizQuestions(int quizId)
        {
            InitializeComponent();

            this.quizId = quizId;
        }

        private void FrmManageQuizQuestions_Load(object sender, EventArgs e)
        {
            try
            {
                LoadQuizInformation();
                LoadAvailableQuestions();
                LoadQuizQuestions();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void LoadQuizInformation()
        {
            Quiz quiz = quizController.GetQuizById(quizId);

            lblQuizTitle.Text = quiz.Title;
            lblQuizSubject.Text = quiz.Subject != null
                ? quiz.Subject.Name
                : "Subject";

            bool isDraft = quiz.Status == Quiz.Draft;

            btnAdd.Enabled = isDraft;
            btnRemove.Enabled = isDraft;
            btnPublish.Enabled = isDraft;
        }

        private void LoadAvailableQuestions()
        {
            List<Question> questions =
                questionController.GetAvailableQuestions(quizId);

            dgvAvailableQuestions.DataSource = null;
            dgvAvailableQuestions.DataSource = questions;

            ConfigureQuestionGrid(dgvAvailableQuestions);
        }

        private void LoadQuizQuestions()
        {
            List<Question> questions =
                questionController.GetQuizQuestions(quizId);

            dgvQuizQuestions.DataSource = null;
            dgvQuizQuestions.DataSource = questions;

            ConfigureQuestionGrid(dgvQuizQuestions);
            lblQuestionCount.Text =
                "Questions in quiz: " + questions.Count;
        }

        private void ConfigureQuestionGrid(DataGridView grid)
        {
            if (grid.Columns["Subject"] != null)
                grid.Columns["Subject"].Visible = false;

            if (grid.Columns["QuestionId"] != null)
                grid.Columns["QuestionId"].HeaderText = "ID";

            if (grid.Columns["QuestionText"] != null)
                grid.Columns["QuestionText"].HeaderText = "Question";

            if (grid.Columns["OptionA"] != null)
                grid.Columns["OptionA"].Visible = false;

            if (grid.Columns["OptionB"] != null)
                grid.Columns["OptionB"].Visible = false;

            if (grid.Columns["OptionC"] != null)
                grid.Columns["OptionC"].Visible = false;

            if (grid.Columns["OptionD"] != null)
                grid.Columns["OptionD"].Visible = false;

            if (grid.Columns["CorrectAnswer"] != null)
                grid.Columns["CorrectAnswer"].Visible = false;

            if (grid.Columns["CreatedAt"] != null)
                grid.Columns["CreatedAt"].Visible = false;

            if (grid.Columns["SubjectId"] != null)
                grid.Columns["SubjectId"].Visible = false;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvAvailableQuestions.CurrentRow == null)
                {
                    MessageBox.Show("Please select a question.");
                    return;
                }

                Question question =
                    dgvAvailableQuestions.CurrentRow.DataBoundItem as Question;

                if (question == null)
                    return;

                questionController.AddQuestion(
                    quizId, question.QuestionId);

                LoadAvailableQuestions();
                LoadQuizQuestions();

                MessageBox.Show(
                    "Question added to quiz successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvQuizQuestions.CurrentRow == null)
                {
                    MessageBox.Show("Please select a question to remove.");
                    return;
                }

                Question question =
                    dgvQuizQuestions.CurrentRow.DataBoundItem as Question;

                if (question == null)
                    return;

                DialogResult result = MessageBox.Show(
                    "Remove this question from the quiz?",
                    "Confirm",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    return;

                questionController.RemoveQuestion(
                    quizId, question.QuestionId);

                LoadAvailableQuestions();
                LoadQuizQuestions();

                MessageBox.Show("Question removed successfully.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnPublish_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult result = MessageBox.Show(
                    "Are you sure you want to publish this quiz?",
                    "Publish Quiz",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    return;

                quizController.PublishQuiz(quizId);

                MessageBox.Show(
                    "Quiz published successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadQuizInformation();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Cannot Publish",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
