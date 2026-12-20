
using System;
using System.Linq;
using System.Windows.Forms;
using Revision.Controllers;

namespace Revision
{
    public partial class FrmManageStudents : Form
    {
        private readonly StudentController controller =
            new StudentController();

        private int selectedStudentId = 0;

        public FrmManageStudents()
        {
            InitializeComponent();

            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            btnBack.Click += btnBack_Click;

            dgvStudents.CellClick += dgvStudents_CellClick;

            LoadStudents();
        }

        // DISPLAY STUDENTS
        private void LoadStudents()
        {
            try
            {
                dgvStudents.DataSource =
                    controller.GetAllStudents()
                    .Select(s => new
                    {
                        s.StudentId,
                        FullName = s.FullName,
                        Email = s.Email,
                        s.ClassName
                    })
                    .ToList();

                dgvStudents.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;

                dgvStudents.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading students: " + ex.Message);
            }
        }

        // ADD STUDENT
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                controller.AddStudent(
                    txtFullName.Text,
                    txtEmail.Text,
                    txtPassword.Text,
                    txtClassName.Text
                );

                MessageBox.Show(
                    "Student added successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                LoadStudents();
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

        // UPDATE STUDENT
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedStudentId == 0)
            {
                MessageBox.Show("Please select a student.");
                return;
            }

            try
            {
                controller.UpdateStudent(
                    selectedStudentId,
                    txtFullName.Text,
                    txtEmail.Text,
                    txtClassName.Text,
                    txtPassword.Text
                );

                MessageBox.Show(
                    "Student updated successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                LoadStudents();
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

        // DELETE STUDENT
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedStudentId == 0)
            {
                MessageBox.Show("Please select a student.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this student?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                try
                {
                    controller.DeleteStudent(selectedStudentId);

                    MessageBox.Show(
                        "Student deleted successfully!");

                    LoadStudents();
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
        }

        // SELECT STUDENT FROM DATAGRIDVIEW
        private void dgvStudents_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row =
                dgvStudents.Rows[e.RowIndex];

            selectedStudentId =
                Convert.ToInt32(row.Cells["StudentId"].Value);

            txtFullName.Text =
                row.Cells["FullName"].Value.ToString();

            txtEmail.Text =
                row.Cells["Email"].Value.ToString();

            txtClassName.Text =
                row.Cells["ClassName"].Value.ToString();

            // Leave empty unless changing the password.
            txtPassword.Clear();
        }

        // CLEAR FIELDS
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            selectedStudentId = 0;

            txtFullName.Clear();
            txtEmail.Clear();
            txtPassword.Clear();
            txtClassName.Clear();

            dgvStudents.ClearSelection();
        }

        // BACK BUTTON
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
