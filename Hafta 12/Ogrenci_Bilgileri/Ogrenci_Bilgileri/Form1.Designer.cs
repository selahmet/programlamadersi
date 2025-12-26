namespace Ogrenci_Bilgileri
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
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtAdSoyad = new TextBox();
            nudYas = new NumericUpDown();
            cbSinif = new ComboBox();
            rdoErkek = new RadioButton();
            rdoKadin = new RadioButton();
            chkIngilizce = new CheckBox();
            chkAlmanca = new CheckBox();
            chkFransizca = new CheckBox();
            chkIspanyolca = new CheckBox();
            btnKaydet = new Button();
            lstListele = new ListBox();
            label6 = new Label();
            dtpTarih = new DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)nudYas).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.Location = new Point(51, 84);
            label1.Name = "label1";
            label1.Size = new Size(122, 32);
            label1.TabIndex = 0;
            label1.Text = "Ad Soyad";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.Location = new Point(51, 134);
            label2.Name = "label2";
            label2.Size = new Size(51, 32);
            label2.TabIndex = 1;
            label2.Text = "Yaş";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.Location = new Point(51, 184);
            label3.Name = "label3";
            label3.Size = new Size(65, 32);
            label3.TabIndex = 2;
            label3.Text = "Sınıf";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.Location = new Point(51, 322);
            label4.Name = "label4";
            label4.Size = new Size(104, 32);
            label4.TabIndex = 3;
            label4.Text = "Cinsiyet";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label5.Location = new Point(51, 381);
            label5.Name = "label5";
            label5.Size = new Size(190, 32);
            label5.TabIndex = 4;
            label5.Text = "Bildiğiniz Diller";
            // 
            // txtAdSoyad
            // 
            txtAdSoyad.Location = new Point(283, 87);
            txtAdSoyad.Name = "txtAdSoyad";
            txtAdSoyad.Size = new Size(283, 31);
            txtAdSoyad.TabIndex = 5;
            // 
            // nudYas
            // 
            nudYas.Location = new Point(283, 138);
            nudYas.Name = "nudYas";
            nudYas.Size = new Size(110, 31);
            nudYas.TabIndex = 6;
            // 
            // cbSinif
            // 
            cbSinif.FormattingEnabled = true;
            cbSinif.Items.AddRange(new object[] { "1", "2", "3", "4" });
            cbSinif.Location = new Point(283, 187);
            cbSinif.Name = "cbSinif";
            cbSinif.Size = new Size(110, 33);
            cbSinif.TabIndex = 7;
            // 
            // rdoErkek
            // 
            rdoErkek.AutoSize = true;
            rdoErkek.Location = new Point(283, 325);
            rdoErkek.Name = "rdoErkek";
            rdoErkek.Size = new Size(79, 29);
            rdoErkek.TabIndex = 8;
            rdoErkek.TabStop = true;
            rdoErkek.Text = "Erkek";
            rdoErkek.UseVisualStyleBackColor = true;
            // 
            // rdoKadin
            // 
            rdoKadin.AutoSize = true;
            rdoKadin.Location = new Point(432, 325);
            rdoKadin.Name = "rdoKadin";
            rdoKadin.Size = new Size(81, 29);
            rdoKadin.TabIndex = 9;
            rdoKadin.TabStop = true;
            rdoKadin.Text = "Kadın";
            rdoKadin.UseVisualStyleBackColor = true;
            // 
            // chkIngilizce
            // 
            chkIngilizce.AutoSize = true;
            chkIngilizce.Location = new Point(272, 381);
            chkIngilizce.Name = "chkIngilizce";
            chkIngilizce.Size = new Size(101, 29);
            chkIngilizce.TabIndex = 10;
            chkIngilizce.Text = "İngilizce";
            chkIngilizce.UseVisualStyleBackColor = true;
            // 
            // chkAlmanca
            // 
            chkAlmanca.AutoSize = true;
            chkAlmanca.Location = new Point(407, 386);
            chkAlmanca.Name = "chkAlmanca";
            chkAlmanca.Size = new Size(106, 29);
            chkAlmanca.TabIndex = 11;
            chkAlmanca.Text = "Almanca";
            chkAlmanca.UseVisualStyleBackColor = true;
            // 
            // chkFransizca
            // 
            chkFransizca.AutoSize = true;
            chkFransizca.Location = new Point(272, 416);
            chkFransizca.Name = "chkFransizca";
            chkFransizca.Size = new Size(109, 29);
            chkFransizca.TabIndex = 12;
            chkFransizca.Text = "Fransızca";
            chkFransizca.UseVisualStyleBackColor = true;
            // 
            // chkIspanyolca
            // 
            chkIspanyolca.AutoSize = true;
            chkIspanyolca.Location = new Point(407, 421);
            chkIspanyolca.Name = "chkIspanyolca";
            chkIspanyolca.Size = new Size(122, 29);
            chkIspanyolca.TabIndex = 13;
            chkIspanyolca.Text = "İspanyolca";
            chkIspanyolca.UseVisualStyleBackColor = true;
            // 
            // btnKaydet
            // 
            btnKaydet.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnKaydet.Location = new Point(407, 483);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(122, 49);
            btnKaydet.TabIndex = 14;
            btnKaydet.Text = "KAYDET";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // lstListele
            // 
            lstListele.FormattingEnabled = true;
            lstListele.ItemHeight = 25;
            lstListele.Location = new Point(655, 84);
            lstListele.Name = "lstListele";
            lstListele.Size = new Size(276, 379);
            lstListele.TabIndex = 15;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label6.Location = new Point(57, 248);
            label6.Name = "label6";
            label6.Size = new Size(142, 32);
            label6.TabIndex = 16;
            label6.Text = "Kayıt Tarihi";
            // 
            // dtpTarih
            // 
            dtpTarih.Location = new Point(283, 249);
            dtpTarih.Name = "dtpTarih";
            dtpTarih.Size = new Size(283, 31);
            dtpTarih.TabIndex = 17;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(985, 590);
            Controls.Add(dtpTarih);
            Controls.Add(label6);
            Controls.Add(lstListele);
            Controls.Add(btnKaydet);
            Controls.Add(chkIspanyolca);
            Controls.Add(chkFransizca);
            Controls.Add(chkAlmanca);
            Controls.Add(chkIngilizce);
            Controls.Add(rdoKadin);
            Controls.Add(rdoErkek);
            Controls.Add(cbSinif);
            Controls.Add(nudYas);
            Controls.Add(txtAdSoyad);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)nudYas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtAdSoyad;
        private NumericUpDown nudYas;
        private ComboBox cbSinif;
        private RadioButton rdoErkek;
        private RadioButton rdoKadin;
        private CheckBox chkIngilizce;
        private CheckBox chkAlmanca;
        private CheckBox chkFransizca;
        private CheckBox chkIspanyolca;
        private Button btnKaydet;
        private ListBox lstListele;
        private Label label6;
        private DateTimePicker dtpTarih;
    }
}
