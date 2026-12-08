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
        /// Инициализирует окно авторизации и загружает сохраненный логин
        /// </summary>
        public LoginWindow()
        {
            InitializeComponent();
            CmbGroup.ItemsSource = DatabaseFacade.Instance.GetGroups();
            LoadRememberedLogin();
        }

        /// <summary>
        /// Загружает сохраненные логин и пароль из файла
        /// </summary>
        private void LoadRememberedLogin()
        {
            if (File.Exists(_rememberFile))
            {
                try
                {
                    string[] lines = File.ReadAllLines(_rememberFile);
                    if (lines.Length > 0) TxtLogin.Text = lines[0];
                    if (lines.Length > 1)
                    {
                        TxtPassword.Password = lines[1];
                        TxtPasswordVisible.Text = lines[1];
                    }
                    ChkRememberMe.IsChecked = true;
                }
                catch { }
            }
        }

        /// <summary>
        /// Переключает видимость пароля показывает или скрывает символы
        /// </summary>
        private void BtnTogglePassword_Click(object sender, RoutedEventArgs e)
        {
            if (TxtPassword.Visibility == Visibility.Visible)
            {
                TxtPasswordVisible.Text = TxtPassword.Password;
                TxtPassword.Visibility = Visibility.Collapsed;
                TxtPasswordVisible.Visibility = Visibility.Visible;
                BtnTogglePassword.Content = "🔒";
            }
            else
            {
                TxtPassword.Password = TxtPasswordVisible.Text;
                TxtPassword.Visibility = Visibility.Visible;
                TxtPasswordVisible.Visibility = Visibility.Collapsed;
                BtnTogglePassword.Content = "👁";
            }
        }

        /// <summary>
        /// Показывает или скрывает выбор группы в зависимости от выбранной роли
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
        /// Выполняет вход или регистрацию пользователя с проверкой для преподавателей
        /// </summary>
        private void Login_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string login = TxtLogin.Text.Trim();
                string password = TxtPassword.Visibility == Visibility.Visible ? TxtPassword.Password.Trim() : TxtPasswordVisible.Text.Trim();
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

                /// <summary>
                /// Проверка для преподавателей по логину те ФИО
                /// <summary>
                if (role == "Преподаватель")
                {
                    var teachers = DatabaseFacade.Instance.GetAllTeacherNames();
                    bool isTeacherValid = teachers.Any(t => t.ToLower().Contains(login.ToLower()));

                    if (!isTeacherValid)
                    {
                        MessageBox.Show("Преподаватель с таким ФИО не найден в базе дисциплин! Обратитесь к администратору.",
                                        "Доступ запрещен", MessageBoxButton.OK, MessageBoxImage.Stop);
                        return;
                    }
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
        /// Открывает главное окно приложения и закрывает окно авторизации
        /// </summary>
        private void OpenMainWindow()
        {
            var main = new MainWindow();
            main.Show();
            this.Close();
        }
    }
}