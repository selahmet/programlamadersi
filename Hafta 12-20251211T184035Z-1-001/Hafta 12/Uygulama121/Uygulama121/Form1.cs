namespace Uygulama121
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Random rnd = new Random();
            int rastgele =rnd.Next(100, 1000);

            listBox1.Items.Add(rastgele);



        }
    }
}
