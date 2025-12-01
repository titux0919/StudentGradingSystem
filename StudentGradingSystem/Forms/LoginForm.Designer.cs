namespace StudentGradingSystem
{
    partial class LoginForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txtVardas = new TextBox();
            label2 = new Label();
            txtSlaptazodis = new TextBox();
            btnPrisijungti = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(251, 164);
            label1.Name = "label1";
            label1.Size = new Size(52, 20);
            label1.TabIndex = 0;
            label1.Text = "vardas";
            // 
            // txtVardas
            // 
            txtVardas.Location = new Point(381, 157);
            txtVardas.Name = "txtVardas";
            txtVardas.Size = new Size(125, 27);
            txtVardas.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(251, 212);
            label2.Name = "label2";
            label2.Size = new Size(84, 20);
            label2.TabIndex = 2;
            label2.Text = "slaptažodis";
            // 
            // txtSlaptazodis
            // 
            txtSlaptazodis.Location = new Point(381, 209);
            txtSlaptazodis.Name = "txtSlaptazodis";
            txtSlaptazodis.Size = new Size(166, 27);
            txtSlaptazodis.TabIndex = 3;
            txtSlaptazodis.UseSystemPasswordChar = true;
            // 
            // btnPrisijungti
            // 
            btnPrisijungti.Location = new Point(340, 281);
            btnPrisijungti.Name = "btnPrisijungti";
            btnPrisijungti.Size = new Size(93, 29);
            btnPrisijungti.TabIndex = 4;
            btnPrisijungti.Text = "Prisijungti";
            btnPrisijungti.UseVisualStyleBackColor = true;
            btnPrisijungti.Click += btnPrisijungti_Click_1;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnPrisijungti);
            Controls.Add(txtSlaptazodis);
            Controls.Add(label2);
            Controls.Add(txtVardas);
            Controls.Add(label1);
            Name = "LoginForm";
            Text = "Prisijungimas";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtVardas;
        private Label label2;
        private TextBox txtSlaptazodis;
        private Button btnPrisijungti;
    }
}
