using System;
using System.Linq;
using System.Windows;

namespace AttendanceApp
{
    /// <summary>
    /// Логика взаимодействия для главного окна
    /// </summary>
    public partial class MainWindow : Window
    {
        /// <summary>
        /// Инициализирует главное окно
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();
            ApplyRoleRules();
            UpdateDate();
        }

        /// <summary>
        /// Обновляет текущую дату и время
        /// </summary>
        private void UpdateDate()
        {
            string[] days = { "Воскресенье", "Понедельник", "Вторник", "Среда", "Четверг", "Пятница", "Суббота" };
            DateTime now = DateTime.Now;
            TxtDate.Text = $"{days[(int)now.DayOfWeek]}, {now:dd MMMM yyyy, HH:mm}";
        }

        /// <summary>
        /// Применяет правила интерфейса в зависимости от роли пользователя
        /// </summary>
        private void ApplyRoleRules()
        {
            if (DatabaseFacade.Instance.CurrentUser == null) return;

            if (DatabaseFacade.Instance.CurrentUser.Role == "Студент")
            {
                TxtWelcome.Text = $"Добро пожаловать, Студент {DatabaseFacade.Instance.CurrentUser.Login} (Группа: {DatabaseFacade.Instance.CurrentUser.GroupName})";
                TxtSubWelcome.Text = "Здесь вы можете просматривать свою успеваемость и расписание.";

                BtnDisciplines.Visibility = Visibility.Collapsed;
                BtnReports.Visibility = Visibility.Collapsed;
                BtnStudents.Visibility = Visibility.Collapsed;
                BtnGroups.Visibility = Visibility.Collapsed;
                BtnAttendance.Visibility = Visibility.Collapsed;

                StudentChart.Visibility = Visibility.Visible;
                TeacherChart.Visibility = Visibility.Collapsed;
                TeacherQuickActions.Visibility = Visibility.Collapsed;
                StudentQuickActions.Visibility = Visibility.Visible;
                TeacherBottomPanel.Visibility = Visibility.Collapsed;

                TxtStatsTitle.Text = $"Статистика группы {DatabaseFacade.Instance.CurrentUser.GroupName}";

                int studentCount = DatabaseFacade.Instance.GetStudents().Count(s => s.GroupName == DatabaseFacade.Instance.CurrentUser.GroupName);
                TxtStat1Name.Text = "Человек в группе";
                TxtStat1Value.Text = studentCount.ToString();

                TxtStat2Name.Text = "Дисциплин всего";
                TxtStat2Value.Text = DatabaseFacade.Instance.GetDisciplines().Count.ToString();

                TxtStat3Name.Text = "Долгов";
                TxtStat3Value.Text = "0";

                TxtStat4Name.Text = "Посещаемость";
                TxtStat4Value.Text = "85%";
            }
            else
            {
                TxtWelcome.Text = $"Добро пожаловать, Преподаватель {DatabaseFacade.Instance.CurrentUser.Login}";
                TxtSubWelcome.Text = "Здесь вы можете вести учет посещаемости и успеваемости студентов.";
                TxtTeacherName.Text = $"Преподаватель: {DatabaseFacade.Instance.CurrentUser.Login}";

                StudentChart.Visibility = Visibility.Collapsed;
                TeacherChart.Visibility = Visibility.Visible;
                TeacherQuickActions.Visibility = Visibility.Visible;
                StudentQuickActions.Visibility = Visibility.Collapsed;
                TeacherBottomPanel.Visibility = Visibility.Visible;

                TxtStatsTitle.Text = "Краткая статистика";
                TxtStat1Name.Text = "Студентов";
                TxtStat1Value.Text = DatabaseFacade.Instance.GetStudents().Count.ToString();
                TxtStat2Name.Text = "Групп";
                TxtStat2Value.Text = DatabaseFacade.Instance.GetGroups().Count.ToString();
                TxtStat3Name.Text = "Дисциплин";
                TxtStat3Value.Text = DatabaseFacade.Instance.GetDisciplines().Count.ToString();
                TxtStat4Name.Text = "Задолженностей";
                TxtStat4Value.Text = "0";
            }
        }

        /// <summary>
        /// Закрывает приложение
        /// </summary>
        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        /// <summary>
        /// Открывает окно студентов
        /// </summary>
        private void BtnStudents_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var win = new StudentsWindow();
                win.Owner = this;
                win.ShowDialog();
                ApplyRoleRules();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Открывает окно групп
        /// </summary>
        private void BtnGroups_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var win = new GroupsWindow();
                win.Owner = this;
                win.ShowDialog();
                ApplyRoleRules();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Открывает окно дисциплин
        /// </summary>
        private void BtnDisciplines_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var win = new DisciplinesWindow();
                win.Owner = this;
                win.ShowDialog();
                ApplyRoleRules();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Открывает окно посещаемости
        /// </summary>
        private void BtnAttendance_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var win = new AttendanceWindow();
                win.Owner = this;
                win.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Открывает окно настроек
        /// </summary>
        private void BtnSettings_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var win = new SettingsWindow();
                win.Owner = this;
                win.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Открывает окно успеваемости
        /// </summary>
        private void BtnGrades_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var win = new GradesWindow();
                win.Owner = this;
                win.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии успеваемости: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}