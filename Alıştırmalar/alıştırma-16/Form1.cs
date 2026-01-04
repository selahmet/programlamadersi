namespace alıştırma_16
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

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "Admin" && textBox2.Text == "1234")
            {
                AnaMenu menu = new AnaMenu();
                menu.Show();
                this.Hide();
            }
            else 
            {
                MessageBox.Show("Hatalı Giriş!");
            }
        }
    }
}
