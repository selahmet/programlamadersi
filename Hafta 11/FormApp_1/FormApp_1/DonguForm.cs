using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FormApp_1
{
    public partial class DonguForm : Form
    {
        public DonguForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string kelime = textBox1.Text;
            int i = 0;
            while (i < 10)
            {
                if (i%2==0)
                {
                    label2.Text = label2.Text + "\n";
                }

                label2.Text = label2.Text + " " +kelime.ToString();
                i++;
            }
        }
        private void DonguForm_Load(object sender, EventArgs e)
        {
            label2.Text = "";
        }
    }
}
