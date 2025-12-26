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
        private void button1_Click(object sender, EventArgs e)
        {
            if (cbYemek.Text == "Et Döner")
            {
                int etdoner = 300;
                decimal adet = nudYemekAdet.Value;
                toplamFiyat = toplamFiyat + (etdoner * adet);
                label5.Text = "Ödenecek Tutar " + toplamFiyat.ToString();
                listBox1.Items.Add(cbYemek.Text + " " + nudYemekAdet.Value + " adet");
            }
            if (cbYemek.Text == "Tavuk Döner")
            {
                int tavukdoner = 200;
                decimal adet = nudYemekAdet.Value;
                toplamFiyat = toplamFiyat + (tavukdoner * adet);
                label5.Text = "Ödenecek Tutar " + toplamFiyat.ToString();
                listBox1.Items.Add(cbYemek.Text + " " + nudYemekAdet.Value + " adet");
            }


            if (cbIcecek.Text == "Kola")
            {
                int kola = 50;
                decimal adet = nudIcecekAdet.Value;
                toplamFiyat = toplamFiyat + (kola * adet);
                label5.Text = "Ödenecek Tutar " + toplamFiyat.ToString();
                listBox1.Items.Add(cbIcecek.Text + " " + nudIcecekAdet.Value + " adet");
            }




        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}
