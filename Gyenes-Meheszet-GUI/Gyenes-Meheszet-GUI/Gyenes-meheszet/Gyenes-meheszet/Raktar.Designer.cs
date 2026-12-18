namespace Gyenes_meheszet
{
    partial class Raktar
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Raktar));
            visszaButton = new Button();
            label1 = new Label();
            polc1Button = new Button();
            polc2Button = new Button();
            polc3Button = new Button();
            SuspendLayout();
            // 
            // visszaButton
            // 
            visszaButton.BackColor = Color.FromArgb(245, 158, 11);
            visszaButton.FlatAppearance.BorderColor = Color.Black;
            visszaButton.FlatStyle = FlatStyle.Flat;
            visszaButton.Font = new Font("Times New Roman", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 238);
            visszaButton.ForeColor = Color.FromArgb(243, 244, 246);
            visszaButton.Location = new Point(320, 381);
            visszaButton.Name = "visszaButton";
            visszaButton.Size = new Size(113, 40);
            visszaButton.TabIndex = 11;
            visszaButton.Text = "Vissza";
            visszaButton.UseVisualStyleBackColor = false;
            visszaButton.Click += visszaButton_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 238);
            label1.Location = new Point(335, 9);
            label1.Name = "label1";
            label1.Size = new Size(98, 31);
            label1.TabIndex = 12;
            label1.Text = "Raktár";
            // 
            // polc1Button
            // 
            polc1Button.BackColor = Color.FromArgb(245, 158, 11);
            polc1Button.BackgroundImage = (Image)resources.GetObject("polc1Button.BackgroundImage");
            polc1Button.FlatAppearance.BorderColor = Color.Black;
            polc1Button.FlatStyle = FlatStyle.Flat;
            polc1Button.Font = new Font("Times New Roman", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 238);
            polc1Button.ForeColor = Color.FromArgb(243, 244, 246);
            polc1Button.Location = new Point(91, 82);
            polc1Button.Name = "polc1Button";
            polc1Button.Size = new Size(113, 245);
            polc1Button.TabIndex = 13;
            polc1Button.Text = "Polc 1";
            polc1Button.UseVisualStyleBackColor = false;
            // 
            // polc2Button
            // 
            polc2Button.BackColor = Color.FromArgb(245, 158, 11);
            polc2Button.BackgroundImage = (Image)resources.GetObject("polc2Button.BackgroundImage");
            polc2Button.FlatAppearance.BorderColor = Color.Black;
            polc2Button.FlatStyle = FlatStyle.Flat;
            polc2Button.Font = new Font("Times New Roman", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 238);
            polc2Button.ForeColor = Color.FromArgb(243, 244, 246);
            polc2Button.Location = new Point(320, 82);
            polc2Button.Name = "polc2Button";
            polc2Button.Size = new Size(113, 245);
            polc2Button.TabIndex = 14;
            polc2Button.Text = "Polc 2";
            polc2Button.UseVisualStyleBackColor = false;
            // 
            // polc3Button
            // 
            polc3Button.BackColor = Color.FromArgb(245, 158, 11);
            polc3Button.BackgroundImage = (Image)resources.GetObject("polc3Button.BackgroundImage");
            polc3Button.FlatAppearance.BorderColor = Color.Black;
            polc3Button.FlatStyle = FlatStyle.Flat;
            polc3Button.Font = new Font("Times New Roman", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 238);
            polc3Button.ForeColor = Color.FromArgb(243, 244, 246);
            polc3Button.Location = new Point(576, 82);
            polc3Button.Name = "polc3Button";
            polc3Button.Size = new Size(113, 245);
            polc3Button.TabIndex = 15;
            polc3Button.Text = "Polc 3";
            polc3Button.UseVisualStyleBackColor = false;
            // 
            // Raktar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 251, 235);
            ClientSize = new Size(800, 450);
            Controls.Add(polc3Button);
            Controls.Add(polc2Button);
            Controls.Add(polc1Button);
            Controls.Add(label1);
            Controls.Add(visszaButton);
            Name = "Raktar";
            Text = "Raktar";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button visszaButton;
        private Label label1;
        private Button polc1Button;
        private Button polc2Button;
        private Button polc3Button;
    }
}