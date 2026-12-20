
using Revision.Controllers;
using Revision.Models;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Windows.Forms;

namespace Revision
{
    public partial class FrmQuestionBank : Form
    {
        private readonly QuestionController questionController =
            new QuestionController();

        private int selectedQuestionId = 0;

        public FrmQuestionBank()
        {
            InitializeComponent();
        }

        private void FrmQuestionBank_Load(object sender, EventArgs e)
        {
            LoadSubjects();
            LoadQuestions();
            ClearFields();
        }

        private void LoadSubjects()
        {
            try
            {
                List<Subject> subjects =
                    questionController.GetMySubjects();

                cmbSubject.DataSource = subjects;
                cmbSubject.DisplayMember = "Name";
                cmbSubject.ValueMember = "SubjectId";
                cmbSubject.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void LoadQuestions()
        {
            try
            {
                dgvQuestions.DataSource =
                    questionController.GetMyQuestions();

                dgvQuestions.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;

                dgvQuestions.SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect;

                dgvQuestions.MultiSelect = false;
                dgvQuestions.ReadOnly = true;
                dgvQuestions.AllowUserToAddRows = false;
                dgvQuestions.RowHeadersVisible = false;

                if (dgvQuestions.Columns["Subject"] != null)
                    dgvQuestions.Columns["Subject"].Visible = false;

                if (dgvQuestions.Columns["CreatedAt"] != null)
                    dgvQuestions.Columns["CreatedAt"].HeaderText = "Created At";

                if (dgvQuestions.Columns["QuestionText"] != null)
                    dgvQuestions.Columns["QuestionText"].HeaderText = "Question";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbSubject.SelectedValue == null)
                {
                    MessageBox.Show("Please select a subject.");
                    return;
                }

                Question question = BuildQuestion();

                questionController.AddQuestion(question);

                MessageBox.Show(
                    "Question added successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                LoadQuestions();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedQuestionId == 0)
                {
                    MessageBox.Show("Please select a question.");
                    return;
                }

                if (cmbSubject.SelectedValue == null)
                {
                    MessageBox.Show("Please select a subject.");
                    return;
                }

                Question question = BuildQuestion();
                question.QuestionId = selectedQuestionId;

                bool updated =
                    questionController.UpdateQuestion(question);

                if (updated)
                {
                    MessageBox.Show("Question updated successfully!");
                    LoadQuestions();
                    ClearFields();
                }
                else
                {
                    MessageBox.Show("Question could not be updated.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedQuestionId == 0)
                {
                    MessageBox.Show("Please select a question.");
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this question?",
                    "Confirm deletion",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result != DialogResult.Yes)
                    return;

                bool deleted =
                    questionController.DeleteQuestion(selectedQuestionId);

                if (deleted)
                {
                    MessageBox.Show("Question deleted successfully!");
                    LoadQuestions();
                    ClearFields();
                }
                else
                {
                    MessageBox.Show("Question could not be deleted.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void dgvQuestions_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvQuestions.Rows[e.RowIndex];

            selectedQuestionId =
                Convert.ToInt32(row.Cells["QuestionId"].Value);

            txtQuestion.Text =
                Convert.ToString(row.Cells["QuestionText"].Value);

            txtOptionA.Text =
                Convert.ToString(row.Cells["OptionA"].Value);

            txtOptionB.Text =
                Convert.ToString(row.Cells["OptionB"].Value);

            txtOptionC.Text =
                Convert.ToString(row.Cells["OptionC"].Value);

            txtOptionD.Text =
                Convert.ToString(row.Cells["OptionD"].Value);

            cmbSubject.SelectedValue =
                Convert.ToInt32(row.Cells["SubjectId"].Value);

            string correctAnswer =
                Convert.ToString(row.Cells["CorrectAnswer"].Value);

            switch (correctAnswer)
            {
                case "A":
                    rbA.Checked = true;
                    break;
                case "B":
                    rbB.Checked = true;
                    break;
                case "C":
                    rbC.Checked = true;
                    break;
                case "D":
                    rbD.Checked = true;
                    break;
            }

            btnAdd.Enabled = false;
            btnUpdate.Enabled = true;
            btnDelete.Enabled = true;
        }

        private Question BuildQuestion()
        {
            string correctAnswer = "";

            if (rbA.Checked) correctAnswer = "A";
            else if (rbB.Checked) correctAnswer = "B";
            else if (rbC.Checked) correctAnswer = "C";
            else if (rbD.Checked) correctAnswer = "D";

            return new Question
            {
                SubjectId = Convert.ToInt32(cmbSubject.SelectedValue),
                QuestionText = txtQuestion.Text,
                OptionA = txtOptionA.Text,
                OptionB = txtOptionB.Text,
                OptionC = txtOptionC.Text,
                OptionD = txtOptionD.Text,
                CorrectAnswer = correctAnswer
            };
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            selectedQuestionId = 0;

            txtQuestion.Clear();
            txtOptionA.Clear();
            txtOptionB.Clear();
            txtOptionC.Clear();
            txtOptionD.Clear();

            cmbSubject.SelectedIndex = -1;

            rbA.Checked = false;
            rbB.Checked = false;
            rbC.Checked = false;
            rbD.Checked = false;

            btnAdd.Enabled = true;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;

            dgvQuestions.ClearSelection();
        }
    }
}
