using System;
using System.Linq;
using System.Windows;

namespace AttendanceApp
{
    /// <summary>
    /// Логика взаимодействия для окна настроек.
    /// </summary>
    public partial class SettingsWindow : Window
    {
        /// <summary>
        /// Инициализирует окно настроек.
        /// </summary>
        public SettingsWindow()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Проверяет и меняет пароль текущего пользователя.
        /// </summary>
        private void ChangePassword_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string newPass = TxtNewPassword.Password.Trim();
                string confirmPass = TxtConfirmPassword.Password.Trim();

                if (string.IsNullOrEmpty(newPass) || string.IsNullOrEmpty(confirmPass))
                {
                    MessageBox.Show("Заполните все поля!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (newPass != confirmPass)
                {
                    MessageBox.Show("Пароли не совпадают!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (newPass.Length < 4)
                {
                    MessageBox.Show("Пароль должен быть не менее 4 символов!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var currentUser = DatabaseFacade.Instance.CurrentUser;
                if (currentUser != null)
                {
                    var user = DatabaseFacade.Instance.GetUsers().FirstOrDefault(u => u.Login == currentUser.Login);
                    if (user != null)
                    {
                        user.Password = newPass;
                        MessageBox.Show("Пароль успешно изменен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                        TxtNewPassword.Clear();
                        TxtConfirmPassword.Clear();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при смене пароля: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Очищает базу данных с подтверждением.
        /// </summary>
        private void ClearDb_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Вы уверены, что хотите удалить ВСЕ данные? Это действие необратимо.",
                                         "Подтверждение очистки", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    DatabaseFacade.Instance.GetStudents().Clear();
                    DatabaseFacade.Instance.GetGroups().Clear();
                    DatabaseFacade.Instance.GetDisciplines().Clear();
                    DatabaseFacade.Instance.GetUsers().Clear();

                    MessageBox.Show("База данных очищена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    Application.Current.Shutdown();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при очистке: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}