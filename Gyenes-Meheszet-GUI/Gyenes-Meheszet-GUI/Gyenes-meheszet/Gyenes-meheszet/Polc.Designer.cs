namespace Gyenes_meheszet
{
    partial class Polc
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
            ujTermekButton = new Button();
            visszaButton = new Button();
            polcDataGrid = new DataGridView();
            label1 = new Label();
            polcszamLabel = new Label();
            ((System.ComponentModel.ISupportInitialize)polcDataGrid).BeginInit();
            SuspendLayout();
            // 
            // ujTermekButton
            // 
            ujTermekButton.BackColor = Color.FromArgb(245, 158, 11);
            ujTermekButton.FlatAppearance.BorderColor = Color.Black;
            ujTermekButton.FlatStyle = FlatStyle.Flat;
            ujTermekButton.Font = new Font("Times New Roman", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 238);
            ujTermekButton.ForeColor = Color.FromArgb(243, 244, 246);
            ujTermekButton.Location = new Point(207, 393);
            ujTermekButton.Name = "ujTermekButton";
            ujTermekButton.Size = new Size(113, 40);
            ujTermekButton.TabIndex = 16;
            ujTermekButton.Text = "Új termék hozzáadása";
            ujTermekButton.UseVisualStyleBackColor = false;
            // 
            // visszaButton
            // 
            visszaButton.BackColor = Color.FromArgb(245, 158, 11);
            visszaButton.FlatAppearance.BorderColor = Color.Black;
            visszaButton.FlatStyle = FlatStyle.Flat;
            visszaButton.Font = new Font("Times New Roman", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 238);
            visszaButton.ForeColor = Color.FromArgb(243, 244, 246);
            visszaButton.Location = new Point(34, 393);
            visszaButton.Name = "visszaButton";
            visszaButton.Size = new Size(113, 40);
            visszaButton.TabIndex = 15;
            visszaButton.Text = "Vissza";
            visszaButton.UseVisualStyleBackColor = false;
            visszaButton.Click += visszaButton_Click;
            // 
            // polcDataGrid
            // 
            polcDataGrid.BackgroundColor = Color.FromArgb(255, 251, 235);
            polcDataGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            polcDataGrid.Location = new Point(3, 88);
            polcDataGrid.Name = "polcDataGrid";
            polcDataGrid.Size = new Size(368, 277);
            polcDataGrid.TabIndex = 14;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 238);
            label1.Location = new Point(126, 22);
            label1.Name = "label1";
            label1.Size = new Size(65, 31);
            label1.TabIndex = 13;
            label1.Text = "Polc";
            // 
            // polcszamLabel
            // 
            polcszamLabel.AutoSize = true;
            polcszamLabel.Font = new Font("Times New Roman", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 238);
            polcszamLabel.Location = new Point(187, 22);
            polcszamLabel.Name = "polcszamLabel";
            polcszamLabel.Size = new Size(28, 31);
            polcszamLabel.TabIndex = 17;
            polcszamLabel.Text = "0";
            // 
            // Polc
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 251, 235);
            ClientSize = new Size(376, 450);
            Controls.Add(polcszamLabel);
            Controls.Add(ujTermekButton);
            Controls.Add(visszaButton);
            Controls.Add(polcDataGrid);
            Controls.Add(label1);
            Name = "Polc";
            Text = "Polc";
            ((System.ComponentModel.ISupportInitialize)polcDataGrid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button ujTermekButton;
        private Button visszaButton;
        private DataGridView polcDataGrid;
        private Label label1;
        private Label polcszamLabel;
    }
}