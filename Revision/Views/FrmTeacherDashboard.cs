
using System;
using System.Windows.Forms;
using Revision.Models;

namespace Revision
{
    public partial class FrmTeacherDashboard : Form
    {
        private readonly User teacher;

        public FrmTeacherDashboard(User teacher)
        {
            if (teacher == null)
                throw new ArgumentNullException(nameof(teacher));

            this.teacher = teacher;

            InitializeComponent();

            lblTeacherName.Text = teacher.FullName;

            btnFlashcards.Click += btnFlashcards_Click;
        }

        private void btnQuestions_Click(object sender, EventArgs e)
        {
            using (FrmQuestionBank form = new FrmQuestionBank())
            {
                form.ShowDialog();
            }
        }

        private void btnQuizzes_Click(object sender, EventArgs e)
        {
            using (FrmManageQuizzes form = new FrmManageQuizzes())
            {
                form.ShowDialog();
            }
        }

        private void btnFlashcards_Click(object sender, EventArgs e)
        {
            using (FrmFlashcardsManage form = new FrmFlashcardsManage())
            {
                form.ShowDialog();
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to logout?",
                "Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}
