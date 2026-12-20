
namespace Revision
{
    partial class FrmMyResults
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.DataGridView dgvResults;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblInfo = new System.Windows.Forms.Label();
            this.dgvResults = new System.Windows.Forms.DataGridView();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)
                (this.dgvResults)).BeginInit();

            this.SuspendLayout();

            // Form
            this.Text = "Mes résultats";
            this.ClientSize = new System.Drawing.Size(1000, 570);
            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterScreen;
            this.BackColor =
                System.Drawing.Color.FromArgb(245, 247, 250);
            this.MinimumSize = new System.Drawing.Size(850, 500);

            // Title
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location =
                new System.Drawing.Point(30, 25);
            this.lblTitle.Font =
                new System.Drawing.Font("Segoe UI", 21F,
                System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor =
                System.Drawing.Color.FromArgb(35, 50, 80);
            this.lblTitle.Text = "Mes résultats";

            // Info
            this.lblInfo.AutoSize = true;
            this.lblInfo.Location =
                new System.Drawing.Point(35, 85);
            this.lblInfo.Font =
                new System.Drawing.Font("Segoe UI", 10F);
            this.lblInfo.Text = "Historique de vos quiz";

            // DataGridView
            this.dgvResults.Location =
                new System.Drawing.Point(35, 125);
            this.dgvResults.Size =
                new System.Drawing.Size(930, 330);
            this.dgvResults.ReadOnly = true;
            this.dgvResults.AllowUserToAddRows = false;
            this.dgvResults.AllowUserToDeleteRows = false;
            this.dgvResults.SelectionMode =
                System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvResults.MultiSelect = false;
            this.dgvResults.AutoSizeColumnsMode =
                System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvResults.BackgroundColor =
                System.Drawing.Color.White;
            this.dgvResults.RowHeadersVisible = false;
            this.dgvResults.AutoSizeRowsMode =
                System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;

            // Refresh
            this.btnRefresh.Location =
                new System.Drawing.Point(35, 485);
            this.btnRefresh.Size =
                new System.Drawing.Size(150, 45);
            this.btnRefresh.Text = "Actualiser";
            this.btnRefresh.BackColor =
                System.Drawing.Color.FromArgb(55, 110, 190);
            this.btnRefresh.ForeColor =
                System.Drawing.Color.White;
            this.btnRefresh.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;

            // Close
            this.btnClose.Location =
                new System.Drawing.Point(815, 485);
            this.btnClose.Size =
                new System.Drawing.Size(150, 45);
            this.btnClose.Text = "Fermer";
            this.btnClose.BackColor =
                System.Drawing.Color.FromArgb(190, 65, 65);
            this.btnClose.ForeColor =
                System.Drawing.Color.White;
            this.btnClose.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;

            // Add controls
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.dgvResults);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnClose);

            ((System.ComponentModel.ISupportInitialize)
                (this.dgvResults)).EndInit();

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
