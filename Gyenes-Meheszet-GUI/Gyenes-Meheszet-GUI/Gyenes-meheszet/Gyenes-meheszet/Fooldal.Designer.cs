namespace Gyenes_meheszet
{
    partial class Fooldal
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
            rendelesekButton = new Button();
            label1 = new Label();
            raktarButton = new Button();
            termekekButton = new Button();
            SuspendLayout();
            // 
            // rendelesekButton
            // 
            rendelesekButton.BackColor = Color.FromArgb(245, 158, 11);
            rendelesekButton.FlatAppearance.BorderColor = Color.Black;
            rendelesekButton.FlatStyle = FlatStyle.Flat;
            rendelesekButton.Font = new Font("Times New Roman", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 238);
            rendelesekButton.ForeColor = Color.FromArgb(255, 251, 235);
            rendelesekButton.Location = new Point(98, 217);
            rendelesekButton.Name = "rendelesekButton";
            rendelesekButton.Size = new Size(122, 56);
            rendelesekButton.TabIndex = 3;
            rendelesekButton.Text = "Rendelések";
            rendelesekButton.UseVisualStyleBackColor = false;
            rendelesekButton.Click += button4_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 238);
            label1.Location = new Point(191, 49);
            label1.Name = "label1";
            label1.Size = new Size(388, 31);
            label1.TabIndex = 4;
            label1.Text = "Gyenes méhészet digitális világa";
            // 
            // raktarButton
            // 
            raktarButton.BackColor = Color.FromArgb(245, 158, 11);
            raktarButton.FlatAppearance.BorderColor = Color.Black;
            raktarButton.FlatStyle = FlatStyle.Flat;
            raktarButton.Font = new Font("Times New Roman", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 238);
            raktarButton.ForeColor = Color.FromArgb(243, 244, 246);
            raktarButton.Location = new Point(531, 217);
            raktarButton.Name = "raktarButton";
            raktarButton.Size = new Size(122, 56);
            raktarButton.TabIndex = 5;
            raktarButton.Text = "Raktár";
            raktarButton.UseVisualStyleBackColor = false;
            raktarButton.Click += button1_Click;
            // 
            // termekekButton
            // 
            termekekButton.BackColor = Color.FromArgb(245, 158, 11);
            termekekButton.FlatAppearance.BorderColor = Color.Black;
            termekekButton.FlatStyle = FlatStyle.Flat;
            termekekButton.Font = new Font("Times New Roman", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 238);
            termekekButton.ForeColor = Color.FromArgb(243, 244, 246);
            termekekButton.Location = new Point(313, 217);
            termekekButton.Name = "termekekButton";
            termekekButton.Size = new Size(122, 56);
            termekekButton.TabIndex = 6;
            termekekButton.Text = "Termékek";
            termekekButton.UseVisualStyleBackColor = false;
            termekekButton.Click += button2_Click;
            // 
            // Fooldal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 251, 235);
            ClientSize = new Size(790, 428);
            Controls.Add(termekekButton);
            Controls.Add(raktarButton);
            Controls.Add(label1);
            Controls.Add(rendelesekButton);
            Name = "Fooldal";
            Text = "Gyenes Méhészet";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button rendelesekButton;
        private Label label1;
        private Button raktarButton;
        private Button termekekButton;
    }
}
