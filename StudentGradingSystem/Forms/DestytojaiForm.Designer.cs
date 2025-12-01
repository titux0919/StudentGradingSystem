using System;
using System.Windows.Forms;

namespace StudentGradingSystem.Forms
{
    partial class DestytojaiForm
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
            dgvDestytojai = new DataGridView();
            btnPrideti = new Button();
            btnUzdaryti = new Button();
            btnRedaguoti = new Button();
            btnTrinti = new Button();
            label1 = new Label();
            label2 = new Label();
            txtVardas = new TextBox();
            txtPavarde = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvDestytojai).BeginInit();
            SuspendLayout();
            // 
            // dgvDestytojai
            // 
            dgvDestytojai.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDestytojai.Dock = DockStyle.Left;
            dgvDestytojai.Location = new Point(0, 0);
            dgvDestytojai.Name = "dgvDestytojai";
            dgvDestytojai.RowHeadersWidth = 51;
            dgvDestytojai.Size = new Size(604, 440);
            dgvDestytojai.TabIndex = 0;
            dgvDestytojai.SelectionChanged += dgvDestytojai_SelectionChanged;
            // 
            // btnPrideti
            // 
            btnPrideti.Location = new Point(693, 160);
            btnPrideti.Name = "btnPrideti";
            btnPrideti.Size = new Size(68, 29);
            btnPrideti.TabIndex = 7;
            btnPrideti.Text = "Pridėti";
            btnPrideti.UseVisualStyleBackColor = true;
            btnPrideti.Click += btnPrideti_Click;
            // 
            // btnUzdaryti
            // 
            btnUzdaryti.Location = new Point(770, 220);
            btnUzdaryti.Name = "btnUzdaryti";
            btnUzdaryti.Size = new Size(190, 29);
            btnUzdaryti.TabIndex = 10;
            btnUzdaryti.Text = "Uždaryti";
            btnUzdaryti.UseVisualStyleBackColor = true;
            btnUzdaryti.Click += btnUzdaryti_Click;
            // 
            // btnRedaguoti
            // 
            btnRedaguoti.Location = new Point(812, 160);
            btnRedaguoti.Name = "btnRedaguoti";
            btnRedaguoti.Size = new Size(98, 29);
            btnRedaguoti.TabIndex = 8;
            btnRedaguoti.Text = "Redaguoti";
            btnRedaguoti.UseVisualStyleBackColor = true;
            btnRedaguoti.Click += btnRedaguoti_Click;
            // 
            // btnTrinti
            // 
            btnTrinti.Location = new Point(973, 160);
            btnTrinti.Name = "btnTrinti";
            btnTrinti.Size = new Size(68, 29);
            btnTrinti.TabIndex = 9;
            btnTrinti.Text = "Trinti";
            btnTrinti.UseVisualStyleBackColor = true;
            btnTrinti.Click += btnTrinti_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(719, 71);
            label1.Name = "label1";
            label1.Size = new Size(60, 20);
            label1.TabIndex = 1;
            label1.Text = "Vardas :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(719, 110);
            label2.Name = "label2";
            label2.Size = new Size(68, 20);
            label2.TabIndex = 3;
            label2.Text = "Pavardė :";
            // 
            // txtVardas
            // 
            txtVardas.Location = new Point(812, 67);
            txtVardas.Name = "txtVardas";
            txtVardas.Size = new Size(125, 27);
            txtVardas.TabIndex = 2;
            // 
            // txtPavarde
            // 
            txtPavarde.Location = new Point(812, 107);
            txtPavarde.Name = "txtPavarde";
            txtPavarde.Size = new Size(125, 27);
            txtPavarde.TabIndex = 4;
            // 
            // DestytojaiForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1145, 440);
            Controls.Add(btnUzdaryti);
            Controls.Add(btnTrinti);
            Controls.Add(btnRedaguoti);
            Controls.Add(btnPrideti);
            Controls.Add(txtPavarde);
            Controls.Add(label2);
            Controls.Add(txtVardas);
            Controls.Add(label1);
            Controls.Add(dgvDestytojai);
            Name = "DestytojaiForm";
            Text = "DestytojaiForm";
            Load += DestytojaiForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDestytojai).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DataGridView dgvDestytojai;
        private System.Windows.Forms.Button btnPrideti;
        private System.Windows.Forms.Button btnUzdaryti;
        private System.Windows.Forms.Button btnRedaguoti;
        private System.Windows.Forms.Button btnTrinti;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtVardas;
        private System.Windows.Forms.TextBox txtPavarde;
    }
}
