namespace pendu
{
    internal static class Program
    {
        /// <summary>
        ///  Point d'entrée de l'application : ouvre la fenêtre Form1.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}
