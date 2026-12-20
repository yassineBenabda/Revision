
namespace Revision
{
    partial class FrmManageStudents
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Label lblClass;

        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.TextBox txtClassName;

        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnBack;

        private System.Windows.Forms.DataGridView dgvStudents;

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
            this.lblClass = new System.Windows.Forms.Label();

            this.txtFullName = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.txtClassName = new System.Windows.Forms.TextBox();

            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();

            this.dgvStudents = new System.Windows.Forms.DataGridView();

            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).BeginInit();
            this.SuspendLayout();

            // FORM
            this.ClientSize = new System.Drawing.Size(1000, 650);
            this.Text = "Revision - Manage Students";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 252);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // TITLE
            this.lblTitle.Font = new System.Drawing.Font(
                "Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor =
                System.Drawing.Color.FromArgb(30, 27, 75);
            this.lblTitle.Location = new System.Drawing.Point(30, 20);
            this.lblTitle.Size = new System.Drawing.Size(600, 45);
            this.lblTitle.Text = "Manage Students";

            // FULL NAME
            this.lblFullName.Location = new System.Drawing.Point(35, 95);
            this.lblFullName.Size = new System.Drawing.Size(130, 25);
            this.lblFullName.Text = "Full Name";
            this.lblFullName.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.txtFullName.Location = new System.Drawing.Point(170, 92);
            this.txtFullName.Size = new System.Drawing.Size(280, 27);
            this.txtFullName.Font = new System.Drawing.Font("Segoe UI", 10F);

            // EMAIL
            this.lblEmail.Location = new System.Drawing.Point(35, 145);
            this.lblEmail.Size = new System.Drawing.Size(130, 25);
            this.lblEmail.Text = "Email";
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.txtEmail.Location = new System.Drawing.Point(170, 142);
            this.txtEmail.Size = new System.Drawing.Size(280, 27);
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 10F);

            // PASSWORD
            this.lblPassword.Location = new System.Drawing.Point(35, 195);
            this.lblPassword.Size = new System.Drawing.Size(130, 25);
            this.lblPassword.Text = "Password";
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.txtPassword.Location = new System.Drawing.Point(170, 192);
            this.txtPassword.Size = new System.Drawing.Size(280, 27);
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPassword.UseSystemPasswordChar = true;

            // CLASS
            this.lblClass.Location = new System.Drawing.Point(35, 245);
            this.lblClass.Size = new System.Drawing.Size(130, 25);
            this.lblClass.Text = "Class";
            this.lblClass.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.txtClassName.Location = new System.Drawing.Point(170, 242);
            this.txtClassName.Size = new System.Drawing.Size(280, 27);
            this.txtClassName.Font = new System.Drawing.Font("Segoe UI", 10F);

            // BUTTON STYLE
            System.Drawing.Color purple =
                System.Drawing.Color.FromArgb(109, 40, 217);

            // ADD
            this.btnAdd.Location = new System.Drawing.Point(500, 92);
            this.btnAdd.Size = new System.Drawing.Size(140, 40);
            this.btnAdd.Text = "Add Student";
            this.btnAdd.BackColor = purple;
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.FlatAppearance.BorderSize = 0;

            // UPDATE
            this.btnUpdate.Location = new System.Drawing.Point(660, 92);
            this.btnUpdate.Size = new System.Drawing.Size(140, 40);
            this.btnUpdate.Text = "Update";
            this.btnUpdate.BackColor =
                System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.FlatAppearance.BorderSize = 0;

            // DELETE
            this.btnDelete.Location = new System.Drawing.Point(500, 150);
            this.btnDelete.Size = new System.Drawing.Size(140, 40);
            this.btnDelete.Text = "Delete";
            this.btnDelete.BackColor =
                System.Drawing.Color.FromArgb(185, 28, 28);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.FlatAppearance.BorderSize = 0;

            // CLEAR
            this.btnClear.Location = new System.Drawing.Point(660, 150);
            this.btnClear.Size = new System.Drawing.Size(140, 40);
            this.btnClear.Text = "Clear";
            this.btnClear.BackColor =
                System.Drawing.Color.FromArgb(75, 85, 99);
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.FlatAppearance.BorderSize = 0;

            // BACK
            this.btnBack.Location = new System.Drawing.Point(820, 150);
            this.btnBack.Size = new System.Drawing.Size(130, 40);
            this.btnBack.Text = "Back";
            this.btnBack.BackColor =
                System.Drawing.Color.FromArgb(30, 27, 75);
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.FlatAppearance.BorderSize = 0;

            // DATAGRIDVIEW
            this.dgvStudents.Location = new System.Drawing.Point(35, 320);
            this.dgvStudents.Size = new System.Drawing.Size(915, 280);
            this.dgvStudents.BackgroundColor = System.Drawing.Color.White;
            this.dgvStudents.BorderStyle =
                System.Windows.Forms.BorderStyle.None;
            this.dgvStudents.AutoSizeColumnsMode =
                System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStudents.SelectionMode =
                System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStudents.MultiSelect = false;
            this.dgvStudents.ReadOnly = true;
            this.dgvStudents.AllowUserToAddRows = false;
            this.dgvStudents.RowHeadersVisible = false;

            this.dgvStudents.ColumnHeadersDefaultCellStyle.BackColor = purple;
            this.dgvStudents.ColumnHeadersDefaultCellStyle.ForeColor =
                System.Drawing.Color.White;
            this.dgvStudents.EnableHeadersVisualStyles = false;

            this.dgvStudents.Font = new System.Drawing.Font("Segoe UI", 10F);

            // ADD CONTROLS
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblFullName);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.lblClass);

            this.Controls.Add(this.txtFullName);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.txtClassName);

            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnBack);

            this.Controls.Add(this.dgvStudents);

            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
