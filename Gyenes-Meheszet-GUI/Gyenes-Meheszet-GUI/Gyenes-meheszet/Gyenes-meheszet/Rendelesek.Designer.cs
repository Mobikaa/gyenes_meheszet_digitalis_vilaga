namespace Gyenes_meheszet
{
    partial class Rendelesek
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            label1 = new Label();
            rendelesekDataGrid = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)rendelesekDataGrid).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 238);
            label1.Location = new Point(459, 9);
            label1.Name = "label1";
            label1.Size = new Size(146, 31);
            label1.TabIndex = 0;
            label1.Text = "Rendelések";
            // 
            // rendelesekDataGrid
            // 
            dataGridViewCellStyle1.Font = new Font("Times New Roman", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 238);
            rendelesekDataGrid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            rendelesekDataGrid.BackgroundColor = Color.FromArgb(255, 251, 235);
            rendelesekDataGrid.CellBorderStyle = DataGridViewCellBorderStyle.Sunken;
            rendelesekDataGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            rendelesekDataGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            rendelesekDataGrid.Location = new Point(1, 80);
            rendelesekDataGrid.Name = "rendelesekDataGrid";
            rendelesekDataGrid.Size = new Size(1046, 369);
            rendelesekDataGrid.TabIndex = 1;
            rendelesekDataGrid.CellClick += rendelesekDataGrid_CellClick;
            // 
            // Rendelesek
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 251, 235);
            ClientSize = new Size(1049, 450);
            Controls.Add(rendelesekDataGrid);
            Controls.Add(label1);
            Name = "Rendelesek";
            Text = "Rendelesek";
            Load += Rendelesek_Load;
            ((System.ComponentModel.ISupportInitialize)rendelesekDataGrid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView rendelesekDataGrid;
    }
}