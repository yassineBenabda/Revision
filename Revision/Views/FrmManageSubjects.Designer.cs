
namespace Revision
{
    partial class FrmManageSubjects
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblTeacher;

        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtDescription;

        private System.Windows.Forms.ComboBox cmbTeachers;

        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnBack;

        private System.Windows.Forms.DataGridView dgvSubjects;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.lblTeacher = new System.Windows.Forms.Label();

            this.txtName = new System.Windows.Forms.TextBox();
            this.txtDescription = new System.Windows.Forms.TextBox();

            this.cmbTeachers = new System.Windows.Forms.ComboBox();

            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();

            this.dgvSubjects = new System.Windows.Forms.DataGridView();

            ((System.ComponentModel.ISupportInitialize)(this.dgvSubjects)).BeginInit();
            this.SuspendLayout();

            // Form
            this.ClientSize = new System.Drawing.Size(1050, 720);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Subject Management";
            this.BackColor = System.Drawing.Color.FromArgb(245, 246, 250);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);

            // Title
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font(
                "Segoe UI", 21F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor =
                System.Drawing.Color.FromArgb(45, 45, 80);
            this.lblTitle.Location = new System.Drawing.Point(30, 20);
            this.lblTitle.Text = "Subject Management";

            // Subject Name
            this.lblName.Location = new System.Drawing.Point(30, 85);
            this.lblName.Size = new System.Drawing.Size(300, 25);
            this.lblName.Text = "Subject Name";

            this.txtName.Location = new System.Drawing.Point(30, 112);
            this.txtName.Size = new System.Drawing.Size(300, 27);

            // Description
            this.lblDescription.Location =
                new System.Drawing.Point(370, 85);
            this.lblDescription.Size =
                new System.Drawing.Size(400, 25);
            this.lblDescription.Text = "Description";

            this.txtDescription.Location =
                new System.Drawing.Point(370, 112);
            this.txtDescription.Size =
                new System.Drawing.Size(300, 60);
            this.txtDescription.Multiline = true;

            // Teacher
            this.lblTeacher.Location =
                new System.Drawing.Point(710, 85);
            this.lblTeacher.Size =
                new System.Drawing.Size(250, 25);
            this.lblTeacher.Text = "Select Teacher";

            this.cmbTeachers.Location =
                new System.Drawing.Point(710, 112);
            this.cmbTeachers.Size =
                new System.Drawing.Size(290, 28);
            this.cmbTeachers.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;

            // Add
            this.btnAdd.Location = new System.Drawing.Point(30, 200);
            this.btnAdd.Size = new System.Drawing.Size(150, 40);
            this.btnAdd.Text = "Add Subject";
            this.btnAdd.BackColor =
                System.Drawing.Color.FromArgb(105, 80, 190);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;

            // Update
            this.btnUpdate.Location = new System.Drawing.Point(210, 200);
            this.btnUpdate.Size = new System.Drawing.Size(150, 40);
            this.btnUpdate.Text = "Update";
            this.btnUpdate.BackColor =
                System.Drawing.Color.FromArgb(105, 80, 190);
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;

            // Delete
            this.btnDelete.Location = new System.Drawing.Point(390, 200);
            this.btnDelete.Size = new System.Drawing.Size(150, 40);
            this.btnDelete.Text = "Delete";
            this.btnDelete.BackColor =
                System.Drawing.Color.FromArgb(190, 65, 85);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;

            // Clear
            this.btnClear.Location = new System.Drawing.Point(570, 200);
            this.btnClear.Size = new System.Drawing.Size(150, 40);
            this.btnClear.Text = "Clear";
            this.btnClear.BackColor =
                System.Drawing.Color.FromArgb(105, 80, 190);
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;

            // Back
            this.btnBack.Location = new System.Drawing.Point(750, 200);
            this.btnBack.Size = new System.Drawing.Size(150, 40);
            this.btnBack.Text = "Back";
            this.btnBack.BackColor =
                System.Drawing.Color.FromArgb(65, 75, 100);
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;

            // DataGridView
            this.dgvSubjects.Location =
                new System.Drawing.Point(30, 275);
            this.dgvSubjects.Size =
                new System.Drawing.Size(970, 380);
            this.dgvSubjects.BackgroundColor =
                System.Drawing.Color.White;
            this.dgvSubjects.BorderStyle =
                System.Windows.Forms.BorderStyle.None;
            this.dgvSubjects.AutoSizeColumnsMode =
                System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSubjects.SelectionMode =
                System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSubjects.MultiSelect = false;
            this.dgvSubjects.ReadOnly = true;
            this.dgvSubjects.AllowUserToAddRows = false;
            this.dgvSubjects.RowHeadersVisible = false;

            // Add controls
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.lblTeacher);

            this.Controls.Add(this.txtName);
            this.Controls.Add(this.txtDescription);
            this.Controls.Add(this.cmbTeachers);

            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnBack);

            this.Controls.Add(this.dgvSubjects);

            ((System.ComponentModel.ISupportInitialize)(this.dgvSubjects)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
