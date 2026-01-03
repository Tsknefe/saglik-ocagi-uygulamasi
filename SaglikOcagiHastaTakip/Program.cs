using SaglikOcagiHastaTakip.Data;

namespace SaglikOcagiHastaTakip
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

            try
            {
                DbSeeder.EnsureCreatedAndSeed();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabaný hazýrlanýrken hata oluþtu:\n" + ex.Message);
            }

            Application.Run(new LoginForm());
        }
    }
}