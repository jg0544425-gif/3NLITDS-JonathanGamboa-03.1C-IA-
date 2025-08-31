using System;
using System.Windows.Forms;

namespace _3NLIDTS_JonathanGamboa_03C
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();   // Usa estilos modernos de Windows
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());      // Lanza el formulario principal
        }
    }
}

