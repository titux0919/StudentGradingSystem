namespace StudentGradingSystem.Forms
{
    partial class StudentaiForm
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
            dgvStudentai = new DataGridView();
            lblGrupe = new Label();
            cmbGrupe = new ComboBox();
            lblVardas = new Label();
            txtVardas = new TextBox();
            lblPavarde = new Label();
            txtPavarde = new TextBox();
            btnPrideti = new Button();
            btnRedaguoti = new Button();
            btnTrinti = new Button();
            btnUzdaryti = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvStudentai).BeginInit();
            SuspendLayout();
            // 
            // dgvStudentai
            // 
            dgvStudentai.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudentai.Location = new Point(12, 12);
            dgvStudentai.Name = "dgvStudentai";
            dgvStudentai.RowHeadersWidth = 51;
            dgvStudentai.Size = new Size(350, 426);
            dgvStudentai.TabIndex = 0;
            dgvStudentai.SelectionChanged += dgvStudentai_SelectionChanged;
            // 
            // lblGrupe
            // 
            lblGrupe.AutoSize = true;
            lblGrupe.Location = new Point(380, 20);
            lblGrupe.Name = "lblGrupe";
            lblGrupe.Size = new Size(55, 20);
            lblGrupe.TabIndex = 1;
            lblGrupe.Text = "Grupė:";
            // 
            // cmbGrupe
            // 
            cmbGrupe.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGrupe.FormattingEnabled = true;
            cmbGrupe.Location = new Point(450, 17);
            cmbGrupe.Name = "cmbGrupe";
            cmbGrupe.Size = new Size(200, 28);
            cmbGrupe.TabIndex = 2;
            cmbGrupe.SelectedIndexChanged += cmbGrupe_SelectedIndexChanged;
            // 
            // lblVardas
            // 
            lblVardas.AutoSize = true;
            lblVardas.Location = new Point(380, 70);
            lblVardas.Name = "lblVardas";
            lblVardas.Size = new Size(60, 20);
            lblVardas.TabIndex = 3;
            lblVardas.Text = "Vardas:";
            // 
            // txtVardas
            // 
            txtVardas.Location = new Point(450, 67);
            txtVardas.Name = "txtVardas";
            txtVardas.Size = new Size(200, 27);
            txtVardas.TabIndex = 4;
            // 
            // lblPavarde
            // 
            lblPavarde.AutoSize = true;
            lblPavarde.Location = new Point(380, 110);
            lblPavarde.Name = "lblPavarde";
            lblPavarde.Size = new Size(68, 20);
            lblPavarde.TabIndex = 5;
            lblPavarde.Text = "Pavardė:";
            // 
            // txtPavarde
            // 
            txtPavarde.Location = new Point(450, 107);
            txtPavarde.Name = "txtPavarde";
            txtPavarde.Size = new Size(200, 27);
            txtPavarde.TabIndex = 6;
            // 
            // btnPrideti
            // 
            btnPrideti.Location = new Point(380, 160);
            btnPrideti.Name = "btnPrideti";
            btnPrideti.Size = new Size(90, 30);
            btnPrideti.TabIndex = 7;
            btnPrideti.Text = "Pridėti";
            btnPrideti.UseVisualStyleBackColor = true;
            btnPrideti.Click += btnPrideti_Click;
            // 
            // btnRedaguoti
            // 
            btnRedaguoti.Location = new Point(476, 160);
            btnRedaguoti.Name = "btnRedaguoti";
            btnRedaguoti.Size = new Size(90, 30);
            btnRedaguoti.TabIndex = 8;
            btnRedaguoti.Text = "Redaguoti";
            btnRedaguoti.UseVisualStyleBackColor = true;
            btnRedaguoti.Click += btnRedaguoti_Click;
            // 
            // btnTrinti
            // 
            btnTrinti.Location = new Point(572, 160);
            btnTrinti.Name = "btnTrinti";
            btnTrinti.Size = new Size(78, 30);
            btnTrinti.TabIndex = 9;
            btnTrinti.Text = "Trinti";
            btnTrinti.UseVisualStyleBackColor = true;
            btnTrinti.Click += btnTrinti_Click;
            // 
            // btnUzdaryti
            // 
            btnUzdaryti.Location = new Point(572, 408);
            btnUzdaryti.Name = "btnUzdaryti";
            btnUzdaryti.Size = new Size(90, 30);
            btnUzdaryti.TabIndex = 10;
            btnUzdaryti.Text = "Uždaryti";
            btnUzdaryti.UseVisualStyleBackColor = true;
            btnUzdaryti.Click += btnUzdaryti_Click;
            // 
            // StudentaiForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(684, 450);
            Controls.Add(btnUzdaryti);
            Controls.Add(btnTrinti);
            Controls.Add(btnRedaguoti);
            Controls.Add(btnPrideti);
            Controls.Add(txtPavarde);
            Controls.Add(lblPavarde);
            Controls.Add(txtVardas);
            Controls.Add(lblVardas);
            Controls.Add(cmbGrupe);
            Controls.Add(lblGrupe);
            Controls.Add(dgvStudentai);
            Name = "StudentaiForm";
            Text = "Studentų valdymas";
            Load += StudentaiForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvStudentai).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvStudentai;
        private Label lblGrupe;
        private ComboBox cmbGrupe;
        private Label lblVardas;
        private TextBox txtVardas;
        private Label lblPavarde;
        private TextBox txtPavarde;
        private Button btnPrideti;
        private Button btnRedaguoti;
        private Button btnTrinti;
        private Button btnUzdaryti;
    }
}
