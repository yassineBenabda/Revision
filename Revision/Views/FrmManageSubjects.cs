
using System;
using System.Linq;
using System.Windows.Forms;
using Revision.Controllers;
using Revision.Models;

namespace Revision
{
    public partial class FrmManageSubjects : Form
    {
        private readonly SubjectController controller =
            new SubjectController();

        private int selectedSubjectId = 0;

        public FrmManageSubjects()
        {
            InitializeComponent();

            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            btnBack.Click += btnBack_Click;

            dgvSubjects.CellClick += dgvSubjects_CellClick;

            LoadTeachers();
            LoadSubjects();
        }

        // Load teachers into ComboBox
        private void LoadTeachers()
        {
            try
            {
                cmbTeachers.DataSource = controller.GetAllTeachers()
                    .Select(t => new
                    {
                        t.TeacherId,
                        TeacherName = t.FullName
                    })
                    .ToList();

                cmbTeachers.DisplayMember = "TeacherName";
                cmbTeachers.ValueMember = "TeacherId";
                cmbTeachers.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading teachers: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Load subjects into DataGridView
        private void LoadSubjects()
        {
            try
            {
                dgvSubjects.DataSource = controller.GetAllSubjects()
                    .Select(s => new
                    {
                        s.SubjectId,
                        s.Name,
                        s.Description,
                        Teacher = s.Teacher.FullName,
                        s.TeacherId
                    })
                    .ToList();

                dgvSubjects.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;

                // Hide technical ID column
                if (dgvSubjects.Columns["TeacherId"] != null)
                    dgvSubjects.Columns["TeacherId"].Visible = false;

                dgvSubjects.ClearSelection();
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

        // Add subject
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbTeachers.SelectedValue == null)
                    throw new Exception("Please select a teacher.");

                int teacherId =
                    Convert.ToInt32(cmbTeachers.SelectedValue);

                controller.AddSubject(
                    txtName.Text,
                    txtDescription.Text,
                    teacherId);

                MessageBox.Show("Subject added successfully!");

                LoadSubjects();
                ClearFields();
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

        // Update subject
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedSubjectId == 0)
            {
                MessageBox.Show("Please select a subject.");
                return;
            }

            try
            {
                if (cmbTeachers.SelectedValue == null)
                    throw new Exception("Please select a teacher.");

                int teacherId =
                    Convert.ToInt32(cmbTeachers.SelectedValue);

                controller.UpdateSubject(
                    selectedSubjectId,
                    txtName.Text,
                    txtDescription.Text,
                    teacherId);

                MessageBox.Show("Subject updated successfully!");

                LoadSubjects();
                ClearFields();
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

        // Delete subject
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedSubjectId == 0)
            {
                MessageBox.Show("Please select a subject.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this subject?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    controller.DeleteSubject(selectedSubjectId);

                    MessageBox.Show("Subject deleted successfully!");

                    LoadSubjects();
                    ClearFields();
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
        }

        // Select subject from DataGridView
        private void dgvSubjects_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvSubjects.Rows[e.RowIndex];

            selectedSubjectId =
                Convert.ToInt32(row.Cells["SubjectId"].Value);

            txtName.Text =
                Convert.ToString(row.Cells["Name"].Value);

            txtDescription.Text =
                Convert.ToString(row.Cells["Description"].Value);

            cmbTeachers.SelectedValue =
                Convert.ToInt32(row.Cells["TeacherId"].Value);
        }

        // Clear fields
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            selectedSubjectId = 0;

            txtName.Clear();
            txtDescription.Clear();

            cmbTeachers.SelectedIndex = -1;

            dgvSubjects.ClearSelection();
        }

        // Back to dashboard
        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
