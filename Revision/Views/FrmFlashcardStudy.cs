
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Revision.Controllers;
using Revision.Models;

namespace Revision
{
    public partial class FrmFlashcardStudy : Form
    {
        private FlashcardController controller;
        private List<Flashcard> flashcards;
        private int currentIndex;

        private ComboBox cmbSubjects;
        private Label lblProgress;
        private Label lblFront;
        private Label lblBack;
        private Button btnReveal;
        private Button btnPrevious;
        private Button btnNext;

        public FrmFlashcardStudy()
        {
            InitializeComponent();

            controller = new FlashcardController();
            flashcards = new List<Flashcard>();
            currentIndex = 0;

            InitializeInterface();
            LoadSubjects();
        }

        private void InitializeInterface()
        {
            this.Text = "Révision des Flashcards";
            this.Size = new Size(750, 550);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lblTitle = new Label
            {
                Text = "Réviser les flashcards",
                Font = new Font("Arial", 18, FontStyle.Bold),
                Location = new Point(30, 20),
                AutoSize = true
            };

            cmbSubjects = new ComboBox
            {
                Location = new Point(30, 80),
                Width = 300,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            cmbSubjects.SelectedIndexChanged += cmbSubjects_SelectedIndexChanged;

            lblProgress = new Label
            {
                Location = new Point(30, 130),
                AutoSize = true,
                Font = new Font("Arial", 10, FontStyle.Bold)
            };

            lblFront = new Label
            {
                Location = new Point(50, 180),
                Size = new Size(630, 90),
                BorderStyle = BorderStyle.FixedSingle,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Arial", 14, FontStyle.Bold)
            };

            lblBack = new Label
            {
                Location = new Point(50, 290),
                Size = new Size(630, 70),
                BorderStyle = BorderStyle.FixedSingle,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Arial", 12),
                Visible = false
            };

            btnReveal = new Button
            {
                Text = "Révéler la réponse",
                Location = new Point(270, 380),
                Size = new Size(180, 40)
            };
            btnReveal.Click += btnReveal_Click;

            btnPrevious = new Button
            {
                Text = "Précédent",
                Location = new Point(180, 450),
                Size = new Size(120, 35)
            };
            btnPrevious.Click += btnPrevious_Click;

            btnNext = new Button
            {
                Text = "Suivant",
                Location = new Point(420, 450),
                Size = new Size(120, 35)
            };
            btnNext.Click += btnNext_Click;

            this.Controls.AddRange(new Control[]
            {
                lblTitle, cmbSubjects, lblProgress,
                lblFront, lblBack, btnReveal,
                btnPrevious, btnNext
            });
        }

        private void LoadSubjects()
        {
            try
            {
                List<Subject> subjects = controller.GetAvailableSubjects();

                cmbSubjects.DataSource = subjects;
                cmbSubjects.DisplayMember = "Name";
                cmbSubjects.ValueMember = "SubjectId";

                if (subjects.Count == 0)
                    MessageBox.Show("Aucune matière disponible.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur");
            }
        }

        private void cmbSubjects_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            Subject subject = cmbSubjects.SelectedItem as Subject;

            if (subject == null)
                return;

            try
            {
                flashcards = controller.GetFlashcardsBySubject(
                    subject.SubjectId);

                currentIndex = 0;
                DisplayFlashcard();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur");
            }
        }

        private void DisplayFlashcard()
        {
            if (flashcards == null || flashcards.Count == 0)
            {
                lblFront.Text = "Aucune flashcard disponible.";
                lblBack.Text = "";
                lblProgress.Text = "0 / 0";

                lblBack.Visible = false;
                btnReveal.Enabled = false;
                btnPrevious.Enabled = false;
                btnNext.Enabled = false;
                return;
            }

            Flashcard card = flashcards[currentIndex];

            lblFront.Text = card.Front;
            lblBack.Text = card.Back;
            lblBack.Visible = false;

            lblProgress.Text =
                "Flashcard " + (currentIndex + 1) +
                " / " + flashcards.Count;

            btnReveal.Enabled = true;
            btnPrevious.Enabled = currentIndex > 0;
            btnNext.Enabled = currentIndex < flashcards.Count - 1;

            btnReveal.Text = "Révéler la réponse";
        }

        private void btnReveal_Click(object sender, EventArgs e)
        {
            lblBack.Visible = true;
            btnReveal.Text = "Réponse affichée";
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (currentIndex > 0)
            {
                currentIndex--;
                DisplayFlashcard();
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (currentIndex < flashcards.Count - 1)
            {
                currentIndex++;
                DisplayFlashcard();
            }
        }
    }
}
