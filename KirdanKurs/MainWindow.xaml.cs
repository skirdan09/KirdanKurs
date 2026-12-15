using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace AttendanceApp
{
    /// <summary>
    /// Логика взаимодействия для главного окна.
    /// </summary>
    public partial class MainWindow : Window
    {
        /// <summary>
        /// Инициализирует главное окно.
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();
            ApplyRoleRules();
            UpdateDate();
            LoadGradesData();
        }

        /// <summary>
        /// Обновляет текущую дату и время.
        /// </summary>
        private void UpdateDate()
        {
            string[] days = { "Воскресенье", "Понедельник", "Вторник", "Среда", "Четверг", "Пятница", "Суббота" };
            DateTime now = DateTime.Now;
            TxtDate.Text = $"{days[(int)now.DayOfWeek]}, {now:dd MMMM yyyy, HH:mm}";
        }

        /// <summary>
        /// Загружает данные об успеваемости в таблицы должников и отличников.
        /// </summary>
        private void LoadGradesData()
        {
            if (DatabaseFacade.Instance.CurrentUser == null || DatabaseFacade.Instance.CurrentUser.Role != "Преподаватель")
                return;

            var allStudents = DatabaseFacade.Instance.GetStudents();
            var allGrades = DatabaseFacade.Instance.GetGrades();
            var allDisciplines = DatabaseFacade.Instance.GetDisciplines();

            var debtorsList = new List<StudentGradeViewModel>();
            var excellentList = new List<StudentGradeViewModel>();

            foreach (var student in allStudents)
            {
                var studentGrades = allGrades.Where(g => g.StudentId == student.Id).ToList();
                if (studentGrades.Count == 0) continue;

                double avgGrade = studentGrades.Average(g => g.Value);
                var badGrades = studentGrades.Where(g => g.Value <= 2).ToList();

                if (badGrades.Any())
                {
                    string debts = string.Join(", ", badGrades.Select(bg =>
                        allDisciplines.FirstOrDefault(d => d.Id == bg.DisciplineId)?.Name ?? "Неизвестно"));

                    debtorsList.Add(new StudentGradeViewModel
                    {
                        FullName = student.FullName,
                        GroupName = student.GroupName,
                        Debt = debts
                    });
                }

                if (avgGrade >= 4.5)
                {
                    excellentList.Add(new StudentGradeViewModel
                    {
                        FullName = student.FullName,
                        GroupName = student.GroupName,
                        AvgGrade = Math.Round(avgGrade, 2).ToString()
                    });
                }
            }

            DebtorsDataGrid.ItemsSource = debtorsList;
            ExcellentDataGrid.ItemsSource = excellentList;
        }

        /// <summary>
        /// Применяет правила интерфейса в зависимости от роли пользователя.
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

                string login = DatabaseFacade.Instance.CurrentUser.Login.ToLower();
                var currentStudent = DatabaseFacade.Instance.GetStudents().FirstOrDefault(s => s.FullName.ToLower().Contains(login));

                if (currentStudent != null)
                {
                    var records = DatabaseFacade.Instance.GetAttendanceRecords().Where(a => a.StudentId == currentStudent.Id).ToList();
                    int total = records.Count;
                    int present = records.Count(a => a.Status == 0);
                    double percent = total > 0 ? (present * 100.0 / total) : 0;
                    TxtStat4Value.Text = $"{Math.Round(percent, 1)}%";
                }
                else
                {
                    TxtStat4Value.Text = "0%";
                }
                TxtStat4Name.Text = "Посещаемость";

                var group = DatabaseFacade.Instance.GetGroups().FirstOrDefault(g => g.Name == DatabaseFacade.Instance.CurrentUser.GroupName);
                if (group != null && !string.IsNullOrEmpty(group.Curator))
                {
                    TxtCurator.Visibility = Visibility.Visible;
                    TxtCurator.Text = $"Ваш куратор: {group.Curator}";
                }
                else
                {
                    TxtCurator.Visibility = Visibility.Collapsed;
                }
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
                TxtCurator.Visibility = Visibility.Collapsed;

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
        /// Закрывает приложение.
        /// </summary>
        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        /// <summary>
        /// Открывает окно студентов.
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
        /// Открывает окно групп.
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
        /// Открывает окно дисциплин.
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
        /// Открывает окно посещаемости.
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
        /// Открывает окно настроек.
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
        /// Открывает окно успеваемости.
        /// </summary>
        private void BtnGrades_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var win = new GradesWindow();
                win.Owner = this;
                win.ShowDialog();
                LoadGradesData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии успеваемости: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Открывает окно расписания занятий.
        /// </summary>
        private void BtnSchedule_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var win = new ScheduleWindow();
                win.Owner = this;
                win.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии расписания: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Открывает окно отчётов.
        /// </summary>
        private void BtnReports_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var win = new ReportsWindow();
                win.Owner = this;
                win.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии отчётов: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    /// <summary>
    /// Модель для отображения данных об успеваемости.
    /// </summary>
    public class StudentGradeViewModel
    {
        public string FullName { get; set; } = string.Empty;
        public string GroupName { get; set; } = string.Empty;
        public string Debt { get; set; } = string.Empty;
        public string AvgGrade { get; set; } = string.Empty;
    }
}