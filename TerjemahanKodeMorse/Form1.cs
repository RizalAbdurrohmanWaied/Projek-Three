using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static TerjemahanKodeMorse.Program;

namespace TerjemahanKodeMorse
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
            richTextBox2.Clear();
            string input = richTextBox1.Text.ToUpper();

            foreach (char c in input)
            {
                // Panggil dengan Program.NamaList
                var hasil = Program.KodeMorese.FirstOrDefault(x => x.text == c);

                if (hasil != null)
                {
                    richTextBox2.AppendText(hasil.Morse + " ");
                }
                else if (c == ' ')
                {
                    richTextBox2.AppendText("/ ");
                }
            }
        }

        private void Form1_Colsed(object sender, FormClosedEventArgs e)
        {
            Environment.Exit(0);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
            this.Hide();
        }
    }
}
