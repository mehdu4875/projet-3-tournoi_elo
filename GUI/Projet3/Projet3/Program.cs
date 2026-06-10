using System;
using System.Windows.Forms;

namespace Projet3
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new RankingForm()); // C'est ici qu'on lance la fenêtre principale
        }
    }
}