namespace StudentGradingSystem.Forms
{
    partial class GrupesForm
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
            dgvGrupes = new DataGridView();
            btnUzdaryti = new Button();
            lblNaujaGrupe = new Label();
            txtNaujaGrupe = new TextBox();
            btnPrideti = new Button();
            btnRedaguoti = new Button();
            btnIstrinti = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvGrupes).BeginInit();
            SuspendLayout();
            // 
            // dgvGrupes
            // 
            dgvGrupes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGrupes.Dock = DockStyle.Top;
            dgvGrupes.Location = new Point(0, 0);
            dgvGrupes.MultiSelect = false;
            dgvGrupes.Name = "dgvGrupes";
            dgvGrupes.ReadOnly = true;
            dgvGrupes.RowHeadersWidth = 51;
            dgvGrupes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGrupes.Size = new Size(800, 450);
            dgvGrupes.TabIndex = 0;
            dgvGrupes.CellContentClick += dgvGrupes_CellContentClick;
            dgvGrupes.SelectionChanged += dgvGrupes_SelectionChanged;
            // 
            // btnUzdaryti
            // 
            btnUzdaryti.Location = new Point(694, 12);
            btnUzdaryti.Name = "btnUzdaryti";
            btnUzdaryti.Size = new Size(94, 29);
            btnUzdaryti.TabIndex = 1;
            btnUzdaryti.Text = "Uždaryti";
            btnUzdaryti.UseVisualStyleBackColor = true;
            btnUzdaryti.Click += btnUzdaryti_Click_1;
            // 
            // lblNaujaGrupe
            // 
            lblNaujaGrupe.AutoSize = true;
            lblNaujaGrupe.Location = new Point(328, 69);
            lblNaujaGrupe.Name = "lblNaujaGrupe";
            lblNaujaGrupe.Size = new Size(95, 20);
            lblNaujaGrupe.TabIndex = 2;
            lblNaujaGrupe.Text = "Nauja Grupe:";
            // 
            // txtNaujaGrupe
            // 
            txtNaujaGrupe.Location = new Point(429, 65);
            txtNaujaGrupe.Name = "txtNaujaGrupe";
            txtNaujaGrupe.Size = new Size(117, 27);
            txtNaujaGrupe.TabIndex = 3;
            // 
            // btnPrideti
            // 
            btnPrideti.Location = new Point(552, 65);
            btnPrideti.Name = "btnPrideti";
            btnPrideti.Size = new Size(69, 29);
            btnPrideti.TabIndex = 4;
            btnPrideti.Text = "Pridėti";
            btnPrideti.UseVisualStyleBackColor = true;
            btnPrideti.Click += btnPrideti_Click;
            // 
            // btnRedaguoti
            // 
            btnRedaguoti.Location = new Point(627, 65);
            btnRedaguoti.Name = "btnRedaguoti";
            btnRedaguoti.Size = new Size(91, 29);
            btnRedaguoti.TabIndex = 5;
            btnRedaguoti.Text = "Redaguoti";
            btnRedaguoti.UseVisualStyleBackColor = true;
            btnRedaguoti.Click += btnRedaguoti_Click;
            // 
            // btnIstrinti
            // 
            btnIstrinti.Location = new Point(724, 65);
            btnIstrinti.Name = "btnIstrinti";
            btnIstrinti.Size = new Size(64, 29);
            btnIstrinti.TabIndex = 6;
            btnIstrinti.Text = "Ištrinti";
            btnIstrinti.UseVisualStyleBackColor = true;
            btnIstrinti.Click += btnIstrinti_Click;
            // 
            // GrupesForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnIstrinti);
            Controls.Add(btnRedaguoti);
            Controls.Add(btnPrideti);
            Controls.Add(txtNaujaGrupe);
            Controls.Add(lblNaujaGrupe);
            Controls.Add(btnUzdaryti);
            Controls.Add(dgvGrupes);
            Name = "GrupesForm";
            Text = "GrupesForm";
            Load += GrupesForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvGrupes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvGrupes;
        private Button btnUzdaryti;
        private Label lblNaujaGrupe;
        private TextBox txtNaujaGrupe;
        private Button btnPrideti;
        private Button btnRedaguoti;
        private Button btnIstrinti;
    }
}