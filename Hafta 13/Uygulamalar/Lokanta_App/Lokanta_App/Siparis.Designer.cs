namespace Lokanta_App
{
    partial class Siparis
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
            cbYemek = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            nudYemekAdet = new NumericUpDown();
            nudIcecekAdet = new NumericUpDown();
            label3 = new Label();
            label4 = new Label();
            cbIcecek = new ComboBox();
            button1 = new Button();
            listBox1 = new ListBox();
            label5 = new Label();
            button2 = new Button();
            ((System.ComponentModel.ISupportInitialize)nudYemekAdet).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudIcecekAdet).BeginInit();
            SuspendLayout();
            // 
            // cbYemek
            // 
            cbYemek.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            cbYemek.FormattingEnabled = true;
            cbYemek.Items.AddRange(new object[] { "Et Döner", "Tavuk Döner", "Adana Kebap", "HD İskender", "Tavuk Dünyası", "Hamburger" });
            cbYemek.Location = new Point(162, 62);
            cbYemek.Margin = new Padding(2, 2, 2, 2);
            cbYemek.Name = "cbYemek";
            cbYemek.Size = new Size(146, 31);
            cbYemek.TabIndex = 0;
            cbYemek.SelectedIndexChanged += cbYemek_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            label1.Location = new Point(46, 65);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(117, 23);
            label1.TabIndex = 1;
            label1.Text = "Yemek Seçiniz";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            label2.Location = new Point(46, 109);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(46, 23);
            label2.TabIndex = 2;
            label2.Text = "Adet";
            // 
            // nudYemekAdet
            // 
            nudYemekAdet.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            nudYemekAdet.Location = new Point(164, 104);
            nudYemekAdet.Margin = new Padding(2, 2, 2, 2);
            nudYemekAdet.Name = "nudYemekAdet";
            nudYemekAdet.Size = new Size(144, 30);
            nudYemekAdet.TabIndex = 3;
            // 
            // nudIcecekAdet
            // 
            nudIcecekAdet.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            nudIcecekAdet.Location = new Point(166, 214);
            nudIcecekAdet.Margin = new Padding(2, 2, 2, 2);
            nudIcecekAdet.Name = "nudIcecekAdet";
            nudIcecekAdet.Size = new Size(144, 30);
            nudIcecekAdet.TabIndex = 7;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            label3.Location = new Point(47, 219);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(46, 23);
            label3.TabIndex = 6;
            label3.Text = "Adet";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            label4.Location = new Point(47, 175);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(115, 23);
            label4.TabIndex = 5;
            label4.Text = "İçecek Seçiniz";
            // 
            // cbIcecek
            // 
            cbIcecek.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            cbIcecek.FormattingEnabled = true;
            cbIcecek.Items.AddRange(new object[] { "Kola", "Fanta", "Ayran", "Şalgam", "Meyse Suyu" });
            cbIcecek.Location = new Point(164, 173);
            cbIcecek.Margin = new Padding(2, 2, 2, 2);
            cbIcecek.Name = "cbIcecek";
            cbIcecek.Size = new Size(146, 31);
            cbIcecek.TabIndex = 4;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button1.Location = new Point(162, 277);
            button1.Margin = new Padding(2, 2, 2, 2);
            button1.Name = "button1";
            button1.Size = new Size(147, 53);
            button1.TabIndex = 9;
            button1.Text = "Hesapla ve Listeye Ekle";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // listBox1
            // 
            listBox1.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 23;
            listBox1.Location = new Point(388, 65);
            listBox1.Margin = new Padding(2, 2, 2, 2);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(194, 234);
            listBox1.TabIndex = 10;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label5.Location = new Point(388, 350);
            label5.Margin = new Padding(2, 0, 2, 0);
            label5.Name = "label5";
            label5.Size = new Size(83, 32);
            label5.TabIndex = 11;
            label5.Text = "label5";
            label5.Click += label5_Click;
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button2.Location = new Point(166, 350);
            button2.Margin = new Padding(2, 2, 2, 2);
            button2.Name = "button2";
            button2.Size = new Size(144, 27);
            button2.TabIndex = 12;
            button2.Text = "Sil";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click_2;
            // 
            // Siparis
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(662, 410);
            Controls.Add(button2);
            Controls.Add(label5);
            Controls.Add(listBox1);
            Controls.Add(button1);
            Controls.Add(nudIcecekAdet);
            Controls.Add(label3);
            Controls.Add(label4);
            Controls.Add(cbIcecek);
            Controls.Add(nudYemekAdet);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cbYemek);
            Margin = new Padding(2, 2, 2, 2);
            Name = "Siparis";
            Text = "Siparis";
            ((System.ComponentModel.ISupportInitialize)nudYemekAdet).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudIcecekAdet).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cbYemek;
        private Label label1;
        private Label label2;
        private NumericUpDown nudYemekAdet;
        private NumericUpDown nudIcecekAdet;
        private Label label3;
        private Label label4;
        private ComboBox cbIcecek;
        private Button button1;
        private ListBox listBox1;
        private Label label5;
        private Button button2;
    }
}