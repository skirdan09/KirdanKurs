using System.Windows;

namespace AttendanceApp
{
    /// <summary>
    /// Логика запуска приложения.
    /// </summary>
    public partial class App : Application
    {
        /// <summary>
        /// Запускает приложение с окна авторизации.
        /// </summary>
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            LoginWindow login = new LoginWindow();
            login.Show();
        }
    }
}