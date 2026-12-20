
using System;
using System.Collections.Generic;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using Revision.Controllers;
using Revision.Models;

namespace Revision
{
    public partial class FrmFlashcardsManage : Form
    {
        private readonly FlashcardController controller;

        private ComboBox cmbSubjects;
        private TextBox txtFront;
        private TextBox txtBack;
        private DataGridView dgvFlashcards;

        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private Button btnRefresh;
        private Button btnClose;

        private List<Flashcard> flashcards;

        public FrmFlashcardsManage()
        {
            InitializeComponent();

            controller = new FlashcardController();
            flashcards = new List<Flashcard>();

            InitializeInterface();
            LoadSubjects();
        }

        private void InitializeInterface()
        {
            Text = "Gestion des Flashcards";
            Size = new Size(1000, 700);
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(850, 600);

            Label lblTitle = new Label
            {
                Text = "Gestion des Flashcards",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Location = new Point(25, 20),
                AutoSize = true
            };

            Label lblSubject = new Label
            {
                Text = "Matière :",
                Location = new Point(30, 85),
                AutoSize = true
            };

            cmbSubjects = new ComboBox
            {
                Location = new Point(120, 80),
                Width = 300,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            cmbSubjects.SelectedIndexChanged += cmbSubjects_SelectedIndexChanged;

            Label lblFront = new Label
            {
                Text = "Recto :",
                Location = new Point(30, 135),
                AutoSize = true
            };

            txtFront = new TextBox
            {
                Location = new Point(120, 130),
                Width = 800,
                MaxLength = 500
            };

            Label lblBack = new Label
            {
                Text = "Verso :",
                Location = new Point(30, 185),
                AutoSize = true
            };

            txtBack = new TextBox
            {
                Location = new Point(120, 180),
                Width = 800,
                Height = 80,
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                MaxLength = 1000
            };

            btnAdd = CreateButton("Ajouter", 30, 285);
            btnUpdate = CreateButton("Modifier", 145, 285);
            btnDelete = CreateButton("Supprimer", 260, 285);
            btnClear = CreateButton("Vider", 375, 285);
            btnRefresh = CreateButton("Actualiser", 490, 285);
            btnClose = CreateButton("Fermer", 605, 285);

            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            btnRefresh.Click += btnRefresh_Click;
            btnClose.Click += (s, e) => Close();

            dgvFlashcards = new DataGridView
            {
                Location = new Point(30, 345),
                Size = new Size(910, 280),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoGenerateColumns = false
            };

            dgvFlashcards.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "FlashcardId",
                DataPropertyName = "FlashcardId",
                HeaderText = "ID",
                FillWeight = 10
            });

            dgvFlashcards.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Front",
                DataPropertyName = "Front",
                HeaderText = "Recto",
                FillWeight = 40
            });

            dgvFlashcards.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Back",
                DataPropertyName = "Back",
                HeaderText = "Verso",
                FillWeight = 50
            });

            dgvFlashcards.CellClick += dgvFlashcards_CellClick;

            Controls.AddRange(new Control[]
            {
                lblTitle, lblSubject, cmbSubjects,
                lblFront, txtFront, lblBack, txtBack,
                btnAdd, btnUpdate, btnDelete,
                btnClear, btnRefresh, btnClose,
                dgvFlashcards
            });

            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
        }

        private Button CreateButton(string text, int x, int y)
        {
            return new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(105, 35)
            };
        }

        // =========================================
        // LOAD TEACHER SUBJECTS
        // =========================================
        private void LoadSubjects()
        {
            try
            {
                List<Subject> subjects = controller.GetMySubjects();

                cmbSubjects.DataSource = null;
                cmbSubjects.DisplayMember = "Name";
                cmbSubjects.ValueMember = "SubjectId";
                cmbSubjects.DataSource = subjects;

                if (subjects.Count == 0)
                {
                    MessageBox.Show("Aucune matière ne vous est affectée.");
                    return;
                }

                cmbSubjects.SelectedIndex = 0;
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

        // =========================================
        // LOAD FLASHCARDS
        // =========================================
        private void LoadFlashcards()
        {
            if (cmbSubjects.SelectedValue == null ||
                !(cmbSubjects.SelectedValue is int))
                return;

            try
            {
                int subjectId = (int)cmbSubjects.SelectedValue;

                flashcards = controller.GetMyFlashcards()
                    .Where(f => f.SubjectId == subjectId)
                    .ToList();

                dgvFlashcards.DataSource = null;
                dgvFlashcards.DataSource = flashcards;

                ClearFields();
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

        private void cmbSubjects_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            LoadFlashcards();
        }

        // =========================================
        // ADD
        // =========================================
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbSubjects.SelectedValue == null ||
                    !(cmbSubjects.SelectedValue is int))
                {
                    MessageBox.Show("Veuillez sélectionner une matière.");
                    return;
                }

                Flashcard flashcard = new Flashcard
                {
                    Front = txtFront.Text.Trim(),
                    Back = txtBack.Text.Trim(),
                    SubjectId = (int)cmbSubjects.SelectedValue
                };

                controller.AddFlashcard(flashcard);

                MessageBox.Show("Flashcard ajoutée avec succès.");

                LoadFlashcards();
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

        // =========================================
        // SELECT ROW
        // =========================================
        private void dgvFlashcards_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            Flashcard selected =
                dgvFlashcards.Rows[e.RowIndex].DataBoundItem as Flashcard;

            if (selected == null)
                return;

            txtFront.Text = selected.Front;
            txtBack.Text = selected.Back;

            btnUpdate.Enabled = true;
            btnDelete.Enabled = true;
        }

        // =========================================
        // UPDATE
        // =========================================
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvFlashcards.CurrentRow == null)
            {
                MessageBox.Show("Veuillez sélectionner une flashcard.");
                return;
            }

            Flashcard selected =
                dgvFlashcards.CurrentRow.DataBoundItem as Flashcard;

            if (selected == null)
                return;

            try
            {
                selected.Front = txtFront.Text.Trim();
                selected.Back = txtBack.Text.Trim();

                controller.UpdateFlashcard(selected);

                MessageBox.Show("Flashcard modifiée avec succès.");

                LoadFlashcards();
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

        // =========================================
        // DELETE
        // =========================================
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvFlashcards.CurrentRow == null)
            {
                MessageBox.Show("Veuillez sélectionner une flashcard.");
                return;
            }

            Flashcard selected =
                dgvFlashcards.CurrentRow.DataBoundItem as Flashcard;

            if (selected == null)
                return;

            DialogResult result = MessageBox.Show(
                "Voulez-vous vraiment supprimer cette flashcard ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                controller.DeleteFlashcard(selected.FlashcardId);

                MessageBox.Show("Flashcard supprimée avec succès.");

                LoadFlashcards();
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

        // =========================================
        // CLEAR
        // =========================================
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtFront.Clear();
            txtBack.Clear();

            dgvFlashcards.ClearSelection();

            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
        }

        // =========================================
        // REFRESH
        // =========================================
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadFlashcards();
        }
    }
}
