using System.Windows.Forms;

namespace StudentGradingSystem.Forms
{
    partial class DestytojasForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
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
            this.lblUser = new System.Windows.Forms.Label();
            this.btnAtsijungti = new System.Windows.Forms.Button();
            this.labelGrupes = new System.Windows.Forms.Label();
            this.cmbGrupe = new System.Windows.Forms.ComboBox();
            this.labelStudentai = new System.Windows.Forms.Label();
            this.dgvStudentai = new System.Windows.Forms.DataGridView();
            this.labelPazymiai = new System.Windows.Forms.Label();
            this.dgvPazymiai = new System.Windows.Forms.DataGridView();
            this.labelDalykas = new System.Windows.Forms.Label();
            this.cmbDalykas = new System.Windows.Forms.ComboBox();
            this.labelPazymys = new System.Windows.Forms.Label();
            this.nudPazymys = new System.Windows.Forms.NumericUpDown();
            this.btnPridetiPazymi = new System.Windows.Forms.Button();
            this.btnRedaguotiPazymi = new System.Windows.Forms.Button();
            this.btnTrintiPazymi = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudentai)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPazymiai)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPazymys)).BeginInit();
            this.SuspendLayout();
            // 
            // lblUser
            // 
            this.lblUser.AutoSize = true;
            this.lblUser.Location = new System.Drawing.Point(320, 15);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(66, 13);
            this.lblUser.TabIndex = 0;
            this.lblUser.Text = "Prisijungęs: -";
            // 
            // btnAtsijungti
            // 
            this.btnAtsijungti.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAtsijungti.Location = new System.Drawing.Point(720, 10);
            this.btnAtsijungti.Name = "btnAtsijungti";
            this.btnAtsijungti.Size = new System.Drawing.Size(75, 23);
            this.btnAtsijungti.TabIndex = 1;
            this.btnAtsijungti.Text = "Atsijungti";
            this.btnAtsijungti.UseVisualStyleBackColor = true;
            this.btnAtsijungti.Click += new System.EventHandler(this.btnAtsijungti_Click);
            // 
            // labelGrupes
            // 
            this.labelGrupes.AutoSize = true;
            this.labelGrupes.Location = new System.Drawing.Point(12, 50);
            this.labelGrupes.Name = "labelGrupes";
            this.labelGrupes.Size = new System.Drawing.Size(37, 13);
            this.labelGrupes.TabIndex = 2;
            this.labelGrupes.Text = "Grupė";
            // 
            // cmbGrupe
            // 
            this.cmbGrupe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGrupe.FormattingEnabled = true;
            this.cmbGrupe.Location = new System.Drawing.Point(70, 47);
            this.cmbGrupe.Name = "cmbGrupe";
            this.cmbGrupe.Size = new System.Drawing.Size(150, 21);
            this.cmbGrupe.TabIndex = 3;
            this.cmbGrupe.SelectedIndexChanged += new System.EventHandler(this.cmbGrupe_SelectedIndexChanged);
            // 
            // labelStudentai
            // 
            this.labelStudentai.AutoSize = true;
            this.labelStudentai.Location = new System.Drawing.Point(12, 80);
            this.labelStudentai.Name = "labelStudentai";
            this.labelStudentai.Size = new System.Drawing.Size(80, 13);
            this.labelStudentai.TabIndex = 4;
            this.labelStudentai.Text = "Studentų lentelė";
            // 
            // dgvStudentai
            // 
            this.dgvStudentai.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvStudentai.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStudentai.Location = new System.Drawing.Point(15, 100);
            this.dgvStudentai.Name = "dgvStudentai";
            this.dgvStudentai.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStudentai.Size = new System.Drawing.Size(780, 200);
            this.dgvStudentai.TabIndex = 5;
            this.dgvStudentai.SelectionChanged += new System.EventHandler(this.dgvStudentai_SelectionChanged);
            // 
            // labelPazymiai
            // 
            this.labelPazymiai.AutoSize = true;
            this.labelPazymiai.Location = new System.Drawing.Point(12, 315);
            this.labelPazymiai.Name = "labelPazymiai";
            this.labelPazymiai.Size = new System.Drawing.Size(89, 13);
            this.labelPazymiai.TabIndex = 6;
            this.labelPazymiai.Text = "Studento pažymiai";
            // 
            // dgvPazymiai
            // 
            this.dgvPazymiai.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right))));
            this.dgvPazymiai.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPazymiai.Location = new System.Drawing.Point(15, 335);
            this.dgvPazymiai.Name = "dgvPazymiai";
            this.dgvPazymiai.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPazymiai.Size = new System.Drawing.Size(780, 150);
            this.dgvPazymiai.TabIndex = 7;
            // 
            // labelDalykas
            // 
            this.labelDalykas.AutoSize = true;
            this.labelDalykas.Location = new System.Drawing.Point(12, 500);
            this.labelDalykas.Name = "labelDalykas";
            this.labelDalykas.Size = new System.Drawing.Size(46, 13);
            this.labelDalykas.TabIndex = 8;
            this.labelDalykas.Text = "Dalykas";
            // 
            // cmbDalykas
            // 
            this.cmbDalykas.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDalykas.FormattingEnabled = true;
            this.cmbDalykas.Location = new System.Drawing.Point(70, 497);
            this.cmbDalykas.Name = "cmbDalykas";
            this.cmbDalykas.Size = new System.Drawing.Size(200, 21);
            this.cmbDalykas.TabIndex = 9;
            // 
            // labelPazymys
            // 
            this.labelPazymys.AutoSize = true;
            this.labelPazymys.Location = new System.Drawing.Point(290, 500);
            this.labelPazymys.Name = "labelPazymys";
            this.labelPazymys.Size = new System.Drawing.Size(46, 13);
            this.labelPazymys.TabIndex = 10;
            this.labelPazymys.Text = "Pažymys";
            // 
            // nudPazymys
            // 
            this.nudPazymys.Location = new System.Drawing.Point(345, 497);
            this.nudPazymys.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudPazymys.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudPazymys.Name = "nudPazymys";
            this.nudPazymys.Size = new System.Drawing.Size(60, 20);
            this.nudPazymys.TabIndex = 11;
            this.nudPazymys.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // btnPridetiPazymi
            // 
            this.btnPridetiPazymi.Location = new System.Drawing.Point(430, 495);
            this.btnPridetiPazymi.Name = "btnPridetiPazymi";
            this.btnPridetiPazymi.Size = new System.Drawing.Size(90, 23);
            this.btnPridetiPazymi.TabIndex = 12;
            this.btnPridetiPazymi.Text = "Pridėti";
            this.btnPridetiPazymi.UseVisualStyleBackColor = true;
            this.btnPridetiPazymi.Click += new System.EventHandler(this.btnPridetiPazymi_Click);
            // 
            // btnRedaguotiPazymi
            // 
            this.btnRedaguotiPazymi.Location = new System.Drawing.Point(530, 495);
            this.btnRedaguotiPazymi.Name = "btnRedaguotiPazymi";
            this.btnRedaguotiPazymi.Size = new System.Drawing.Size(90, 23);
            this.btnRedaguotiPazymi.TabIndex = 13;
            this.btnRedaguotiPazymi.Text = "Redaguoti";
            this.btnRedaguotiPazymi.UseVisualStyleBackColor = true;
            this.btnRedaguotiPazymi.Click += new System.EventHandler(this.btnRedaguotiPazymi_Click);
            // 
            // btnTrintiPazymi
            // 
            this.btnTrintiPazymi.Location = new System.Drawing.Point(630, 495);
            this.btnTrintiPazymi.Name = "btnTrintiPazymi";
            this.btnTrintiPazymi.Size = new System.Drawing.Size(90, 23);
            this.btnTrintiPazymi.TabIndex = 14;
            this.btnTrintiPazymi.Text = "Trinti";
            this.btnTrintiPazymi.UseVisualStyleBackColor = true;
            this.btnTrintiPazymi.Click += new System.EventHandler(this.btnTrintiPazymi_Click);
            // 
            // DestytojasForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(814, 531);
            this.Controls.Add(this.btnTrintiPazymi);
            this.Controls.Add(this.btnRedaguotiPazymi);
            this.Controls.Add(this.btnPridetiPazymi);
            this.Controls.Add(this.nudPazymys);
            this.Controls.Add(this.labelPazymys);
            this.Controls.Add(this.cmbDalykas);
            this.Controls.Add(this.labelDalykas);
            this.Controls.Add(this.dgvPazymiai);
            this.Controls.Add(this.labelPazymiai);
            this.Controls.Add(this.dgvStudentai);
            this.Controls.Add(this.labelStudentai);
            this.Controls.Add(this.cmbGrupe);
            this.Controls.Add(this.labelGrupes);
            this.Controls.Add(this.btnAtsijungti);
            this.Controls.Add(this.lblUser);
            this.Name = "DestytojasForm";
            this.Text = "Destytojo langas";
            this.Load += new System.EventHandler(this.DestytojasForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudentai)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPazymiai)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPazymys)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Button btnAtsijungti;
        private System.Windows.Forms.Label labelGrupes;
        private System.Windows.Forms.ComboBox cmbGrupe;
        private System.Windows.Forms.Label labelStudentai;
        private System.Windows.Forms.DataGridView dgvStudentai;
        private System.Windows.Forms.Label labelPazymiai;
        private System.Windows.Forms.DataGridView dgvPazymiai;
        private System.Windows.Forms.Label labelDalykas;
        private System.Windows.Forms.ComboBox cmbDalykas;
        private System.Windows.Forms.Label labelPazymys;
        private System.Windows.Forms.NumericUpDown nudPazymys;
        private System.Windows.Forms.Button btnPridetiPazymi;
        private System.Windows.Forms.Button btnRedaguotiPazymi;
        private System.Windows.Forms.Button btnTrintiPazymi;
    }
}
