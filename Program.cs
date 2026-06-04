using System;
using System.Windows.Forms;
using LibrarySystem.Forms;
using LibrarySystem.Services;

namespace LibrarySystem
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Глобальная обработка исключений
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += Application_ThreadException;
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;

            // Инициализация логирования
            Logger.Initialize();
            Logger.LogInfo("=== ПРИЛОЖЕНИЕ ЗАПУЩЕНО ===");

            try
            {
                var dataService = new DataService();
                if (!dataService.HasData())
                {
                    Logger.LogInfo("Инициализация тестовых данных...");
                    dataService.InitializeSampleData();
                }

                Application.Run(new LoginForm());
            }
            catch (Exception ex)
            {
                Logger.LogError("Критическая ошибка при запуске", ex);
                MessageBox.Show($"Критическая ошибка: {ex.Message}\n\n" +
                    "Подробности записаны в лог-файл.",
                    "Ошибка запуска",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private static void Application_ThreadException(object sender, System.Threading.ThreadExceptionEventArgs e)
        {
            Logger.LogError("Необработанное исключение в UI потоке", e.Exception);

            var result = MessageBox.Show(
                $"Произошла ошибка: {e.Exception.Message}\n\n" +
                "Продолжить работу?",
                "Ошибка",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Error);

            if (result == DialogResult.No)
            {
                Application.Exit();
            }
        }

        private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            var ex = e.ExceptionObject as Exception;
            Logger.LogError("Необработанное исключение в AppDomain", ex);

            MessageBox.Show($"Критическая ошибка: {ex?.Message}\n\n" +
                "Приложение будет закрыто.",
                "Критическая ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}