namespace StudentGradingSystem.Forms
{
    partial class DalykuValdymasForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dgvDalykai = new System.Windows.Forms.DataGridView();
            this.lblPavadinimas = new System.Windows.Forms.Label();
            this.txtPavadinimas = new System.Windows.Forms.TextBox();
            this.btnPrideti = new System.Windows.Forms.Button();
            this.btnRedaguoti = new System.Windows.Forms.Button();
            this.btnTrinti = new System.Windows.Forms.Button();
            this.btnUzdaryti = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDalykai)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvDalykai
            // 
            this.dgvDalykai.AllowUserToAddRows = false;
            this.dgvDalykai.AllowUserToDeleteRows = false;
            this.dgvDalykai.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)));
            this.dgvDalykai.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDalykai.Location = new System.Drawing.Point(12, 12);
            this.dgvDalykai.MultiSelect = false;
            this.dgvDalykai.Name = "dgvDalykai";
            this.dgvDalykai.ReadOnly = true;
            this.dgvDalykai.RowHeadersVisible = false;
            this.dgvDalykai.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDalykai.Size = new System.Drawing.Size(350, 330);
            this.dgvDalykai.TabIndex = 0;
            this.dgvDalykai.SelectionChanged += new System.EventHandler(this.dgvDalykai_SelectionChanged);
            // 
            // lblPavadinimas
            // 
            this.lblPavadinimas.AutoSize = true;
            this.lblPavadinimas.Location = new System.Drawing.Point(380, 30);
            this.lblPavadinimas.Name = "lblPavadinimas";
            this.lblPavadinimas.Size = new System.Drawing.Size(72, 13);
            this.lblPavadinimas.TabIndex = 1;
            this.lblPavadinimas.Text = "Pavadinimas:";
            // 
            // txtPavadinimas
            // 
            this.txtPavadinimas.Location = new System.Drawing.Point(460, 27);
            this.txtPavadinimas.Name = "txtPavadinimas";
            this.txtPavadinimas.Size = new System.Drawing.Size(200, 20);
            this.txtPavadinimas.TabIndex = 2;
            // 
            // btnPrideti
            // 
            this.btnPrideti.Location = new System.Drawing.Point(383, 70);
            this.btnPrideti.Name = "btnPrideti";
            this.btnPrideti.Size = new System.Drawing.Size(75, 30);
            this.btnPrideti.TabIndex = 3;
            this.btnPrideti.Text = "Pridėti";
            this.btnPrideti.UseVisualStyleBackColor = true;
            this.btnPrideti.Click += new System.EventHandler(this.btnPrideti_Click);
            // 
            // btnRedaguoti
            // 
            this.btnRedaguoti.Location = new System.Drawing.Point(464, 70);
            this.btnRedaguoti.Name = "btnRedaguoti";
            this.btnRedaguoti.Size = new System.Drawing.Size(75, 30);
            this.btnRedaguoti.TabIndex = 4;
            this.btnRedaguoti.Text = "Redaguoti";
            this.btnRedaguoti.UseVisualStyleBackColor = true;
            this.btnRedaguoti.Click += new System.EventHandler(this.btnRedaguoti_Click);
            // 
            // btnTrinti
            // 
            this.btnTrinti.Location = new System.Drawing.Point(545, 70);
            this.btnTrinti.Name = "btnTrinti";
            this.btnTrinti.Size = new System.Drawing.Size(75, 30);
            this.btnTrinti.TabIndex = 5;
            this.btnTrinti.Text = "Trinti";
            this.btnTrinti.UseVisualStyleBackColor = true;
            this.btnTrinti.Click += new System.EventHandler(this.btnTrinti_Click);
            // 
            // btnUzdaryti
            // 
            this.btnUzdaryti.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnUzdaryti.Location = new System.Drawing.Point(585, 309);
            this.btnUzdaryti.Name = "btnUzdaryti";
            this.btnUzdaryti.Size = new System.Drawing.Size(75, 30);
            this.btnUzdaryti.TabIndex = 6;
            this.btnUzdaryti.Text = "Uždaryti";
            this.btnUzdaryti.UseVisualStyleBackColor = true;
            this.btnUzdaryti.Click += new System.EventHandler(this.btnUzdaryti_Click);
            // 
            // DalykuValdymasForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(672, 354);
            this.Controls.Add(this.btnUzdaryti);
            this.Controls.Add(this.btnTrinti);
            this.Controls.Add(this.btnRedaguoti);
            this.Controls.Add(this.btnPrideti);
            this.Controls.Add(this.txtPavadinimas);
            this.Controls.Add(this.lblPavadinimas);
            this.Controls.Add(this.dgvDalykai);
            this.Name = "DalykuValdymasForm";
            this.Text = "Dalykų valdymas";
            ((System.ComponentModel.ISupportInitialize)(this.dgvDalykai)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvDalykai;
        private System.Windows.Forms.Label lblPavadinimas;
        private System.Windows.Forms.TextBox txtPavadinimas;
        private System.Windows.Forms.Button btnPrideti;
        private System.Windows.Forms.Button btnRedaguoti;
        private System.Windows.Forms.Button btnTrinti;
        private System.Windows.Forms.Button btnUzdaryti;
    }
}
