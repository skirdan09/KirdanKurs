using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace AttendanceApp
{
    /// <summary>
    /// Логика взаимодействия для окна справочника студентов
    /// </summary>
    public partial class StudentsWindow : Window
    {
        public StudentsWindow()
        {
            InitializeComponent();
            CmbGroupFilter.ItemsSource = DatabaseFacade.Instance.GetGroups();

            if (CmbGroupFilter.Items.Count > 0) CmbGroupFilter.SelectedIndex = 0;

            if (DatabaseFacade.Instance.CurrentUser != null && DatabaseFacade.Instance.CurrentUser.Role != "Администратор")
            {
                ActionPanel.Visibility = Visibility.Collapsed;
                StudentsDataGrid.IsReadOnly = true;
            }
            else
            {
                var studentGroup = DatabaseFacade.Instance.GetGroups().FirstOrDefault(g => g.Name == DatabaseFacade.Instance.CurrentUser.GroupName);
                if (studentGroup != null && DatabaseFacade.Instance.CurrentUser.Role == "Студент")
                {
                    CmbGroupFilter.ItemsSource = new System.Collections.Generic.List<Group> { studentGroup };
                    CmbGroupFilter.SelectedIndex = 0;
                    CmbGroupFilter.IsEnabled = false;
                }
            }
        }

        private void CmbGroupFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CmbGroupFilter.SelectedItem is Group selectedGroup)
            {
                StudentsDataGrid.ItemsSource = DatabaseFacade.Instance.GetStudents().Where(s => s.GroupId == selectedGroup.Id).ToList();
            }
        }

        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            if (CmbGroupFilter.SelectedItem is Group selectedGroup)
            {
                var newStudent = new Student
                {
                    FullName = "Новый студент",
                    GroupId = selectedGroup.Id,
                    BirthDate = DateTime.Now,
                    Contact = "Не указано",
                    Status = "Обучается"
                };
                DatabaseFacade.Instance.AddStudent(newStudent);
                CmbGroupFilter_SelectionChanged(null!, null!);
            }
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            StudentsDataGrid.CommitEdit();
            StudentsDataGrid.CommitEdit();
            DatabaseFacade.Instance.Save();
            MessageBox.Show("Изменения сохранены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}