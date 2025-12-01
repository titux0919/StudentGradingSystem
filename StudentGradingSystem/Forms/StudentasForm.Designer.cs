namespace StudentGradingSystem.Forms
{
    partial class StudentasForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblUser = new System.Windows.Forms.Label();
            this.dgvPazymiai = new System.Windows.Forms.DataGridView();
            this.btnAtsijungti = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPazymiai)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(12, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(128, 21);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Studento langas";
            // 
            // lblUser
            // 
            this.lblUser.AutoSize = true;
            this.lblUser.Location = new System.Drawing.Point(180, 14);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(122, 15);
            this.lblUser.TabIndex = 1;
            this.lblUser.Text = "Prisijungęs studentas:";
            // 
            // dgvPazymiai
            // 
            this.dgvPazymiai.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPazymiai.Location = new System.Drawing.Point(12, 50);
            this.dgvPazymiai.Name = "dgvPazymiai";
            this.dgvPazymiai.Size = new System.Drawing.Size(760, 360);
            this.dgvPazymiai.TabIndex = 2;
            // 
            // btnAtsijungti
            // 
            this.btnAtsijungti.Location = new System.Drawing.Point(680, 10);
            this.btnAtsijungti.Name = "btnAtsijungti";
            this.btnAtsijungti.Size = new System.Drawing.Size(92, 27);
            this.btnAtsijungti.TabIndex = 3;
            this.btnAtsijungti.Text = "Atsijungti";
            this.btnAtsijungti.UseVisualStyleBackColor = true;
            this.btnAtsijungti.Click += new System.EventHandler(this.btnAtsijungti_Click);
            // 
            // StudentasForm
            // 
            this.ClientSize = new System.Drawing.Size(784, 421);
            this.Controls.Add(this.btnAtsijungti);
            this.Controls.Add(this.dgvPazymiai);
            this.Controls.Add(this.lblUser);
            this.Controls.Add(this.lblTitle);
            this.Name = "StudentasForm";
            this.Text = "Studento langas";
            this.Load += new System.EventHandler(this.StudentasForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPazymiai)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.DataGridView dgvPazymiai;
        private System.Windows.Forms.Button btnAtsijungti;
    }
}
