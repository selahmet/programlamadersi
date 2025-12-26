namespace MetodApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public void Temizle()
        {
            //Parametresiz deðer döndürmeyen metod
            txtMetin.Text = "";
            listBox1.Items.Clear();
            nudSayi1.ResetText();
            nudSayi2.ResetText();
            lblSonuc.Text = "";
        }
        public void ListeyeEkle(string metin)
        {
            //Parametreli deðer döndürmeyen metod
            listBox1.Items.Add(metin);
        }
        public string SaatGetir()
        {
            //Parametresiz deðer döndüren metod
            return DateTime.Now.ToLongTimeString();
        }
        public int Topla(int sayi1, int sayi2)
        {
            //parametreli deðer döndüren metod
            int toplam = sayi1 + sayi2;
            return toplam;
        }
        
        private void Form1_Load(object sender, EventArgs e)
        {
            lblSaat.Text = SaatGetir();
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }


        private void btnEkle_Click(object sender, EventArgs e)
        {
            ListeyeEkle(txtMetin.Text);
        }

        private void btnTopla_Click(object sender, EventArgs e)
        {
            int sayi1 = (int)nudSayi1.Value;
            int sayi2 = (int)nudSayi2.Value;

            int toplamSonucu = Topla(sayi1, sayi2);
            lblSonuc.Text = toplamSonucu.ToString();
        }
        
        private void btnSil_Click(object sender, EventArgs e)
        {
        }
    }
}
