namespace Gyenes_meheszet
{
    partial class PolcTermekSzerkesztes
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
            termekCombo = new ComboBox();
            label2 = new Label();
            label1 = new Label();
            mennyisegNum = new NumericUpDown();
            mentesButton = new Button();
            visszaButton = new Button();
            cimLabel = new Label();
            ((System.ComponentModel.ISupportInitialize)mennyisegNum).BeginInit();
            SuspendLayout();
            // 
            // termekCombo
            // 
            termekCombo.FormattingEnabled = true;
            termekCombo.Location = new Point(102, 88);
            termekCombo.Name = "termekCombo";
            termekCombo.Size = new Size(182, 23);
            termekCombo.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 238);
            label2.Location = new Point(13, 90);
            label2.Name = "label2";
            label2.Size = new Size(56, 17);
            label2.TabIndex = 15;
            label2.Text = "Termék:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 238);
            label1.Location = new Point(13, 141);
            label1.Name = "label1";
            label1.Size = new Size(75, 17);
            label1.TabIndex = 16;
            label1.Text = "Mennyiség:";
            // 
            // mennyisegNum
            // 
            mennyisegNum.Location = new Point(102, 140);
            mennyisegNum.Maximum = new decimal(new int[] { 99999, 0, 0, 0 });
            mennyisegNum.Name = "mennyisegNum";
            mennyisegNum.Size = new Size(182, 23);
            mennyisegNum.TabIndex = 17;
            // 
            // mentesButton
            // 
            mentesButton.BackColor = Color.FromArgb(245, 158, 11);
            mentesButton.FlatAppearance.BorderColor = Color.Black;
            mentesButton.FlatStyle = FlatStyle.Flat;
            mentesButton.Font = new Font("Times New Roman", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 238);
            mentesButton.ForeColor = Color.FromArgb(243, 244, 246);
            mentesButton.Location = new Point(171, 220);
            mentesButton.Name = "mentesButton";
            mentesButton.Size = new Size(113, 40);
            mentesButton.TabIndex = 19;
            mentesButton.Text = "Mentés";
            mentesButton.UseVisualStyleBackColor = false;
            // 
            // visszaButton
            // 
            visszaButton.BackColor = Color.FromArgb(245, 158, 11);
            visszaButton.FlatAppearance.BorderColor = Color.Black;
            visszaButton.FlatStyle = FlatStyle.Flat;
            visszaButton.Font = new Font("Times New Roman", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 238);
            visszaButton.ForeColor = Color.FromArgb(243, 244, 246);
            visszaButton.Location = new Point(31, 220);
            visszaButton.Name = "visszaButton";
            visszaButton.Size = new Size(113, 40);
            visszaButton.TabIndex = 18;
            visszaButton.Text = "Vissza";
            visszaButton.UseVisualStyleBackColor = false;
            visszaButton.Click += visszaButton_Click;
            // 
            // cimLabel
            // 
            cimLabel.AutoSize = true;
            cimLabel.Font = new Font("Times New Roman", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 238);
            cimLabel.Location = new Point(45, 9);
            cimLabel.Name = "cimLabel";
            cimLabel.Size = new Size(229, 31);
            cimLabel.TabIndex = 20;
            cimLabel.Text = "Termék hozzáadás";
            // 
            // PolcTermekSzerkesztes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 251, 235);
            ClientSize = new Size(325, 281);
            Controls.Add(cimLabel);
            Controls.Add(mentesButton);
            Controls.Add(visszaButton);
            Controls.Add(mennyisegNum);
            Controls.Add(label1);
            Controls.Add(label2);
            Controls.Add(termekCombo);
            Name = "PolcTermekSzerkesztes";
            Text = "PolcTermekSzerkesztes";
            ((System.ComponentModel.ISupportInitialize)mennyisegNum).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox termekCombo;
        private Label label2;
        private Label label1;
        private NumericUpDown mennyisegNum;
        private Button mentesButton;
        private Button visszaButton;
        private Label cimLabel;
    }
}