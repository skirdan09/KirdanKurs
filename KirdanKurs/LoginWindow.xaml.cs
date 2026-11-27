using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace AttendanceApp
{
    /// <summary>
    /// Логика взаимодействия для окна авторизации.
    /// </summary>
    public partial class LoginWindow : Window
    {
        /// <summary>
        /// Инициализирует окно авторизации и загружает список групп.
        /// </summary>
        public LoginWindow()
        {
            InitializeComponent();
            CmbGroup.ItemsSource = DatabaseFacade.Instance.GetGroups();
        }

        /// <summary>
        /// Показывает или скрывает выбор группы в зависимости от роли.
        /// </summary>
        private void CmbRole_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (GroupPanel == null) return;

            var selectedItem = CmbRole.SelectedItem as ComboBoxItem;
            string role = selectedItem?.Content?.ToString() ?? "";

            if (role == "Студент")
                GroupPanel.Visibility = Visibility.Visible;
            else
                GroupPanel.Visibility = Visibility.Collapsed;
        }

        /// <summary>
        /// Выполняет вход или регистрацию пользователя.
        /// </summary>
        private void Login_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string login = TxtLogin.Text.Trim();
                string password = TxtPassword.Password.Trim();
                string role = (CmbRole.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Студент";
                string groupName = CmbGroup.Text.Trim();

                if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
                {
                    MessageBox.Show("Заполните логин и пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (role == "Студент" && string.IsNullOrEmpty(groupName))
                {
                    MessageBox.Show("Укажите вашу группу!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var existingUser = DatabaseFacade.Instance.GetUsers().FirstOrDefault(u => u.Login == login);

                if (existingUser == null)
                {
                    var newUser = new User { Login = login, Password = password, Role = role, GroupName = groupName };
                    DatabaseFacade.Instance.GetUsers().Add(newUser);
                    DatabaseFacade.Instance.CurrentUser = newUser;
                    OpenMainWindow();
                }
                else
                {
                    if (existingUser.Password == password)
                    {
                        DatabaseFacade.Instance.CurrentUser = existingUser;
                        OpenMainWindow();
                    }
                    else
                    {
                        MessageBox.Show("Неверный пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка авторизации: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Открывает главное окно приложения.
        /// </summary>
        private void OpenMainWindow()
        {
            var main = new MainWindow();
            main.Show();
            this.Close();
        }
    }
}