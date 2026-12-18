namespace Gyenes_meheszet
{
    partial class UjTermek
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
            label1 = new Label();
            visszaButton = new Button();
            mentesButton = new Button();
            label2 = new Label();
            nevText = new TextBox();
            label3 = new Label();
            arNum = new NumericUpDown();
            label4 = new Label();
            leirasText = new RichTextBox();
            sulyNum = new NumericUpDown();
            label5 = new Label();
            label6 = new Label();
            kepText = new TextBox();
            minNum = new NumericUpDown();
            label7 = new Label();
            ((System.ComponentModel.ISupportInitialize)arNum).BeginInit();
            ((System.ComponentModel.ISupportInitialize)sulyNum).BeginInit();
            ((System.ComponentModel.ISupportInitialize)minNum).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 238);
            label1.Location = new Point(64, 9);
            label1.Name = "label1";
            label1.Size = new Size(272, 31);
            label1.TabIndex = 2;
            label1.Text = "Új termék hozzáadása";
            // 
            // visszaButton
            // 
            visszaButton.BackColor = Color.FromArgb(245, 158, 11);
            visszaButton.FlatAppearance.BorderColor = Color.Black;
            visszaButton.FlatStyle = FlatStyle.Flat;
            visszaButton.Font = new Font("Times New Roman", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 238);
            visszaButton.ForeColor = Color.FromArgb(243, 244, 246);
            visszaButton.Location = new Point(27, 398);
            visszaButton.Name = "visszaButton";
            visszaButton.Size = new Size(113, 40);
            visszaButton.TabIndex = 12;
            visszaButton.Text = "Vissza";
            visszaButton.UseVisualStyleBackColor = false;
            visszaButton.Click += visszaButton_Click;
            // 
            // mentesButton
            // 
            mentesButton.BackColor = Color.FromArgb(245, 158, 11);
            mentesButton.FlatAppearance.BorderColor = Color.Black;
            mentesButton.FlatStyle = FlatStyle.Flat;
            mentesButton.Font = new Font("Times New Roman", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 238);
            mentesButton.ForeColor = Color.FromArgb(243, 244, 246);
            mentesButton.Location = new Point(239, 398);
            mentesButton.Name = "mentesButton";
            mentesButton.Size = new Size(113, 40);
            mentesButton.TabIndex = 13;
            mentesButton.Text = "Mentés";
            mentesButton.UseVisualStyleBackColor = false;
            mentesButton.Click += mentesButton_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 238);
            label2.Location = new Point(12, 75);
            label2.Name = "label2";
            label2.Size = new Size(36, 17);
            label2.TabIndex = 14;
            label2.Text = "Név:";
            // 
            // nevText
            // 
            nevText.Location = new Point(120, 75);
            nevText.Name = "nevText";
            nevText.Size = new Size(207, 23);
            nevText.TabIndex = 15;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 238);
            label3.Location = new Point(12, 104);
            label3.Name = "label3";
            label3.Size = new Size(27, 17);
            label3.TabIndex = 16;
            label3.Text = "Ár:";
            // 
            // arNum
            // 
            arNum.Location = new Point(120, 104);
            arNum.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            arNum.Name = "arNum";
            arNum.Size = new Size(207, 23);
            arNum.TabIndex = 17;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 238);
            label4.Location = new Point(12, 208);
            label4.Name = "label4";
            label4.Size = new Size(48, 17);
            label4.TabIndex = 18;
            label4.Text = "Leírás:";
            // 
            // leirasText
            // 
            leirasText.Location = new Point(120, 208);
            leirasText.Name = "leirasText";
            leirasText.Size = new Size(207, 96);
            leirasText.TabIndex = 20;
            leirasText.Text = "";
            // 
            // sulyNum
            // 
            sulyNum.Location = new Point(120, 133);
            sulyNum.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            sulyNum.Name = "sulyNum";
            sulyNum.Size = new Size(207, 23);
            sulyNum.TabIndex = 22;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 238);
            label5.Location = new Point(12, 134);
            label5.Name = "label5";
            label5.Size = new Size(36, 17);
            label5.TabIndex = 21;
            label5.Text = "Súly:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 238);
            label6.Location = new Point(12, 333);
            label6.Name = "label6";
            label6.Size = new Size(60, 17);
            label6.TabIndex = 23;
            label6.Text = "Kép link:";
            // 
            // kepText
            // 
            kepText.Location = new Point(120, 327);
            kepText.Name = "kepText";
            kepText.Size = new Size(207, 23);
            kepText.TabIndex = 24;
            // 
            // minNum
            // 
            minNum.Location = new Point(120, 162);
            minNum.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            minNum.Name = "minNum";
            minNum.Size = new Size(207, 23);
            minNum.TabIndex = 26;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 238);
            label7.Location = new Point(12, 162);
            label7.Name = "label7";
            label7.Size = new Size(66, 17);
            label7.TabIndex = 25;
            label7.Text = "Minimum:";
            // 
            // UjTermek
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 251, 235);
            ClientSize = new Size(410, 450);
            Controls.Add(minNum);
            Controls.Add(label7);
            Controls.Add(kepText);
            Controls.Add(label6);
            Controls.Add(sulyNum);
            Controls.Add(label5);
            Controls.Add(leirasText);
            Controls.Add(label4);
            Controls.Add(arNum);
            Controls.Add(label3);
            Controls.Add(nevText);
            Controls.Add(label2);
            Controls.Add(mentesButton);
            Controls.Add(visszaButton);
            Controls.Add(label1);
            Name = "UjTermek";
            Text = "UjTermek";
            Load += UjTermek_Load;
            ((System.ComponentModel.ISupportInitialize)arNum).EndInit();
            ((System.ComponentModel.ISupportInitialize)sulyNum).EndInit();
            ((System.ComponentModel.ISupportInitialize)minNum).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button visszaButton;
        private Button mentesButton;
        private Label label2;
        private TextBox nevText;
        private Label label3;
        private NumericUpDown arNum;
        private Label label4;
        private RichTextBox leirasText;
        private NumericUpDown sulyNum;
        private Label label5;
        private Label label6;
        private TextBox kepText;
        private NumericUpDown minNum;
        private Label label7;
    }
}