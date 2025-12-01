namespace StudentGradingSystem.Forms
{
    partial class AdminForm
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
            lblTitle = new Label();
            lblUser = new Label();
            btnAtsijungti = new Button();
            btnRodytiGrupes = new Button();
            btnDestytojai = new Button();
            btnStudentai = new Button();
            btnDalykai = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(12, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(173, 20);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Administratoriaus langas";
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Location = new Point(328, 9);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(79, 20);
            lblUser.TabIndex = 1;
            lblUser.Text = "Prisijungęs";
            // 
            // btnAtsijungti
            // 
            btnAtsijungti.Location = new Point(681, 5);
            btnAtsijungti.Name = "btnAtsijungti";
            btnAtsijungti.Size = new Size(94, 29);
            btnAtsijungti.TabIndex = 2;
            btnAtsijungti.Text = "Atsijungti";
            btnAtsijungti.UseVisualStyleBackColor = true;
            btnAtsijungti.Click += btnAtsijungti_Click;
            // 
            // btnRodytiGrupes
            // 
            btnRodytiGrupes.Location = new Point(12, 56);
            btnRodytiGrupes.Name = "btnRodytiGrupes";
            btnRodytiGrupes.Size = new Size(148, 29);
            btnRodytiGrupes.TabIndex = 3;
            btnRodytiGrupes.Text = "Rodyti grupes";
            btnRodytiGrupes.UseVisualStyleBackColor = true;
            btnRodytiGrupes.Click += btnRodytiGrupes_Click;
            // 
            // btnDestytojai
            // 
            btnDestytojai.Location = new Point(187, 56);
            btnDestytojai.Name = "btnDestytojai";
            btnDestytojai.Size = new Size(150, 29);
            btnDestytojai.TabIndex = 4;
            btnDestytojai.Text = "Dėstytojai";
            btnDestytojai.UseVisualStyleBackColor = true;
            btnDestytojai.Click += btnDestytojai_Click;
            // 
            // btnStudentai
            // 
            btnStudentai.Location = new Point(364, 56);
            btnStudentai.Name = "btnStudentai";
            btnStudentai.Size = new Size(146, 29);
            btnStudentai.TabIndex = 5;
            btnStudentai.Text = "Studentai";
            btnStudentai.UseVisualStyleBackColor = true;
            btnStudentai.Click += btnStudentai_Click;
            // 
            // btnDalykai
            // 
            btnDalykai.Location = new Point(531, 56);
            btnDalykai.Name = "btnDalykai";
            btnDalykai.Size = new Size(151, 29);
            btnDalykai.TabIndex = 6;
            btnDalykai.Text = "Dalykai";
            btnDalykai.UseVisualStyleBackColor = true;
            btnDalykai.Click += btnDalykai_Click;
            // 
            // AdminForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnDalykai);
            Controls.Add(btnStudentai);
            Controls.Add(btnDestytojai);
            Controls.Add(btnRodytiGrupes);
            Controls.Add(btnAtsijungti);
            Controls.Add(lblUser);
            Controls.Add(lblTitle);
            Name = "AdminForm";
            Text = "AdminForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblUser;
        private Button btnAtsijungti;
        private Button btnRodytiGrupes;
        private Button btnDestytojai;
        private Button btnStudentai;
        private Button btnDalykai;
    }
}