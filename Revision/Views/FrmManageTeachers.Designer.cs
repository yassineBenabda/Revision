
namespace Revision
{
    partial class FrmManageTeachers
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Label lblSpeciality;

        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.TextBox txtSpeciality;

        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnBack;

        private System.Windows.Forms.DataGridView dgvTeachers;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblFullName = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblPassword = new System.Windows.Forms.Label();
            this.lblSpeciality = new System.Windows.Forms.Label();

            this.txtFullName = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.txtSpeciality = new System.Windows.Forms.TextBox();

            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();

            this.dgvTeachers = new System.Windows.Forms.DataGridView();

            ((System.ComponentModel.ISupportInitialize)(this.dgvTeachers)).BeginInit();
            this.SuspendLayout();

            // Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 700);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Teacher Management";
            this.BackColor = System.Drawing.Color.FromArgb(245, 246, 250);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);

            // Title
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(45, 45, 80);
            this.lblTitle.Location = new System.Drawing.Point(30, 20);
            this.lblTitle.Text = "Teacher Management";

            // Full Name
            this.lblFullName.Location = new System.Drawing.Point(30, 85);
            this.lblFullName.Size = new System.Drawing.Size(220, 25);
            this.lblFullName.Text = "Full Name";

            this.txtFullName.Location = new System.Drawing.Point(30, 112);
            this.txtFullName.Size = new System.Drawing.Size(220, 27);

            // Email
            this.lblEmail.Location = new System.Drawing.Point(290, 85);
            this.lblEmail.Size = new System.Drawing.Size(220, 25);
            this.lblEmail.Text = "Email";

            this.txtEmail.Location = new System.Drawing.Point(290, 112);
            this.txtEmail.Size = new System.Drawing.Size(220, 27);

            // Password
            this.lblPassword.Location = new System.Drawing.Point(550, 85);
            this.lblPassword.Size = new System.Drawing.Size(220, 25);
            this.lblPassword.Text = "Password";

            this.txtPassword.Location = new System.Drawing.Point(550, 112);
            this.txtPassword.Size = new System.Drawing.Size(220, 27);
            this.txtPassword.UseSystemPasswordChar = true;

            // Speciality
            this.lblSpeciality.Location = new System.Drawing.Point(810, 85);
            this.lblSpeciality.Size = new System.Drawing.Size(220, 25);
            this.lblSpeciality.Text = "Speciality";

            this.txtSpeciality.Location = new System.Drawing.Point(810, 112);
            this.txtSpeciality.Size = new System.Drawing.Size(220, 27);

            // Add button
            this.btnAdd.Location = new System.Drawing.Point(30, 175);
            this.btnAdd.Size = new System.Drawing.Size(150, 40);
            this.btnAdd.Text = "Add Teacher";
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(105, 80, 190);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;

            // Update button
            this.btnUpdate.Location = new System.Drawing.Point(210, 175);
            this.btnUpdate.Size = new System.Drawing.Size(150, 40);
            this.btnUpdate.Text = "Update";
            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(105, 80, 190);
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;

            // Delete button
            this.btnDelete.Location = new System.Drawing.Point(390, 175);
            this.btnDelete.Size = new System.Drawing.Size(150, 40);
            this.btnDelete.Text = "Delete";
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(190, 65, 85);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;

            // Clear button
            this.btnClear.Location = new System.Drawing.Point(570, 175);
            this.btnClear.Size = new System.Drawing.Size(150, 40);
            this.btnClear.Text = "Clear";
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(105, 80, 190);
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;

            // Back button
            this.btnBack.Location = new System.Drawing.Point(750, 175);
            this.btnBack.Size = new System.Drawing.Size(150, 40);
            this.btnBack.Text = "Back";
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(65, 75, 100);
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;

            // DataGridView
            this.dgvTeachers.Location = new System.Drawing.Point(30, 245);
            this.dgvTeachers.Size = new System.Drawing.Size(1020, 400);
            this.dgvTeachers.BackgroundColor = System.Drawing.Color.White;
            this.dgvTeachers.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvTeachers.AutoSizeColumnsMode =
                System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTeachers.SelectionMode =
                System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTeachers.MultiSelect = false;
            this.dgvTeachers.ReadOnly = true;
            this.dgvTeachers.AllowUserToAddRows = false;
            this.dgvTeachers.RowHeadersVisible = false;

            // Add controls
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblFullName);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.lblSpeciality);

            this.Controls.Add(this.txtFullName);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.txtSpeciality);

            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnBack);

            this.Controls.Add(this.dgvTeachers);

            ((System.ComponentModel.ISupportInitialize)(this.dgvTeachers)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
