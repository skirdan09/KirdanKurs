using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace AttendanceApp
{
    /// <summary>
    /// Логика взаимодействия для окна расписания
    /// </summary>
    public partial class ScheduleWindow : Window
    {
        private string[] _daysOfWeek = { "Понедельник", "Вторник", "Среда", "Четверг", "Пятница", "Суббота" };

        /// <summary>
        /// Инициализирует окно расписания и заполняет список групп
        /// </summary>
        public ScheduleWindow()
        {
            InitializeComponent();
            CmbGroup.ItemsSource = DatabaseFacade.Instance.GetGroups();

            if (DatabaseFacade.Instance.CurrentUser != null && DatabaseFacade.Instance.CurrentUser.Role == "Студент")
            {
                var studentGroup = DatabaseFacade.Instance.GetGroups().FirstOrDefault(g => g.Name == DatabaseFacade.Instance.CurrentUser.GroupName);
                if (studentGroup != null)
                {
                    CmbGroup.ItemsSource = new List<Group> { studentGroup };
                    CmbGroup.SelectedIndex = 0;
                    CmbGroup.IsEnabled = false;
                }
            }
            else
            {
                if (CmbGroup.Items.Count > 0) CmbGroup.SelectedIndex = 0;
            }
        }

        /// <summary>
        /// Обрабатывает смену выбранной группы и обновляет расписание
        /// </summary>
        private void CmbGroup_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            GenerateScheduleForSelectedGroup();
        }

        /// <summary>
        /// Обрабатывает нажатие на кнопку обновления расписания
        /// </summary>
        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            GenerateScheduleForSelectedGroup();
        }

        /// <summary>
        /// Генерирует расписание на текущую неделю для выбранной группы
        /// Использует дату начала недели как начальное число чтобы расписание не менялось до следующего понедельника
        /// </summary>
        private void GenerateScheduleForSelectedGroup()
        {
            if (CmbGroup.SelectedItem is not Group selectedGroup) return;

            /// <summary>
            /// Получаем дату понедельника текущей недели
            /// <summary>
            DateTime today = DateTime.Today;
            int diff = (7 + (today.DayOfWeek - DayOfWeek.Monday)) % 7;
            DateTime monday = today.AddDays(-diff);

            /// <summary>
            /// Формируем начальное число  на основе даты и названия группы
            /// <summary>
            int seed = monday.Year * 10000 + monday.Month * 100 + monday.Day + selectedGroup.Name.GetHashCode();
            var rnd = new Random(seed);

            /// <summary>
            /// Обновляем заголовок с датами недели
            /// <summary>
            TxtWeekInfo.Text = $"Неделя с {monday:dd.MM.yyyy} по {monday.AddDays(5):dd.MM.yyyy}";

            ScheduleGrid.Children.Clear();
            ScheduleGrid.RowDefinitions.Clear();

            var availableDisciplines = GetDisciplinesForGroup(selectedGroup.Name);

            for (int i = 0; i < _daysOfWeek.Length; i++)
            {
                ScheduleGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

                var dayLabel = new TextBlock
                {
                    Text = _daysOfWeek[i],
                    FontSize = 14,
                    FontWeight = FontWeights.Bold,
                    Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#6D2331")),
                    Margin = new Thickness(5, 15, 5, 5)
                };
                Grid.SetRow(dayLabel, i);
                Grid.SetColumn(dayLabel, 0);
                ScheduleGrid.Children.Add(dayLabel);

                var daySchedule = new List<string>();
                /// <summary>
                /// Кол-во пар от 2 до 4
                /// <summary>
                int pairCount = rnd.Next(2, 5);

                for (int j = 0; j < pairCount; j++)
                {
                    var discipline = availableDisciplines[rnd.Next(availableDisciplines.Count)];
                    string room = $"Ауд. {rnd.Next(100, 500)}";

                    daySchedule.Add($"{j + 1}. {discipline.Name} ({discipline.Teacher}) — {room}");
                }

                var contentLabel = new TextBlock
                {
                    Text = string.Join("\n", daySchedule),
                    FontSize = 13,
                    Foreground = System.Windows.Media.Brushes.Black,
                    TextWrapping = TextWrapping.Wrap,
                    Margin = new Thickness(5, 15, 5, 15)
                };
                Grid.SetRow(contentLabel, i);
                Grid.SetColumn(contentLabel, 1);
                ScheduleGrid.Children.Add(contentLabel);

                var separator = new Border { BorderBrush = System.Windows.Media.Brushes.LightGray, BorderThickness = new Thickness(0, 1, 0, 0), Margin = new Thickness(0, 5, 0, 0) };
                Grid.SetRow(separator, i);
                Grid.SetColumnSpan(separator, 2);
                ScheduleGrid.Children.Add(separator);
            }
        }

        /// <summary>
        /// Возвращает список дисциплин, соответствующих специальности группы
        /// </summary>
        private List<Discipline> GetDisciplinesForGroup(string groupName)
        {
            var allDisciplines = DatabaseFacade.Instance.GetDisciplines();

            if (groupName.StartsWith("3ПК") || groupName.StartsWith("1ПК"))
                return allDisciplines.Where(d => d.Category == "МДК" || d.Code.StartsWith("ОП")).ToList();

            if (groupName.StartsWith("3СА") || groupName.StartsWith("2БД"))
                return allDisciplines.Where(d => d.Code.StartsWith("ОП") || d.Code.StartsWith("ЕН")).ToList();

            if (groupName.StartsWith("3ВБ") || groupName.StartsWith("1БУ"))
                return allDisciplines.Where(d => d.Category == "Общепрофессиональные" || d.Code.StartsWith("ОГСЭ")).ToList();

            return allDisciplines;
        }
    }
}