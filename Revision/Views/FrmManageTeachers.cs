
using System;
using System.Linq;
using System.Windows.Forms;
using Revision.Controllers;

namespace Revision
{
    public partial class FrmManageTeachers : Form
    {
        private readonly TeacherController controller =
            new TeacherController();

        private int selectedTeacherId = 0;

        public FrmManageTeachers()
        {
            InitializeComponent();

            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            btnBack.Click += btnBack_Click;

            dgvTeachers.CellClick += dgvTeachers_CellClick;

            LoadTeachers();
        }

        // DISPLAY TEACHERS
        private void LoadTeachers()
        {
            try
            {
                dgvTeachers.DataSource =
                    controller.GetAllTeachers()
                    .Select(t => new
                    {
                        t.TeacherId,
                        FullName = t.FullName,
                        Email = t.Email,
                        t.Speciality
                    })
                    .ToList();

                dgvTeachers.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;

                dgvTeachers.ClearSelection();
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

        // ADD TEACHER
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                controller.AddTeacher(
                    txtFullName.Text,
                    txtEmail.Text,
                    txtPassword.Text,
                    txtSpeciality.Text
                );

                MessageBox.Show(
                    "Teacher added successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadTeachers();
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

        // UPDATE TEACHER
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedTeacherId == 0)
            {
                MessageBox.Show("Please select a teacher.");
                return;
            }

            try
            {
                controller.UpdateTeacher(
                    selectedTeacherId,
                    txtFullName.Text,
                    txtEmail.Text,
                    txtSpeciality.Text,
                    txtPassword.Text
                );

                MessageBox.Show(
                    "Teacher updated successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadTeachers();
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

        // DELETE TEACHER
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedTeacherId == 0)
            {
                MessageBox.Show("Please select a teacher.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this teacher?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    controller.DeleteTeacher(selectedTeacherId);

                    MessageBox.Show(
                        "Teacher deleted successfully!",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    LoadTeachers();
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

        // SELECT TEACHER
        private void dgvTeachers_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row =
                dgvTeachers.Rows[e.RowIndex];

            selectedTeacherId =
                Convert.ToInt32(
                    row.Cells["TeacherId"].Value);

            txtFullName.Text =
                row.Cells["FullName"].Value.ToString();

            txtEmail.Text =
                row.Cells["Email"].Value.ToString();

            txtSpeciality.Text =
                row.Cells["Speciality"].Value.ToString();

            // Empty means keep the existing password.
            txtPassword.Clear();
        }

        // CLEAR FIELDS
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            selectedTeacherId = 0;

            txtFullName.Clear();
            txtEmail.Clear();
            txtPassword.Clear();
            txtSpeciality.Clear();

            dgvTeachers.ClearSelection();
        }

        // BACK BUTTON
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
