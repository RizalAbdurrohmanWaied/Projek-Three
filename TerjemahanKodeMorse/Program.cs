using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TerjemahanKodeMorse
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        /// 

        public class Kode
        {
            public char text {  get; set; }
            public string Morse { get; set; }
        }

        public class Kode2
        {
            public string text2 { get; set; }
            public char Morse2 { get; set; }
        }
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }

        public static List<Kode> KodeMorese = new List<Kode>()
        {
            new Kode { text = 'A', Morse = ".-" },
            new Kode { text = 'B', Morse = "-..." },
            new Kode { text = 'C', Morse = "-.-." },
            new Kode { text = 'D', Morse = "-.." },
            new Kode { text = 'E', Morse = "." },
            new Kode { text = 'F', Morse = "..-." },
            new Kode { text = 'G', Morse = "--." },
            new Kode { text = 'H', Morse = "...." },
            new Kode { text = 'I', Morse = ".." },
            new Kode { text = 'J', Morse = ".---" },
            new Kode { text = 'K', Morse = "-.-" },
            new Kode { text = 'L', Morse = ".-.." },
            new Kode { text = 'M', Morse = "--" },
            new Kode { text = 'N', Morse = "-." },
            new Kode { text = 'O', Morse = "---" },
            new Kode { text = 'P', Morse = ".--." },
            new Kode { text = 'Q', Morse = "--.-" },
            new Kode { text = 'R', Morse = ".-." },
            new Kode { text = 'S', Morse = "..." },
            new Kode { text = 'T', Morse = "-" },
            new Kode { text = 'U', Morse = "..-" },
            new Kode { text = 'V', Morse = "...-" },
            new Kode { text = 'W', Morse = ".--" },
            new Kode { text = 'X', Morse = "-..-" },
            new Kode { text = 'Y', Morse = "-.--" },
            new Kode { text = 'Z', Morse = "--.." }
        };

        public static List<Kode2> KodeMorse2 = new List<Kode2>()
        {
            new Kode2 { text2 = ".-", Morse2 = 'A' },
            new Kode2 { text2 = "-...", Morse2 = 'B' },
            new Kode2 { text2 = "-.-.", Morse2 = 'C' },
            new Kode2 { text2 = "-..", Morse2 = 'D' },
            new Kode2 { text2 = ".", Morse2 = 'E' },
            new Kode2 { text2 = "..-.", Morse2 = 'F' },
            new Kode2 { text2 = "--.", Morse2 = 'G' },
            new Kode2 { text2 = "....", Morse2 = 'H' },
            new Kode2 { text2 = "..", Morse2 = 'I' },
            new Kode2 { text2 = ".---", Morse2 = 'J' },
            new Kode2 { text2 = "-.-", Morse2 = 'K' },
            new Kode2 { text2 = ".-..", Morse2 = 'L' },
            new Kode2 { text2 = "--", Morse2 = 'M' },
            new Kode2 { text2 = "-.", Morse2 = 'N' },
            new Kode2 { text2 = "---", Morse2 = 'O' },
            new Kode2 { text2 = ".--.", Morse2 = 'P' },
            new Kode2 { text2 = "--.-", Morse2 = 'Q' },
            new Kode2 { text2 = ".-.", Morse2 = 'R' },
            new Kode2 { text2 = "...", Morse2 = 'S' },
            new Kode2 { text2 = "-", Morse2 = 'T' },
            new Kode2 { text2 = "..-", Morse2 = 'U' },
            new Kode2 { text2 = "...-", Morse2 = 'V' },
            new Kode2 { text2 = ".--", Morse2 = 'W' },
            new Kode2 { text2 = "-..-", Morse2 = 'X' },
            new Kode2 { text2 = "-.--", Morse2 = 'Y' },
            new Kode2 { text2 = "--..", Morse2 = 'Z' }
        };
    }
}
