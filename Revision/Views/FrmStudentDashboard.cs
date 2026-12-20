
using System;
using System.Windows.Forms;
using Revision.Models;
using Revision.Controllers;
using Revision.Repositories;

namespace Revision
{
    public partial class FrmStudentDashboard : Form
    {
        private readonly User currentUser;
        private readonly StudentRepository studentRepository;

        public FrmStudentDashboard(User user)
        {
            InitializeComponent();

            currentUser = user;
            studentRepository = new StudentRepository();

            lblWelcome.Text = "Bienvenue, " + currentUser.FullName;

            // Récupérer la classe de l'étudiant depuis la base de données
            lblClassName.Text = "Classe : " +
                studentRepository.GetClassNameByUserId(currentUser.Id);

            btnAvailableQuizzes.Click += btnAvailableQuizzes_Click;
            btnMyResults.Click += btnMyResults_Click;
            btnFlashcards.Click += btnFlashcards_Click;
            btnLogout.Click += btnLogout_Click;
        }

        private void btnAvailableQuizzes_Click(object sender, EventArgs e)
        {
            try
            {
                using (FrmAvailableQuizzes form = new FrmAvailableQuizzes())
                {
                    form.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMyResults_Click(object sender, EventArgs e)
        {
            try
            {
                using (FrmMyResults form = new FrmMyResults())
                {
                    form.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnFlashcards_Click(object sender, EventArgs e)
        {
            try
            {
                using (FrmFlashcardStudy form = new FrmFlashcardStudy())
                {
                    form.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            BaseController.EndSession();
            Close();
        }
    }
}
