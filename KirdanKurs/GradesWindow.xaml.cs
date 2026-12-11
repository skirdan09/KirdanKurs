using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace AttendanceApp
{
    /// <summary>
    /// Логика взаимодействия для окна успеваемости
    /// </summary>
    public partial class GradesWindow : Window
    {
        private List<GradeViewModel> _currentStudents = new List<GradeViewModel>();
        private bool _isStudentMode = false;

        /// <summary>
        /// Инициализирует окно успеваемости
        /// </summary>
        public GradesWindow()
        {
            InitializeComponent();

            if (DatabaseFacade.Instance.CurrentUser?.Role == "Преподаватель")
            {
                string teacherLogin = DatabaseFacade.Instance.CurrentUser.Login.ToLower();
                var teacherDisciplines = DatabaseFacade.Instance.GetDisciplines()
                    .Where(d => d.Teacher.ToLower().Contains(teacherLogin))
                    .ToList();

                CmbDiscipline.ItemsSource = teacherDisciplines.Count > 0 ? teacherDisciplines : DatabaseFacade.Instance.GetDisciplines();
            }
            else
            {
                CmbDiscipline.ItemsSource = DatabaseFacade.Instance.GetDisciplines();
            }

            CmbGroup.ItemsSource = DatabaseFacade.Instance.GetGroups();

            if (DatabaseFacade.Instance.CurrentUser != null && DatabaseFacade.Instance.CurrentUser.Role == "Студент")
            {
                _isStudentMode = true;
                TxtHeader.Text = "Мои оценки";
                BtnSave.Visibility = Visibility.Collapsed;

                var studentGroup = DatabaseFacade.Instance.GetGroups().FirstOrDefault(g => g.Name == DatabaseFacade.Instance.CurrentUser.GroupName);
                if (studentGroup != null)
                {
                    CmbGroup.ItemsSource = new List<Group> { studentGroup };
                    CmbGroup.SelectedIndex = 0;
                    CmbGroup.IsEnabled = false;
                }

                GradesDataGrid.IsReadOnly = true;
            }
            else
            {
                if (CmbGroup.Items.Count > 0) CmbGroup.SelectedIndex = 0;
            }

            if (CmbDiscipline.Items.Count > 0) CmbDiscipline.SelectedIndex = 0;
            if (CmbControlType.Items.Count > 0) CmbControlType.SelectedIndex = 0;
        }

        private void CmbGroup_SelectionChanged(object sender, SelectionChangedEventArgs e) => LoadData();
        private void CmbDiscipline_SelectionChanged(object sender, SelectionChangedEventArgs e) => LoadData();

        /// <summary>
        /// Загружает список студентов и их оценки
        /// </summary>
        private void LoadData()
        {
            if (CmbGroup.SelectedItem is not Group selectedGroup || CmbDiscipline.SelectedItem is not Discipline selectedDiscipline)
                return;

            var students = DatabaseFacade.Instance.GetStudents().Where(s => s.GroupId == selectedGroup.Id).ToList();

            if (_isStudentMode)
            {
                string login = DatabaseFacade.Instance.CurrentUser.Login.ToLower();
                var currentStudent = students.FirstOrDefault(s => s.FullName.ToLower().Contains(login));

                if (currentStudent != null)
                {
                    var grade = DatabaseFacade.Instance.GetGrades().FirstOrDefault(g => g.StudentId == currentStudent.Id && g.DisciplineId == selectedDiscipline.Id);
                    _currentStudents = new List<GradeViewModel>
                    {
                        new GradeViewModel
                        {
                            StudentId = currentStudent.Id,
                            FullName = currentStudent.FullName,
                            Grade = grade != null ? grade.Value.ToString() : "-",
                            Date = grade != null ? grade.Date.ToString("dd.MM.yyyy") : "-"
                        }
                    };
                }
                else
                {
                    _currentStudents = new List<GradeViewModel>();
                }
            }
            else
            {
                _currentStudents = students.Select(s =>
                {
                    var grade = DatabaseFacade.Instance.GetGrades().FirstOrDefault(g => g.StudentId == s.Id && g.DisciplineId == selectedDiscipline.Id);
                    return new GradeViewModel
                    {
                        StudentId = s.Id,
                        FullName = s.FullName,
                        Grade = grade != null ? grade.Value.ToString() : "",
                        Date = grade != null ? grade.Date.ToString("dd.MM.yyyy") : ""
                    };
                }).ToList();
            }

            GradesDataGrid.ItemsSource = _currentStudents;
        }

        /// <summary>
        /// Сохраняет выставленные оценки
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
                        if (int.TryParse(student.Grade, out int gradeValue))
                        {
                            DateTime gradeDate = DateTime.Now;
                            if (!string.IsNullOrWhiteSpace(student.Date) && DateTime.TryParse(student.Date, out DateTime parsedDate))
                            {
                                gradeDate = parsedDate;
                            }

                            DatabaseFacade.Instance.SaveGradeWithDate(student.StudentId, selectedDiscipline.Id, gradeValue, gradeDate);
                        }
                    }
                    MessageBox.Show("Оценки успешно сохранены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }

    /// <summary>
    ///Для отображения успеваемости
    /// </summary>
    public class GradeViewModel
    {
        public int StudentId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Grade { get; set; } = string.Empty;
        public string Date { get; set; } = string.Empty;
    }
}