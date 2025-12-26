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
            lstListele.Items.Add(txtAdSoyad.Text);
            lstListele.Items.Add(nudYas.Value);
            lstListele.Items.Add(cbSinif.Text);
            lstListele.Items.Add(dtpTarih.Value.ToShortDateString());

            if (rdoErkek.Checked)
            {
                lstListele.Items.Add("Erkek");
            }
            else if (rdoKadin.Checked)
            {
                lstListele.Items.Add("Kadýn");
            }
            else
            {
                lstListele.Items.Add("Belirtilmedi");
            }

            if (chkIngilizce.Checked)
            {
                lstListele.Items.Add("Ýngilizce");
            }
            if (chkAlmanca.Checked)
            {
                lstListele.Items.Add("Almanca");
            }
            if (chkFransizca.Checked)
            {
                lstListele.Items.Add("Fransýzca");
            }
            if (chkIspanyolca.Checked)
            {
                lstListele.Items.Add("Ýspanyolca");
            }

            lstListele.Items.Add("-------------------");






        }
    }
}
