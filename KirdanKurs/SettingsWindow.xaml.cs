using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace AttendanceApp
{
    public partial class SettingsWindow : Window
    {
        private bool _isPasswordVisible = false;
        private string _realPassword = string.Empty;

        public SettingsWindow()
        {
            InitializeComponent();
            LoadCurrentUserInfo();
            ApplyRoleRules();
        }

        private void ApplyRoleRules()
        {
            if (DatabaseFacade.Instance.CurrentUser != null && DatabaseFacade.Instance.CurrentUser.Role != "Администратор")
            {
                DbTab.Visibility = Visibility.Collapsed;
            }
        }

        private void LoadCurrentUserInfo()
        {
            if (DatabaseFacade.Instance.CurrentUser != null)
            {
                TxtCurrentLogin.Text = DatabaseFacade.Instance.CurrentUser.Login;

                var user = DatabaseFacade.Instance.GetUsers().FirstOrDefault(u => u.Login == DatabaseFacade.Instance.CurrentUser.Login);
                _realPassword = user != null ? user.Password : DatabaseFacade.Instance.CurrentUser.Password;

                TxtCurrentPassword.Text = new string('*', _realPassword.Length);
                _isPasswordVisible = false;
            }
        }

        private void ToggleCurrentPassword_Click(object sender, RoutedEventArgs e)
        {
            _isPasswordVisible = !_isPasswordVisible;
            TxtCurrentPassword.Text = _isPasswordVisible ? _realPassword : new string('*', _realPassword.Length);
        }

        private void ChangePassword_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string oldPass = TxtOldPassword.Password.Trim();
                string newPass = TxtNewPassword.Password.Trim();
                string confirmPass = TxtConfirmPassword.Password.Trim();

                if (string.IsNullOrEmpty(oldPass) || string.IsNullOrEmpty(newPass) || string.IsNullOrEmpty(confirmPass))
                {
                    MessageBox.Show("Заполните все поля!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (oldPass != _realPassword)
                {
                    MessageBox.Show("Неверный старый пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (newPass != confirmPass)
                {
                    MessageBox.Show("Новые пароли не совпадают!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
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

                        TxtCurrentPassword.Text = new string('*', _realPassword.Length);
                        _isPasswordVisible = false;

                        MessageBox.Show("Пароль успешно изменен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                        TxtOldPassword.Clear();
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

        private void ClearDb_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Для очистки выполните SQL-запрос в SSMS.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}