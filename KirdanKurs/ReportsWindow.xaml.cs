using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using Microsoft.Win32;

namespace AttendanceApp
{
    /// <summary>
    /// Логика взаимодействия для окна отчётов.
    /// </summary>
    public partial class ReportsWindow : Window
    {
        /// <summary>
        /// Инициализирует окно отчётов.
        /// </summary>
        public ReportsWindow()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Формирует отчёт по посещаемости выбранной группы.
        /// </summary>
        private void AttendanceReport_Click(object sender, RoutedEventArgs e)
        {
            var sb = new StringBuilder();
            sb.AppendLine("ВЕДОМОСТЬ ПОСЕЩАЕМОСТИ ПО ГРУППАМ");
            sb.AppendLine($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}");
            sb.AppendLine();

            foreach (var group in DatabaseFacade.Instance.GetGroups())
            {
                var students = DatabaseFacade.Instance.GetStudents().Where(s => s.GroupId == group.Id).ToList();
                sb.AppendLine($"Группа: {group.Name} (Куратор: {group.Curator})");
                sb.AppendLine($"Количество студентов: {students.Count}");

                int totalRecords = 0;
                int presentRecords = 0;

                foreach (var student in students)
                {
                    var records = DatabaseFacade.Instance.GetAttendanceRecords().Where(a => a.StudentId == student.Id).ToList();
                    int total = records.Count;
                    int present = records.Count(a => a.Status == 0);
                    double percent = total > 0 ? (present * 100.0 / total) : 0;

                    totalRecords += total;
                    presentRecords += present;

                    sb.AppendLine($"  {student.FullName} — посещаемость: {Math.Round(percent, 1)}% (всего: {total}, присутствовал: {present})");
                }

                double groupPercent = totalRecords > 0 ? (presentRecords * 100.0 / totalRecords) : 0;
                sb.AppendLine($"Итого по группе: {Math.Round(groupPercent, 1)}%");
                sb.AppendLine(new string('-', 80));
            }

            TxtReport.Text = sb.ToString();
        }

        /// <summary>
        /// Формирует отчёт по успеваемости студентов.
        /// </summary>
        private void GradesReport_Click(object sender, RoutedEventArgs e)
        {
            var sb = new StringBuilder();
            sb.AppendLine("ВЕДОМОСТЬ УСПЕВАЕМОСТИ ПО ДИСЦИПЛИНАМ");
            sb.AppendLine($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}");
            sb.AppendLine();

            foreach (var discipline in DatabaseFacade.Instance.GetDisciplines())
            {
                sb.AppendLine($"Дисциплина: {discipline.Name} ({discipline.Code})");
                sb.AppendLine($"Преподаватель: {discipline.Teacher} | Вид контроля: {discipline.ControlType}");

                var grades = DatabaseFacade.Instance.GetGrades().Where(g => g.DisciplineId == discipline.Id).ToList();
                if (grades.Count == 0)
                {
                    sb.AppendLine("  Оценок нет.");
                }
                else
                {
                    var students = DatabaseFacade.Instance.GetStudents();
                    foreach (var grade in grades)
                    {
                        var student = students.FirstOrDefault(s => s.Id == grade.StudentId);
                        if (student != null)
                        {
                            sb.AppendLine($"  {student.FullName} ({student.GroupName}) — оценка: {grade.Value}, дата: {grade.Date:dd.MM.yyyy}");
                        }
                    }

                    double avg = grades.Average(g => g.Value);
                    sb.AppendLine($"Средний балл по дисциплине: {Math.Round(avg, 2)}");
                }
                sb.AppendLine(new string('-', 80));
            }

            TxtReport.Text = sb.ToString();
        }

        /// <summary>
        /// Формирует список студентов с задолженностями.
        /// </summary>
        private void DebtorsReport_Click(object sender, RoutedEventArgs e)
        {
            var sb = new StringBuilder();
            sb.AppendLine("СПИСОК ЗАДОЛЖНИКОВ");
            sb.AppendLine($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}");
            sb.AppendLine();

            var allStudents = DatabaseFacade.Instance.GetStudents();
            var allGrades = DatabaseFacade.Instance.GetGrades();
            var allDisciplines = DatabaseFacade.Instance.GetDisciplines();

            bool any = false;

            foreach (var student in allStudents)
            {
                var studentGrades = allGrades.Where(g => g.StudentId == student.Id).ToList();
                var badGrades = studentGrades.Where(g => g.Value <= 2).ToList();

                if (badGrades.Any())
                {
                    any = true;
                    string debts = string.Join(", ", badGrades.Select(bg =>
                        allDisciplines.FirstOrDefault(d => d.Id == bg.DisciplineId)?.Name ?? "Неизвестно"));

                    sb.AppendLine($"{student.FullName} | Группа: {student.GroupName} | Долги: {debts}");
                }
            }

            if (!any)
            {
                sb.AppendLine("Задолженников нет.");
            }

            TxtReport.Text = sb.ToString();
        }

        /// <summary>
        /// Сохраняет отчёт в выбранный формат (TXT или Word).
        /// </summary>
        private void SaveReport_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtReport.Text))
            {
                MessageBox.Show("Сначала сформируйте отчёт!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var saveFileDialog = new SaveFileDialog
            {
                Filter = "Текстовый файл (*.txt)|*.txt|Документ Word (*.doc)|*.doc|Все файлы (*.*)|*.*",
                Title = "Сохранить отчёт",
                FileName = $"Отчёт_{DateTime.Now:yyyy-MM-dd_HH-mm}"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                try
                {
                    string path = saveFileDialog.FileName;
                    string ext = Path.GetExtension(path).ToLower();

                    if (ext == ".doc")
                        SaveAsWord(path, TxtReport.Text);
                    else
                        File.WriteAllText(path, TxtReport.Text, Encoding.UTF8);

                    MessageBox.Show("Отчёт успешно сохранён!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        /// <summary>
        /// Сохраняет отчёт в формате Word (.doc) через HTML-обёртку.
        /// </summary>
        private void SaveAsWord(string path, string text)
        {
            var sb = new StringBuilder();
            sb.AppendLine("<html><head><meta charset='utf-8'></head><body>");
            sb.AppendLine("<pre style='font-family: Consolas, monospace; font-size: 12pt;'>");
            sb.AppendLine(System.Net.WebUtility.HtmlEncode(text));
            sb.AppendLine("</pre></body></html>");
            File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
        }
    }
}