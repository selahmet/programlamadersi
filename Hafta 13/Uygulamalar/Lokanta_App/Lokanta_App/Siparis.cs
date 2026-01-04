using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lokanta_App
{
    public partial class Siparis : Form
    {
        public Siparis()
        {
            InitializeComponent();
        }
        decimal toplamFiyat = 0;
        int etdoner = 300;
        int tavukdoner = 200;
        int adanakebap = 400;
        int kola = 50;
        int salgam = 70;

        private void button1_Click(object sender, EventArgs e)
        {
            if (cbYemek.Text == "Et Döner")
            {
                decimal adet = nudYemekAdet.Value;
                toplamFiyat = toplamFiyat + (etdoner * adet);
                label5.Text = "Ödenecek Tutar " + toplamFiyat.ToString();
                listBox1.Items.Add(cbYemek.Text + "x" + nudYemekAdet.Value);
            }
            if (cbYemek.Text == "Tavuk Döner")
            {
                decimal adet = nudYemekAdet.Value;
                toplamFiyat = toplamFiyat + (tavukdoner * adet);
                label5.Text = "Ödenecek Tutar " + toplamFiyat.ToString();
                listBox1.Items.Add(cbYemek.Text + "x" + nudYemekAdet.Value);
            }
            if (cbYemek.Text == "Adana Kebap")
            {
                decimal adet = nudYemekAdet.Value;
                toplamFiyat = toplamFiyat + (adanakebap * adet);
                label5.Text = "Ödenecek Tutar " + toplamFiyat.ToString();
                listBox1.Items.Add(cbYemek.Text + "x" + nudYemekAdet.Value);
            }


            if (cbIcecek.Text == "Kola")
            {
                decimal adet = nudIcecekAdet.Value;
                toplamFiyat = toplamFiyat + (kola * adet);
                label5.Text = "Ödenecek Tutar " + toplamFiyat.ToString();
                listBox1.Items.Add(cbIcecek.Text + "x" + nudIcecekAdet.Value);
            }
            if (cbIcecek.Text == "Şalgam")
            {
                decimal adet = nudIcecekAdet.Value;
                toplamFiyat = toplamFiyat + (salgam * adet);
                label5.Text = "Ödenecek Tutar " + toplamFiyat.ToString();
                listBox1.Items.Add(cbIcecek.Text + "x" + nudIcecekAdet.Value);
            }
            cbYemek.Text = "";
            cbIcecek.Text = "";
            nudYemekAdet.ResetText();
            nudIcecekAdet.ResetText();

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click_1(object sender, EventArgs e)
        {

        }

        private void button2_Click_2(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem != null)
            {
                string satir = (string)listBox1.SelectedItem;
                if (satir.Contains('x'))
                {
                    string[] parcala = satir.Split('x');
                    string urun = parcala[0];
                    int sayi = Convert.ToInt32(parcala[1]);

                    if (urun == "Et Döner")
                    {
                        toplamFiyat = toplamFiyat - (etdoner * sayi);
                        label5.Text = "Ödenecek Tutar " + toplamFiyat.ToString();
                    }
                    if (urun == "Kola")
                    {
                        toplamFiyat = toplamFiyat - (kola * sayi);
                        label5.Text = "Ödenecek Tutar " + toplamFiyat.ToString();
                    }
                }
            }

            listBox1.Items.Remove(listBox1.SelectedItem);
        }

        private void cbYemek_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
