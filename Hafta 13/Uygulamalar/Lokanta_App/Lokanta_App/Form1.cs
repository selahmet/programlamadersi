namespace Lokanta_App
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "admin" && textBox2.Text=="123")
            {
                Masalar masa = new Masalar();
                masa.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Kullanýcý adý veya Parola yanlýþ !!!");
            }
        }
    }
}
