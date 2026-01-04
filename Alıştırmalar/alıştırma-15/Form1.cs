using System.Collections.Generic;

namespace alıştırma_15
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public class kisi
        {
            public string Ad { get; set; }
            public string Soyad { get; set; }

            public virtual string BilgiVer()
            {
                return Ad + " " + Soyad;
            }

        }
        public class ogrenci : kisi

        {
            public int No { get; set; }

            public  ogrenci(string ad, String soyad, int no)
            {
                Ad = ad;
                Soyad = soyad;
                No = no; 
            }

            public override string BilgiVer()
            {
                return  base.BilgiVer()+ " " + No;
            }

        }
        public class ogretmen : kisi

        {
            public int Maas { get; set; }

            public ogretmen(string ad, String soyad, int maas)
            {
                Ad = ad;
                Soyad = soyad;
                Maas = maas;
            }

            public override string BilgiVer()
            {
                return base.BilgiVer() + " " + Maas;
            }

        }



        private void button1_Click(object sender, EventArgs e)
        {
            ogrenci ogr1 = new ogrenci("Ahmet", "Sel", 205); 
            ogretmen ogrt1=new ogretmen("Ali", "Kel", 10000);

            //listBox1.Items.Add(ogr1.BilgiVer() + "   " + ogrt1.BilgiVer());

            var insanlar = new List<kisi> { ogr1, ogrt1 };

            foreach (var k in insanlar) listBox1.Items.Add(k.BilgiVer());



        }
    }
}
