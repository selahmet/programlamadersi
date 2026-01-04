namespace Ogrenci_Bilgileri
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string dosyaYolu = @"E:\Yapay-Zeka-Ders\Programlama I\Hafta 12-20251211T184035Z-1-001\Hafta 12\Ogrenci_Bilgileri\Ogrenci_Bilgileri\ogrenciler.txt";
            
            using (StreamWriter writer = new StreamWriter(dosyaYolu, true))
            {
                writer.WriteLine(txtAdSoyad.Text);
                writer.WriteLine(nudYas.Value);
                writer.WriteLine(cbSinif.Text);
                writer.WriteLine(dtpTarih.Value.ToShortDateString());

                if (rdoErkek.Checked)
                {
                    writer.WriteLine("Erkek");
                }
                else if (rdoKadin.Checked)
                {
                    writer.WriteLine("Kadýn");
                }
                else
                {
                    writer.WriteLine("Belirtilmedi");
                }

                if (chkIngilizce.Checked)
                {
                    writer.WriteLine("Ýngilizce");
                }
                if (chkAlmanca.Checked)
                {
                    writer.WriteLine("Almanca");
                }
                if (chkFransizca.Checked)
                {
                    writer.WriteLine("Fransýzca");
                }
                if (chkIspanyolca.Checked)
                {
                    writer.WriteLine("Ýspanyolca");
                }

                writer.WriteLine("-------------------");
            }
        }
    }
}
