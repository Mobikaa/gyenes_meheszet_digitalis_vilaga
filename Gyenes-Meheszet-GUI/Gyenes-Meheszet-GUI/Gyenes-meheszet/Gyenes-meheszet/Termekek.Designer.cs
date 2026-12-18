namespace Gyenes_meheszet
{
    partial class Termekek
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
            termekDataGrid = new DataGridView();
            visszaButton = new Button();
            ujTermekButton = new Button();
            ((System.ComponentModel.ISupportInitialize)termekDataGrid).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 238);
            label1.Location = new Point(257, 9);
            label1.Name = "label1";
            label1.Size = new Size(230, 31);
            label1.TabIndex = 1;
            label1.Text = "Termékek kezelése";
            // 
            // termekDataGrid
            // 
            termekDataGrid.BackgroundColor = Color.FromArgb(255, 251, 235);
            termekDataGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            termekDataGrid.Location = new Point(0, 83);
            termekDataGrid.Name = "termekDataGrid";
            termekDataGrid.Size = new Size(860, 277);
            termekDataGrid.TabIndex = 2;
            termekDataGrid.CellClick += termekDataGrid_CellClick;
            termekDataGrid.CellDoubleClick += termekDataGrid_CellDoubleClick;
            termekDataGrid.RowHeaderMouseClick += termekDataGrid_RowHeaderMouseClick;
            // 
            // visszaButton
            // 
            visszaButton.BackColor = Color.FromArgb(245, 158, 11);
            visszaButton.FlatAppearance.BorderColor = Color.Black;
            visszaButton.FlatStyle = FlatStyle.Flat;
            visszaButton.Font = new Font("Times New Roman", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 238);
            visszaButton.ForeColor = Color.FromArgb(243, 244, 246);
            visszaButton.Location = new Point(168, 385);
            visszaButton.Name = "visszaButton";
            visszaButton.Size = new Size(113, 40);
            visszaButton.TabIndex = 11;
            visszaButton.Text = "Vissza";
            visszaButton.UseVisualStyleBackColor = false;
            visszaButton.Click += visszaButton_Click;
            // 
            // ujTermekButton
            // 
            ujTermekButton.BackColor = Color.FromArgb(245, 158, 11);
            ujTermekButton.FlatAppearance.BorderColor = Color.Black;
            ujTermekButton.FlatStyle = FlatStyle.Flat;
            ujTermekButton.Font = new Font("Times New Roman", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 238);
            ujTermekButton.ForeColor = Color.FromArgb(243, 244, 246);
            ujTermekButton.Location = new Point(427, 385);
            ujTermekButton.Name = "ujTermekButton";
            ujTermekButton.Size = new Size(113, 40);
            ujTermekButton.TabIndex = 12;
            ujTermekButton.Text = "Új termék hozzáadása";
            ujTermekButton.UseVisualStyleBackColor = false;
            ujTermekButton.Click += button1_Click;
            // 
            // Termekek
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 251, 235);
            ClientSize = new Size(859, 450);
            Controls.Add(ujTermekButton);
            Controls.Add(visszaButton);
            Controls.Add(termekDataGrid);
            Controls.Add(label1);
            Name = "Termekek";
            Text = "Termekek";
            Load += Termekek_Load;
            ((System.ComponentModel.ISupportInitialize)termekDataGrid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView termekDataGrid;
        private Button visszaButton;
        private Button ujTermekButton;
    }
}