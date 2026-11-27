using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace AttendanceApp
{
    public partial class StudentsWindow : Window
    {
        public StudentsWindow()
        {
            InitializeComponent();
            CmbGroupFilter.ItemsSource = DatabaseFacade.Instance.GetGroups();
            if (CmbGroupFilter.Items.Count > 0) CmbGroupFilter.SelectedIndex = 0;
        }

        private void CmbGroupFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CmbGroupFilter.SelectedItem is Group selectedGroup)
            {
                StudentsDataGrid.ItemsSource = DatabaseFacade.Instance.GetStudents().Where(s => s.GroupId == selectedGroup.Id).ToList();
            }
            else
            {
                StudentsDataGrid.ItemsSource = DatabaseFacade.Instance.GetStudents();
            }
        }

        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (CmbGroupFilter.SelectedItem is Group selectedGroup)
                {
                    var newStudent = new Student { FullName = "Новый студент", GroupId = selectedGroup.Id };
                    DatabaseFacade.Instance.AddStudent(newStudent);
                    CmbGroupFilter_SelectionChanged(CmbGroupFilter, null!);
                }
                else
                {
                    MessageBox.Show("Выберите группу для добавления студента!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Данные сохранены!", "Успех");
        }
    }
}