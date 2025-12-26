using System.Diagnostics.Metrics;

namespace MetodApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public void Toplama()
        {
            int sayi1 = Convert.ToInt32(textBox1.Text);
            int sayi2 = Convert.ToInt32(textBox2.Text);
            int topla = sayi1 + sayi2;
            label3.Text = topla.ToString();
        }
        public void Cikarma(int sayi1, int sayi2)
        {
            int cikar = sayi1 - sayi2;
            label3.Text = cikar.ToString();
        }
        public int Carpma()
        {
            int sayi1 = Convert.ToInt32(textBox1.Text);
            int sayi2 = Convert.ToInt32(textBox2.Text);
            int carp = sayi1 * sayi2;
            return carp;
        }
        public int Bolme(int sayi1, int sayi2)
        {
            int bol = sayi1 / sayi2;
            return bol;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            //Parametresiz Geriye Deðer Döndürmeyen Metodlar
            Toplama();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //Parametreli Geriye Deðer Döndürmeyen Metodlar
            int sayi1 = Convert.ToInt32(textBox1.Text);
            int sayi2 = Convert.ToInt32(textBox2.Text);
            Cikarma(sayi1, sayi2);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            //Parametresiz Geriye Deðer Döndüren Metodlar
            int gelenCarpma = Carpma();
            label3.Text = gelenCarpma.ToString();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            //Parametreli Geriye Deðer Döndüren Metodlar
            int sayi1 = Convert.ToInt32(textBox1.Text);
            int sayi2 = Convert.ToInt32(textBox2.Text);
            int gelenBolme=Bolme(sayi1, sayi2);
            label3.Text=gelenBolme.ToString();
        }
    }
}
