namespace FormUygulamaOrtalama
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double vize = Convert.ToDouble(textBox1.Text);
            double odev = Convert.ToDouble(textBox2.Text);
            double final = Convert.ToDouble(textBox3.Text);

 double ortalama= (vize*30/100) + (odev*20/100) + (final*50/100);
            label4.Text = ortalama.ToString("F3");

            if (ortalama >= 50)
            {
                label5.Text = "GEÇTÝNÝZ";
            }
            else
            {
                label5.Text = "KALDINIZ";
            }

        }
    }
}
