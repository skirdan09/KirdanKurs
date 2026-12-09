using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace AttendanceApp
{
    /// <summary>
    /// Логика взаимодействия для окна посещаемости
    /// </summary>
    public partial class AttendanceWindow : Window
    {
        private List<AttendanceViewModel> _currentStudents = new List<AttendanceViewModel>();
        private bool _isStudentMode = false;
        private Student? _currentStudent = null;

        /// <summary>
        /// Инициализирует окно посещаемости, загружает списки групп и дисциплин
        /// </summary>
        public AttendanceWindow()
        {
            InitializeComponent();

            if (DatabaseFacade.Instance.CurrentUser != null && DatabaseFacade.Instance.CurrentUser.Role == "Преподаватель")
            {
                string teacherLogin = DatabaseFacade.Instance.CurrentUser.Login.ToLower();
                var teacherDisciplines = DatabaseFacade.Instance.GetDisciplines()
                    .Where(d => d.Teacher.ToLower().Contains(teacherLogin))
                    .ToList();

                if (teacherDisciplines.Count == 0)
                    CmbDiscipline.ItemsSource = DatabaseFacade.Instance.GetDisciplines();
                else
                    CmbDiscipline.ItemsSource = teacherDisciplines;
            }
            else
            {
                CmbDiscipline.ItemsSource = DatabaseFacade.Instance.GetDisciplines();
            }

            if (DatabaseFacade.Instance.CurrentUser != null && DatabaseFacade.Instance.CurrentUser.Role == "Студент")
            {
                _isStudentMode = true;
                TxtHeader.Text = "Моя посещаемость";
                BtnSave.Visibility = Visibility.Collapsed;
                TxtTopic.IsReadOnly = true;

                var studentGroup = DatabaseFacade.Instance.GetGroups().FirstOrDefault(g => g.Name == DatabaseFacade.Instance.CurrentUser.GroupName);
                if (studentGroup != null)
                {
                    CmbGroup.ItemsSource = new List<Group> { studentGroup };
                    CmbGroup.SelectedIndex = 0;
                    CmbGroup.IsEnabled = false;

                    string login = DatabaseFacade.Instance.CurrentUser.Login.ToLower();
                    var students = DatabaseFacade.Instance.GetStudents().Where(s => s.GroupId == studentGroup.Id).ToList();

                    _currentStudent = students.FirstOrDefault(s => s.FullName.ToLower().Contains(login));
                    if (_currentStudent == null) _currentStudent = students.FirstOrDefault();
                }
                StudentsDataGrid.IsReadOnly = true;
            }
            else
            {
                CmbGroup.ItemsSource = DatabaseFacade.Instance.GetGroups();
                if (CmbGroup.Items.Count > 0) CmbGroup.SelectedIndex = 0;
            }

            if (CmbDiscipline.Items.Count > 0) CmbDiscipline.SelectedIndex = 0;
        }

        /// <summary>
        /// Обрабатывает смену выбранной группы и обновляет данные
        /// </summary>
        private void CmbGroup_SelectionChanged(object sender, SelectionChangedEventArgs e) => LoadData();

        /// <summary>
        /// Обрабатывает смену выбранной дисциплины и обновляет данные
        /// </summary>
        private void CmbDiscipline_SelectionChanged(object sender, SelectionChangedEventArgs e) => LoadData();

        /// <summary>
        /// Загружает данные о посещаемости в таблицу
        /// </summary>
        private void LoadData()
        {
            if (CmbGroup.SelectedItem is not Group selectedGroup || CmbDiscipline.SelectedItem is not Discipline selectedDiscipline)
                return;

            var attendanceRecords = DatabaseFacade.Instance.GetAttendanceRecords();

            if (_isStudentMode)
            {
                if (_currentStudent != null)
                {
                    var record = attendanceRecords.FirstOrDefault(a => a.StudentId == _currentStudent.Id && a.DisciplineId == selectedDiscipline.Id);

                    _currentStudents = new List<AttendanceViewModel>
                    {
                        new AttendanceViewModel
                        {
                            StudentId = _currentStudent.Id,
                            FullName = _currentStudent.FullName,
                            Status = record != null ? record.Status : 0,
                            StatusText = record != null ? GetStatusText(record.Status) : "Не отмечен"
                        }
                    };
                }
            }
            else
            {
                var students = DatabaseFacade.Instance.GetStudents().Where(s => s.GroupId == selectedGroup.Id).ToList();
                _currentStudents = students.Select(s =>
                {
                    var record = attendanceRecords.FirstOrDefault(a => a.StudentId == s.Id && a.DisciplineId == selectedDiscipline.Id);
                    return new AttendanceViewModel
                    {
                        StudentId = s.Id,
                        FullName = s.FullName,
                        Status = record != null ? record.Status : 0,
                        StatusText = record != null ? GetStatusText(record.Status) : ""
                    };
                }).ToList();
            }

            StudentsDataGrid.ItemsSource = _currentStudents;
        }

        /// <summary>
        /// Сохраняет журнал посещаемости в бд
        /// </summary>
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (_isStudentMode) return;

            if (CmbDiscipline.SelectedItem is Discipline selectedDiscipline)
            {
                try
                {
                    string topic = TxtTopic.Text.Trim();
                    foreach (var student in _currentStudents)
                    {
                        DatabaseFacade.Instance.AddAttendance(new AttendanceRecord
                        {
                            StudentId = student.StudentId,
                            DisciplineId = selectedDiscipline.Id,
                            Date = DateTime.Now,
                            Topic = topic,
                            Status = student.Status
                        });
                    }
                    MessageBox.Show("Журнал посещаемости успешно сохранен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        /// <summary>
        /// Возвращает текстовое описание статуса посещаемости
        /// </summary>
        private string GetStatusText(int status)
        {
            return status switch
            {
                0 => "Присутствовал",
                1 => "Уважительная причина",
                2 => "Неуважительная причина",
                3 => "Опоздал",
                _ => "Неизвестно"
            };
        }
    }

    /// <summary>
    /// Для отображения посещаемости в таблице
    /// </summary>
    public class AttendanceViewModel
    {
        public int StudentId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public int Status { get; set; }
        public string StatusText { get; set; } = string.Empty;
    }
}