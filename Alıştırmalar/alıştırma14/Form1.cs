namespace alıştırma14
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {


            if (textBox1.Text != "" && textBox2.Text != "" )
            {
                int sayi1 = Convert.ToInt32(textBox1.Text);
                int sayi2 = Convert.ToInt32(textBox2.Text);
                int toplam = sayi1 + sayi2;
                label3.Text = toplam.ToString();
                listBox1.Items.Add(label3.Text);

                textBox1.Clear();
                textBox2.Clear();
                textBox1.Focus();    

            }
            else 
            { 
                label3.Text = "Lütfen bir sayı giriniz"; 
            }

        }
    }
}
