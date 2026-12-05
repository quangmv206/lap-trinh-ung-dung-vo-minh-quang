namespace MiniSupermarket.WinForms
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            // Khởi chạy đầu tiên bằng FormLogin (Buổi 2 - Bảo mật JWT)
            Application.Run(new FormLogin());
        }
    }
}