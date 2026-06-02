
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TerjemahanKodeMorse
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void richTextBox3_TextChanged(object sender, EventArgs e)
        {
            richTextBox4.Clear();
            string input = richTextBox3.Text.ToUpper();

            foreach (char c in input)
            {
                richTextBox4.Clear();

                string[] kumpulanMorse = richTextBox3.Text.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                foreach (string kodeSatuan in kumpulanMorse)
                {
                    var hasil = Program.KodeMorse2.FirstOrDefault(x => x.text2 == kodeSatuan);

                    if (hasil != null)
                    {
                        richTextBox4.AppendText(hasil.Morse2.ToString());
                    }
                    else if (kodeSatuan == "/")
                    {
                        richTextBox4.AppendText(" ");
                    }
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }
    }
}
