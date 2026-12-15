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
        /// <summary>
        /// Инициализирует окно студентов и настраивает права доступа
        /// </summary>
        public StudentsWindow()
        {
            InitializeComponent();
            CmbGroupFilter.ItemsSource = DatabaseFacade.Instance.GetGroups();

            if (CmbGroupFilter.Items.Count > 0) CmbGroupFilter.SelectedIndex = 0;

            var currentUser = DatabaseFacade.Instance.CurrentUser;

            if (currentUser == null || currentUser.Role != "Администратор")
            {
               
                ActionPanel.Visibility = Visibility.Collapsed;
                StudentsDataGrid.IsReadOnly = true;
                if (ActionsColumn != null) ActionsColumn.Visibility = Visibility.Collapsed;

                if (currentUser != null && currentUser.Role == "Студент")
                {
                    var studentGroup = DatabaseFacade.Instance.GetGroups().FirstOrDefault(g => g.Name == currentUser.GroupName);
                    if (studentGroup != null)
                    {
                        CmbGroupFilter.ItemsSource = new System.Collections.Generic.List<Group> { studentGroup };
                        CmbGroupFilter.SelectedIndex = 0;
                        CmbGroupFilter.IsEnabled = false;
                    }
                }
            }
        }

        /// <summary>
        /// Фильтрует список студентов по выбранной группе
        /// </summary>
        private void CmbGroupFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CmbGroupFilter.SelectedItem is Group selectedGroup)
            {
                StudentsDataGrid.ItemsSource = DatabaseFacade.Instance.GetStudents().Where(s => s.GroupId == selectedGroup.Id).ToList();
            }
        }

        /// <summary>
        /// Добавляет нового студента (только администратор)
        /// </summary>
        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            if (DatabaseFacade.Instance.CurrentUser?.Role != "Администратор") return;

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

        /// <summary>
        /// Удаляет выбранного студента (только администратор)
        /// </summary>
        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            if (DatabaseFacade.Instance.CurrentUser?.Role != "Администратор") return;

            var btn = sender as Button;
            if (btn?.DataContext is Student student)
            {
                if (MessageBox.Show($"Удалить студента {student.FullName}?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    DatabaseFacade.Instance.DeleteStudent(student);
                    CmbGroupFilter_SelectionChanged(null!, null!);
                }
            }
        }

        /// <summary>
        /// Сохраняет изменения в таблице (только администратор)
        /// </summary>
        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (DatabaseFacade.Instance.CurrentUser?.Role != "Администратор") return;

            StudentsDataGrid.CommitEdit();
            StudentsDataGrid.CommitEdit();
            DatabaseFacade.Instance.Save();
            MessageBox.Show("Изменения сохранены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}