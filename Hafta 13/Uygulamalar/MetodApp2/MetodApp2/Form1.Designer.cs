namespace MetodApp2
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
            txtMetin = new TextBox();
            listBox1 = new ListBox();
            btnEkle = new Button();
            nudSayi1 = new NumericUpDown();
            nudSayi2 = new NumericUpDown();
            label2 = new Label();
            label3 = new Label();
            btnTopla = new Button();
            label4 = new Label();
            lblSonuc = new Label();
            label6 = new Label();
            lblSaat = new Label();
            btnTemizle = new Button();
            ((System.ComponentModel.ISupportInitialize)nudSayi1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudSayi2).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label1.Location = new Point(35, 34);
            label1.Name = "label1";
            label1.Size = new Size(103, 38);
            label1.TabIndex = 0;
            label1.Text = "Metin ";
            // 
            // txtMetin
            // 
            txtMetin.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            txtMetin.Location = new Point(35, 92);
            txtMetin.Name = "txtMetin";
            txtMetin.Size = new Size(214, 45);
            txtMetin.TabIndex = 1;
            // 
            // listBox1
            // 
            listBox1.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 38;
            listBox1.Location = new Point(35, 178);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(214, 194);
            listBox1.TabIndex = 2;
            // 
            // btnEkle
            // 
            btnEkle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnEkle.Location = new Point(270, 178);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(112, 45);
            btnEkle.TabIndex = 3;
            btnEkle.Text = "EKLE";
            btnEkle.UseVisualStyleBackColor = true;
            btnEkle.Click += btnEkle_Click;
            // 
            // nudSayi1
            // 
            nudSayi1.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            nudSayi1.Location = new Point(142, 420);
            nudSayi1.Name = "nudSayi1";
            nudSayi1.Size = new Size(180, 45);
            nudSayi1.TabIndex = 5;
            // 
            // nudSayi2
            // 
            nudSayi2.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            nudSayi2.Location = new Point(142, 471);
            nudSayi2.Name = "nudSayi2";
            nudSayi2.Size = new Size(180, 45);
            nudSayi2.TabIndex = 6;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label2.Location = new Point(35, 426);
            label2.Name = "label2";
            label2.Size = new Size(95, 38);
            label2.TabIndex = 7;
            label2.Text = "Sayı 1";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label3.Location = new Point(35, 473);
            label3.Name = "label3";
            label3.Size = new Size(95, 38);
            label3.TabIndex = 8;
            label3.Text = "Sayı 2";
            // 
            // btnTopla
            // 
            btnTopla.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnTopla.Location = new Point(361, 426);
            btnTopla.Name = "btnTopla";
            btnTopla.Size = new Size(124, 45);
            btnTopla.TabIndex = 9;
            btnTopla.Text = "TOPLA";
            btnTopla.UseVisualStyleBackColor = true;
            btnTopla.Click += btnTopla_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label4.Location = new Point(35, 527);
            label4.Name = "label4";
            label4.Size = new Size(97, 38);
            label4.TabIndex = 10;
            label4.Text = "Sonuç";
            // 
            // lblSonuc
            // 
            lblSonuc.AutoSize = true;
            lblSonuc.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblSonuc.Location = new Point(142, 527);
            lblSonuc.Name = "lblSonuc";
            lblSonuc.Size = new Size(96, 38);
            lblSonuc.TabIndex = 11;
            lblSonuc.Text = "label5";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label6.Location = new Point(599, 34);
            label6.Name = "label6";
            label6.Size = new Size(74, 38);
            label6.TabIndex = 12;
            label6.Text = "Saat";
            // 
            // lblSaat
            // 
            lblSaat.AutoSize = true;
            lblSaat.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblSaat.Location = new Point(599, 81);
            lblSaat.Name = "lblSaat";
            lblSaat.Size = new Size(70, 28);
            lblSaat.TabIndex = 13;
            lblSaat.Text = "label7";
            // 
            // btnTemizle
            // 
            btnTemizle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnTemizle.Location = new Point(599, 476);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(177, 89);
            btnTemizle.TabIndex = 14;
            btnTemizle.Text = "Tümünü Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(799, 638);
            Controls.Add(btnTemizle);
            Controls.Add(lblSaat);
            Controls.Add(label6);
            Controls.Add(lblSonuc);
            Controls.Add(label4);
            Controls.Add(btnTopla);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(nudSayi2);
            Controls.Add(nudSayi1);
            Controls.Add(btnEkle);
            Controls.Add(listBox1);
            Controls.Add(txtMetin);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)nudSayi1).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudSayi2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtMetin;
        private ListBox listBox1;
        private Button btnEkle;
        private NumericUpDown nudSayi1;
        private NumericUpDown nudSayi2;
        private Label label2;
        private Label label3;
        private Button btnTopla;
        private Label label4;
        private Label lblSonuc;
        private Label label6;
        private Label lblSaat;
        private Button btnTemizle;
    }
}
