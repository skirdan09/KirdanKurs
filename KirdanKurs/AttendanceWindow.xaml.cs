using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace AttendanceApp
{
    /// <summary>
    /// Логика взаимодействия для окна посещаемости.
    /// </summary>
    public partial class AttendanceWindow : Window
    {
        private List<AttendanceViewModel> _currentStudents = new List<AttendanceViewModel>();
        private bool _isStudentMode = false;

        /// <summary>
        /// Инициализирует окно посещаемости.
        /// </summary>
        public AttendanceWindow()
        {
            InitializeComponent();
            CmbDiscipline.ItemsSource = DatabaseFacade.Instance.GetDisciplines();

            if (DatabaseFacade.Instance.CurrentUser != null && DatabaseFacade.Instance.CurrentUser.Role == "Студент")
            {
                _isStudentMode = true;
                TxtHeader.Text = "Моя посещаемость";
                BtnSave.Visibility = Visibility.Collapsed;

                var studentGroup = DatabaseFacade.Instance.GetGroups().FirstOrDefault(g => g.Name == DatabaseFacade.Instance.CurrentUser.GroupName);
                if (studentGroup != null)
                {
                    CmbGroup.ItemsSource = new List<Group> { studentGroup };
                    CmbGroup.SelectedIndex = 0;
                    CmbGroup.IsEnabled = false;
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
        /// Загружает студентов при выборе группы.
        /// </summary>
        private void CmbGroup_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CmbGroup.SelectedItem is Group selectedGroup)
            {
                var students = DatabaseFacade.Instance.GetStudents().Where(s => s.GroupId == selectedGroup.Id).ToList();
                _currentStudents = students.Select(s => new AttendanceViewModel
                {
                    StudentId = s.Id,
                    FullName = s.FullName,
                    IsPresent = true
                }).ToList();

                StudentsDataGrid.ItemsSource = _currentStudents;
            }
        }

        /// <summary>
        /// Сохраняет отметки о посещаемости.
        /// </summary>
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (_isStudentMode) return;

            if (CmbDiscipline.SelectedItem is Discipline selectedDiscipline)
            {
                try
                {
                    foreach (var student in _currentStudents)
                    {
                        DatabaseFacade.Instance.AddAttendance(new AttendanceRecord
                        {
                            StudentId = student.StudentId,
                            DisciplineId = selectedDiscipline.Id,
                            Date = DateTime.Now,
                            IsPresent = student.IsPresent
                        });
                    }
                    MessageBox.Show("Посещаемость успешно сохранена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }

    /// <summary>
    /// Модель для отображения посещаемости в таблице.
    /// </summary>
    public class AttendanceViewModel
    {
        public int StudentId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public bool IsPresent { get; set; }
    }
}