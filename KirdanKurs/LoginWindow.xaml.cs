using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace AttendanceApp
{
    /// <summary>
    /// Логика взаимодействия для окна авторизации
    /// </summary>
    public partial class LoginWindow : Window
    {
        private readonly string _rememberFile = "remember.txt";

        /// <summary>
        /// Инициализирует окно авторизации
        /// </summary>
        public LoginWindow()
        {
            InitializeComponent();
            CmbGroup.ItemsSource = DatabaseFacade.Instance.GetGroups();
            LoadRememberedLogin();
        }

        /// <summary>
        /// Загружает сохраненные данные для входа
        /// </summary>
        private void LoadRememberedLogin()
        {
            if (File.Exists(_rememberFile))
            {
                try
                {
                    string[] lines = File.ReadAllLines(_rememberFile);
                    if (lines.Length > 0) TxtLogin.Text = lines[0];
                    if (lines.Length > 1) TxtPassword.Password = lines[1];
                    ChkRememberMe.IsChecked = true;
                }
                catch { }
            }
        }

        /// <summary>
        /// Обрабатывает смену роли. Скрывает логин для администратора
        /// </summary>
        private void CmbRole_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (GroupPanel == null || LoginPanel == null) return;

            var selectedItem = CmbRole.SelectedItem as ComboBoxItem;
            string role = selectedItem?.Content?.ToString() ?? "";

            if (role == "Студент")
            {
                GroupPanel.Visibility = Visibility.Visible;
                LoginPanel.Visibility = Visibility.Visible;
                TxtLogin.Text = "";
            }
            else if (role == "Администратор")
            {
                GroupPanel.Visibility = Visibility.Collapsed;
                LoginPanel.Visibility = Visibility.Collapsed;
                TxtLogin.Text = "admin";
            }
            else
            {
                GroupPanel.Visibility = Visibility.Collapsed;
                LoginPanel.Visibility = Visibility.Visible;
                TxtLogin.Text = "";
            }
        }

        /// <summary>
        /// Выполняет вход или регистрацию пользователя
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

                if (role == "Преподаватель")
                {
                    var teachers = DatabaseFacade.Instance.GetAllTeacherNames();
                    bool isTeacherValid = teachers.Any(t => t.ToLower().Contains(login.ToLower()));

                    if (!isTeacherValid)
                    {
                        MessageBox.Show("Преподаватель с таким ФИО не найден в базе дисциплин!", "Доступ запрещен", MessageBoxButton.OK, MessageBoxImage.Stop);
                        return;
                    }
                }

                /// <summary>
                /// Проверка админа
                /// <summary>
                if (role == "Администратор")
                {
                    var adminUser = DatabaseFacade.Instance.GetUsers().FirstOrDefault(u => u.Role == "Администратор");

                    /// <summary>
                    /// Если админа нет в базе — создаем его с паролем 0904
                    /// <summary>
                    if (adminUser == null)
                    {
                        adminUser = new User { Login = "admin", Password = "0904", Role = "Администратор", GroupName = "" };
                        DatabaseFacade.Instance.GetUsers().Add(adminUser);
                        DatabaseFacade.Instance.Save();
                    }

                    if (password != adminUser.Password)
                    {
                        MessageBox.Show("Неверный пароль администратора!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    DatabaseFacade.Instance.CurrentUser = adminUser;
                    OpenMainWindow();
                    return;
                }

                if (ChkRememberMe.IsChecked == true)
                {
                    File.WriteAllLines(_rememberFile, new[] { login, password });
                }
                else
                {
                    if (File.Exists(_rememberFile)) File.Delete(_rememberFile);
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
        /// Открывает главное окно
        /// </summary>
        private void OpenMainWindow()
        {
            var main = new MainWindow();
            main.Show();
            this.Close();
        }
    }
}