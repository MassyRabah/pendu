namespace pendu
{
    partial class Form1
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
            txtMot = new TextBox();
            label2 = new Label();
            cboLettre = new ComboBox();
            btnTester = new Button();
            lblLettresTestees = new Label();
            btnRejouer = new Button();
            picPendu = new PictureBox();
            lblResultat = new Label();
            ((System.ComponentModel.ISupportInitialize)picPendu).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 12);
            label1.Name = "label1";
            label1.Size = new Size(80, 15);
            label1.TabIndex = 0;
            label1.Text = "Mot à deviner";
            // 
            // txtMot
            // 
            txtMot.Font = new Font("Courier New", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMot.Location = new Point(12, 32);
            txtMot.MaxLength = 15;
            txtMot.Name = "txtMot";
            txtMot.Size = new Size(260, 29);
            txtMot.TabIndex = 1;
            txtMot.KeyPress += txtMot_KeyPress;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 80);
            label2.Name = "label2";
            label2.Size = new Size(81, 15);
            label2.TabIndex = 2;
            label2.Text = "Lettres testées";
            // 
            // cboLettre
            // 
            cboLettre.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLettre.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboLettre.FormattingEnabled = true;
            cboLettre.Location = new Point(12, 100);
            cboLettre.Name = "cboLettre";
            cboLettre.Size = new Size(60, 26);
            cboLettre.TabIndex = 3;
            // 
            // btnTester
            // 
            btnTester.Location = new Point(80, 99);
            btnTester.Name = "btnTester";
            btnTester.Size = new Size(75, 28);
            btnTester.TabIndex = 4;
            btnTester.Text = "TEST";
            btnTester.UseVisualStyleBackColor = true;
            btnTester.Click += btnTester_Click;
            // 
            // lblLettresTestees
            // 
            lblLettresTestees.Font = new Font("Courier New", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLettresTestees.Location = new Point(12, 140);
            lblLettresTestees.Name = "lblLettresTestees";
            lblLettresTestees.Size = new Size(270, 30);
            lblLettresTestees.TabIndex = 5;
            // 
            // btnRejouer
            // 
            btnRejouer.Location = new Point(12, 240);
            btnRejouer.Name = "btnRejouer";
            btnRejouer.Size = new Size(100, 35);
            btnRejouer.TabIndex = 6;
            btnRejouer.Text = "Rejouer";
            btnRejouer.UseVisualStyleBackColor = true;
            btnRejouer.Click += btnRejouer_Click;
            // 
            // picPendu
            // 
            picPendu.BorderStyle = BorderStyle.FixedSingle;
            picPendu.Location = new Point(295, 25);
            picPendu.Name = "picPendu";
            picPendu.Size = new Size(250, 250);
            picPendu.SizeMode = PictureBoxSizeMode.StretchImage;
            picPendu.TabIndex = 7;
            picPendu.TabStop = false;
            // 
            // lblResultat
            // 
            lblResultat.AutoSize = true;
            lblResultat.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblResultat.Location = new Point(162, 240);
            lblResultat.Name = "lblResultat";
            lblResultat.Size = new Size(0, 30);
            lblResultat.TabIndex = 8;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(560, 295);
            Controls.Add(lblResultat);
            Controls.Add(picPendu);
            Controls.Add(btnRejouer);
            Controls.Add(lblLettresTestees);
            Controls.Add(btnTester);
            Controls.Add(cboLettre);
            Controls.Add(label2);
            Controls.Add(txtMot);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Jeu du Pendu";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)picPendu).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtMot;
        private Label label2;
        private ComboBox cboLettre;
        private Button btnTester;
        private Label lblLettresTestees;
        private Button btnRejouer;
        private PictureBox picPendu;
        private Label lblResultat;
    }
}
