namespace AfetKoordinasyon
{
    internal static class Program
    {
        /// <summary>
        /// Uygulamanın ana giriş noktası. Program ana menü (FrmAna) ile başlar.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FrmAna());
        }
    }
}
