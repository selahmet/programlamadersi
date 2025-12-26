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
            components = new System.ComponentModel.Container();
            cbYemek = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            nudYemekAdet = new NumericUpDown();
            nudIcecekAdet = new NumericUpDown();
            label3 = new Label();
            label4 = new Label();
            cbIcecek = new ComboBox();
            contextMenuStrip1 = new ContextMenuStrip(components);
            butToolStripMenuItem = new ToolStripMenuItem();
            button1 = new Button();
            listBox1 = new ListBox();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)nudYemekAdet).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudIcecekAdet).BeginInit();
            contextMenuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // cbYemek
            // 
            cbYemek.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            cbYemek.FormattingEnabled = true;
            cbYemek.Items.AddRange(new object[] { "Et Döner", "Tavuk Döner", "Adana Kebap", "HD İskender", "Tavuk Dünyası", "Hamburger" });
            cbYemek.Location = new Point(203, 78);
            cbYemek.Name = "cbYemek";
            cbYemek.Size = new Size(182, 36);
            cbYemek.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            label1.Location = new Point(57, 81);
            label1.Name = "label1";
            label1.Size = new Size(141, 28);
            label1.TabIndex = 1;
            label1.Text = "Yemek Seçiniz";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            label2.Location = new Point(57, 136);
            label2.Name = "label2";
            label2.Size = new Size(55, 28);
            label2.TabIndex = 2;
            label2.Text = "Adet";
            // 
            // nudYemekAdet
            // 
            nudYemekAdet.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            nudYemekAdet.Location = new Point(205, 130);
            nudYemekAdet.Name = "nudYemekAdet";
            nudYemekAdet.Size = new Size(180, 34);
            nudYemekAdet.TabIndex = 3;
            // 
            // nudIcecekAdet
            // 
            nudIcecekAdet.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            nudIcecekAdet.Location = new Point(207, 268);
            nudIcecekAdet.Name = "nudIcecekAdet";
            nudIcecekAdet.Size = new Size(180, 34);
            nudIcecekAdet.TabIndex = 7;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            label3.Location = new Point(59, 274);
            label3.Name = "label3";
            label3.Size = new Size(55, 28);
            label3.TabIndex = 6;
            label3.Text = "Adet";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            label4.Location = new Point(59, 219);
            label4.Name = "label4";
            label4.Size = new Size(137, 28);
            label4.TabIndex = 5;
            label4.Text = "İçecek Seçiniz";
            // 
            // cbIcecek
            // 
            cbIcecek.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            cbIcecek.FormattingEnabled = true;
            cbIcecek.Items.AddRange(new object[] { "Kola", "Fanta", "Ayran", "Şalgam", "Meyse Suyu" });
            cbIcecek.Location = new Point(205, 216);
            cbIcecek.Name = "cbIcecek";
            cbIcecek.Size = new Size(182, 36);
            cbIcecek.TabIndex = 4;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(24, 24);
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { butToolStripMenuItem });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(112, 36);
            // 
            // butToolStripMenuItem
            // 
            butToolStripMenuItem.Name = "butToolStripMenuItem";
            butToolStripMenuItem.Size = new Size(111, 32);
            butToolStripMenuItem.Text = "but";
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button1.Location = new Point(203, 346);
            button1.Name = "button1";
            button1.Size = new Size(184, 66);
            button1.TabIndex = 9;
            button1.Text = "Hesapla ve Listeye Ekle";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // listBox1
            // 
            listBox1.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 28;
            listBox1.Location = new Point(485, 81);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(241, 312);
            listBox1.TabIndex = 10;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label5.Location = new Point(485, 438);
            label5.Name = "label5";
            label5.Size = new Size(96, 38);
            label5.TabIndex = 11;
            label5.Text = "label5";
            label5.Click += label5_Click;
            // 
            // Siparis
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(926, 513);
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
            Name = "Siparis";
            Text = "Siparis";
            ((System.ComponentModel.ISupportInitialize)nudYemekAdet).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudIcecekAdet).EndInit();
            contextMenuStrip1.ResumeLayout(false);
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
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem butToolStripMenuItem;
        private Button button1;
        private ListBox listBox1;
        private Label label5;
    }
}