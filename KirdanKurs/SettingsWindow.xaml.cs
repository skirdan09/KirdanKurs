using System;
using System.Linq;
using System.Windows;
using Microsoft.Win32;

namespace AttendanceApp
{
    /// <summary>
    /// Логика взаимодействия для окна настроек
    /// </summary>
    public partial class SettingsWindow : Window
    {
        private bool _isPasswordVisible = true;
        private string _realPassword = string.Empty;

        /// <summary>
        /// Инициализирует окно настроек, загружает данные пользователя и настраивает видимость вкладок
        /// </summary>
        public SettingsWindow()
        {
            InitializeComponent();
            LoadCurrentUserInfo();
            ApplyRoleRules();
        }

        /// <summary>
        /// Скрывает вкладку "База данных" для студентов
        /// </summary>
        private void ApplyRoleRules()
        {
            if (DatabaseFacade.Instance.CurrentUser != null && DatabaseFacade.Instance.CurrentUser.Role == "Студент")
            {
                DbTab.Visibility = Visibility.Collapsed;
            }
        }

        /// <summary>
        /// Загружает логин и пароль текущего пользователя в поля окна
        /// </summary>
        private void LoadCurrentUserInfo()
        {
            if (DatabaseFacade.Instance.CurrentUser != null)
            {
                TxtCurrentLogin.Text = DatabaseFacade.Instance.CurrentUser.Login;

                var user = DatabaseFacade.Instance.GetUsers().FirstOrDefault(u => u.Login == DatabaseFacade.Instance.CurrentUser.Login);
                if (user != null)
                {
                    _realPassword = user.Password;
                }
                else
                {
                    _realPassword = DatabaseFacade.Instance.CurrentUser.Password;
                }

                _isPasswordVisible = true;
                TxtCurrentPassword.Text = _realPassword;
                TxtCurrentPassword.FontFamily = new System.Windows.Media.FontFamily("Segoe UI");
            }
        }

        /// <summary>
        /// Переключает видимость пароля
        /// </summary>
        private void ToggleCurrentPassword_Click(object sender, RoutedEventArgs e)
        {
            _isPasswordVisible = !_isPasswordVisible;

            if (_isPasswordVisible)
            {
                TxtCurrentPassword.Text = _realPassword;
            }
            else
            {
                TxtCurrentPassword.Text = new string('*', _realPassword.Length);
            }
        }

        /// <summary>
        /// Проверяет корректность нового пароля и сохраняет его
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
                        currentUser.Password = newPass;
                        _realPassword = newPass;

                        if (_isPasswordVisible)
                            TxtCurrentPassword.Text = _realPassword;
                        else
                            TxtCurrentPassword.Text = new string('*', _realPassword.Length);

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
        /// Очищает все данные после подтверждения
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

        /// <summary>
        /// Загружает данные из выбранного JSON-файла и перезапускает приложение
        /// </summary>
        private void LoadDb_Click(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "JSON файлы (*.json)|*.json|Все файлы (*.*)|*.*",
                Title = "Выберите файл базы данных"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    DatabaseFacade.Instance.LoadStateFromFile(openFileDialog.FileName);
                    MessageBox.Show("База данных успешно загружена! Приложение будет перезапущено.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    System.Diagnostics.Process.Start(Application.ResourceAssembly.Location);
                    Application.Current.Shutdown();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при загрузке: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}