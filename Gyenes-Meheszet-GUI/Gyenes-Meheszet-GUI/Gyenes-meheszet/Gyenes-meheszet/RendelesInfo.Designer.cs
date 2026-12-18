namespace Gyenes_meheszet
{
    partial class RendelesInfo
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
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            termekekDataGrid = new DataGridView();
            visszaButton = new Button();
            keszButton = new Button();
            nevLabel = new Label();
            emailLabel = new Label();
            telefonszamLabel = new Label();
            orszagLabel = new Label();
            telepulesLabel = new Label();
            cimLabel = new Label();
            label10 = new Label();
            raktarButton = new Button();
            szamlaCimLabel = new Label();
            szamlaTelepulesLabel = new Label();
            szamlaOrszagLabel = new Label();
            label14 = new Label();
            label15 = new Label();
            label16 = new Label();
            label17 = new Label();
            szamlaNevLabel = new Label();
            label19 = new Label();
            szamlaTeljesArLabel = new Label();
            szamlaTeljesSulyLabel = new Label();
            ((System.ComponentModel.ISupportInitialize)termekekDataGrid).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 238);
            label1.Location = new Point(334, 9);
            label1.Name = "label1";
            label1.Size = new Size(221, 31);
            label1.TabIndex = 0;
            label1.Text = "Rendelés részletei";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 238);
            label2.Location = new Point(12, 117);
            label2.Name = "label2";
            label2.Size = new Size(36, 17);
            label2.TabIndex = 1;
            label2.Text = "Név:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 238);
            label3.Location = new Point(12, 145);
            label3.Name = "label3";
            label3.Size = new Size(44, 17);
            label3.TabIndex = 2;
            label3.Text = "Email:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 238);
            label4.Location = new Point(12, 172);
            label4.Name = "label4";
            label4.Size = new Size(85, 17);
            label4.TabIndex = 3;
            label4.Text = "Telefonszám:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 238);
            label5.Location = new Point(12, 89);
            label5.Name = "label5";
            label5.Size = new Size(129, 17);
            label5.TabIndex = 4;
            label5.Text = "Személyes adatok:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 238);
            label6.Location = new Point(282, 89);
            label6.Name = "label6";
            label6.Size = new Size(117, 17);
            label6.TabIndex = 8;
            label6.Text = "Szállítási adatok:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 238);
            label7.Location = new Point(282, 172);
            label7.Name = "label7";
            label7.Size = new Size(35, 17);
            label7.TabIndex = 7;
            label7.Text = "Cím:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 238);
            label8.Location = new Point(282, 145);
            label8.Name = "label8";
            label8.Size = new Size(66, 17);
            label8.TabIndex = 6;
            label8.Text = "Település:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 238);
            label9.Location = new Point(282, 117);
            label9.Name = "label9";
            label9.Size = new Size(53, 17);
            label9.TabIndex = 5;
            label9.Text = "Ország:";
            // 
            // termekekDataGrid
            // 
            termekekDataGrid.BackgroundColor = Color.FromArgb(255, 251, 235);
            termekekDataGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            termekekDataGrid.Location = new Point(2, 222);
            termekekDataGrid.Name = "termekekDataGrid";
            termekekDataGrid.Size = new Size(489, 203);
            termekekDataGrid.TabIndex = 9;
            // 
            // visszaButton
            // 
            visszaButton.BackColor = Color.FromArgb(245, 158, 11);
            visszaButton.FlatAppearance.BorderColor = Color.Black;
            visszaButton.FlatStyle = FlatStyle.Flat;
            visszaButton.Font = new Font("Times New Roman", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 238);
            visszaButton.ForeColor = Color.FromArgb(243, 244, 246);
            visszaButton.Location = new Point(103, 446);
            visszaButton.Name = "visszaButton";
            visszaButton.Size = new Size(113, 40);
            visszaButton.TabIndex = 10;
            visszaButton.Text = "Vissza";
            visszaButton.UseVisualStyleBackColor = false;
            visszaButton.Click += visszaButton_Click;
            // 
            // keszButton
            // 
            keszButton.BackColor = Color.FromArgb(245, 158, 11);
            keszButton.FlatAppearance.BorderColor = Color.Black;
            keszButton.FlatStyle = FlatStyle.Flat;
            keszButton.Font = new Font("Times New Roman", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 238);
            keszButton.ForeColor = Color.FromArgb(243, 244, 246);
            keszButton.Location = new Point(621, 446);
            keszButton.Name = "keszButton";
            keszButton.Size = new Size(113, 40);
            keszButton.TabIndex = 11;
            keszButton.Text = "Kész";
            keszButton.UseVisualStyleBackColor = false;
            keszButton.Click += keszButton_Click;
            // 
            // nevLabel
            // 
            nevLabel.AutoSize = true;
            nevLabel.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 238);
            nevLabel.Location = new Point(75, 117);
            nevLabel.Name = "nevLabel";
            nevLabel.Size = new Size(66, 17);
            nevLabel.TabIndex = 12;
            nevLabel.Text = "NevLabel";
            // 
            // emailLabel
            // 
            emailLabel.AutoSize = true;
            emailLabel.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 238);
            emailLabel.Location = new Point(75, 145);
            emailLabel.Name = "emailLabel";
            emailLabel.Size = new Size(74, 17);
            emailLabel.TabIndex = 13;
            emailLabel.Text = "EmailLabel";
            // 
            // telefonszamLabel
            // 
            telefonszamLabel.AutoSize = true;
            telefonszamLabel.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 238);
            telefonszamLabel.Location = new Point(103, 172);
            telefonszamLabel.Name = "telefonszamLabel";
            telefonszamLabel.Size = new Size(115, 17);
            telefonszamLabel.TabIndex = 14;
            telefonszamLabel.Text = "TelefonszamLabel";
            // 
            // orszagLabel
            // 
            orszagLabel.AutoSize = true;
            orszagLabel.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 238);
            orszagLabel.Location = new Point(348, 117);
            orszagLabel.Name = "orszagLabel";
            orszagLabel.Size = new Size(83, 17);
            orszagLabel.TabIndex = 15;
            orszagLabel.Text = "OrszagLabel";
            // 
            // telepulesLabel
            // 
            telepulesLabel.AutoSize = true;
            telepulesLabel.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 238);
            telepulesLabel.Location = new Point(365, 145);
            telepulesLabel.Name = "telepulesLabel";
            telepulesLabel.Size = new Size(96, 17);
            telepulesLabel.TabIndex = 16;
            telepulesLabel.Text = "TelepulesLabel";
            // 
            // cimLabel
            // 
            cimLabel.AutoSize = true;
            cimLabel.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 238);
            cimLabel.Location = new Point(334, 172);
            cimLabel.Name = "cimLabel";
            cimLabel.Size = new Size(65, 17);
            cimLabel.TabIndex = 17;
            cimLabel.Text = "CímLabel";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 238);
            label10.Location = new Point(12, 202);
            label10.Name = "label10";
            label10.Size = new Size(83, 19);
            label10.TabIndex = 18;
            label10.Text = "Termékek:";
            // 
            // raktarButton
            // 
            raktarButton.BackColor = Color.FromArgb(245, 158, 11);
            raktarButton.FlatAppearance.BorderColor = Color.Black;
            raktarButton.FlatStyle = FlatStyle.Flat;
            raktarButton.Font = new Font("Times New Roman", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 238);
            raktarButton.ForeColor = Color.FromArgb(243, 244, 246);
            raktarButton.Location = new Point(378, 446);
            raktarButton.Name = "raktarButton";
            raktarButton.Size = new Size(113, 40);
            raktarButton.TabIndex = 19;
            raktarButton.Text = "Raktár";
            raktarButton.UseVisualStyleBackColor = false;
            raktarButton.Click += button1_Click;
            // 
            // szamlaCimLabel
            // 
            szamlaCimLabel.AutoSize = true;
            szamlaCimLabel.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 238);
            szamlaCimLabel.Location = new Point(653, 204);
            szamlaCimLabel.Name = "szamlaCimLabel";
            szamlaCimLabel.Size = new Size(107, 17);
            szamlaCimLabel.TabIndex = 26;
            szamlaCimLabel.Text = "SzamlaCímLabel";
            // 
            // szamlaTelepulesLabel
            // 
            szamlaTelepulesLabel.AutoSize = true;
            szamlaTelepulesLabel.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 238);
            szamlaTelepulesLabel.Location = new Point(680, 172);
            szamlaTelepulesLabel.Name = "szamlaTelepulesLabel";
            szamlaTelepulesLabel.Size = new Size(138, 17);
            szamlaTelepulesLabel.TabIndex = 25;
            szamlaTelepulesLabel.Text = "SzamlaTelepulesLabel";
            // 
            // szamlaOrszagLabel
            // 
            szamlaOrszagLabel.AutoSize = true;
            szamlaOrszagLabel.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 238);
            szamlaOrszagLabel.Location = new Point(667, 145);
            szamlaOrszagLabel.Name = "szamlaOrszagLabel";
            szamlaOrszagLabel.Size = new Size(125, 17);
            szamlaOrszagLabel.TabIndex = 24;
            szamlaOrszagLabel.Text = "SzamlaOrszagLabel";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 238);
            label14.Location = new Point(601, 89);
            label14.Name = "label14";
            label14.Size = new Size(129, 17);
            label14.TabIndex = 23;
            label14.Text = "Számlázási adatok:";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 238);
            label15.Location = new Point(601, 204);
            label15.Name = "label15";
            label15.Size = new Size(35, 17);
            label15.TabIndex = 22;
            label15.Text = "Cím:";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 238);
            label16.Location = new Point(601, 172);
            label16.Name = "label16";
            label16.Size = new Size(66, 17);
            label16.TabIndex = 21;
            label16.Text = "Település:";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 238);
            label17.Location = new Point(601, 145);
            label17.Name = "label17";
            label17.Size = new Size(53, 17);
            label17.TabIndex = 20;
            label17.Text = "Ország:";
            // 
            // szamlaNevLabel
            // 
            szamlaNevLabel.AutoSize = true;
            szamlaNevLabel.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 238);
            szamlaNevLabel.Location = new Point(667, 117);
            szamlaNevLabel.Name = "szamlaNevLabel";
            szamlaNevLabel.Size = new Size(108, 17);
            szamlaNevLabel.TabIndex = 28;
            szamlaNevLabel.Text = "SzamlaNevLabel";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 238);
            label19.Location = new Point(601, 117);
            label19.Name = "label19";
            label19.Size = new Size(36, 17);
            label19.TabIndex = 27;
            label19.Text = "Név:";
            // 
            // szamlaTeljesArLabel
            // 
            szamlaTeljesArLabel.AutoSize = true;
            szamlaTeljesArLabel.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 238);
            szamlaTeljesArLabel.Location = new Point(601, 236);
            szamlaTeljesArLabel.Name = "szamlaTeljesArLabel";
            szamlaTeljesArLabel.Size = new Size(133, 17);
            szamlaTeljesArLabel.TabIndex = 30;
            szamlaTeljesArLabel.Text = "SzamlaTeljesArLabel";
            // 
            // szamlaTeljesSulyLabel
            // 
            szamlaTeljesSulyLabel.AutoSize = true;
            szamlaTeljesSulyLabel.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 238);
            szamlaTeljesSulyLabel.Location = new Point(601, 267);
            szamlaTeljesSulyLabel.Name = "szamlaTeljesSulyLabel";
            szamlaTeljesSulyLabel.Size = new Size(142, 17);
            szamlaTeljesSulyLabel.TabIndex = 32;
            szamlaTeljesSulyLabel.Text = "SzamlaTeljesSulyLabel";
            // 
            // RendelesInfo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 251, 235);
            ClientSize = new Size(903, 526);
            Controls.Add(szamlaTeljesSulyLabel);
            Controls.Add(szamlaTeljesArLabel);
            Controls.Add(szamlaNevLabel);
            Controls.Add(label19);
            Controls.Add(szamlaCimLabel);
            Controls.Add(szamlaTelepulesLabel);
            Controls.Add(szamlaOrszagLabel);
            Controls.Add(label14);
            Controls.Add(label15);
            Controls.Add(label16);
            Controls.Add(label17);
            Controls.Add(raktarButton);
            Controls.Add(label10);
            Controls.Add(cimLabel);
            Controls.Add(telepulesLabel);
            Controls.Add(orszagLabel);
            Controls.Add(telefonszamLabel);
            Controls.Add(emailLabel);
            Controls.Add(nevLabel);
            Controls.Add(keszButton);
            Controls.Add(visszaButton);
            Controls.Add(termekekDataGrid);
            Controls.Add(label6);
            Controls.Add(label7);
            Controls.Add(label8);
            Controls.Add(label9);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "RendelesInfo";
            Text = "RendelesInfo";
            ((System.ComponentModel.ISupportInitialize)termekekDataGrid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private DataGridView termekekDataGrid;
        private Button visszaButton;
        private Button keszButton;
        private Label nevLabel;
        private Label emailLabel;
        private Label telefonszamLabel;
        private Label orszagLabel;
        private Label telepulesLabel;
        private Label cimLabel;
        private Label label10;
        private Button raktarButton;
        private Label szamlaCimLabel;
        private Label szamlaTelepulesLabel;
        private Label szamlaOrszagLabel;
        private Label label14;
        private Label label15;
        private Label label16;
        private Label label17;
        private Label szamlaNevLabel;
        private Label label19;
        private Label szamlaTeljesArLabel;
        private Label label11;
        private Label szamlaTeljesSulyLabel;
    }
}