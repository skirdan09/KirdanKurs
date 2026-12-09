using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace AttendanceApp
{
    /// <summary>
    /// Логика взаимодействия для окна справочника групп.
    /// </summary>
    public partial class GroupsWindow : Window
    {
        /// <summary>
        /// Инициализирует окно групп и настраивает права доступа.
        /// </summary>
        public GroupsWindow()
        {
            InitializeComponent();
            UpdateGrid();

            if (DatabaseFacade.Instance.CurrentUser != null && DatabaseFacade.Instance.CurrentUser.Role == "Студент")
            {
                ActionPanel.Visibility = Visibility.Collapsed;
                GroupsDataGrid.IsReadOnly = true;
            }
        }

        /// <summary>
        /// Обновляет данные в таблице групп.
        /// </summary>
        private void UpdateGrid()
        {
            GroupsDataGrid.ItemsSource = null;
            GroupsDataGrid.ItemsSource = DatabaseFacade.Instance.GetGroups();
        }

        /// <summary>
        /// Добавляет новую группу.
        /// </summary>
        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            var newGroup = new Group
            {
                Name = "Новая группа",
                Course = 1,
                Specialty = "Не указана",
                Curator = "Не указан"
            };
            DatabaseFacade.Instance.AddGroup(newGroup);
            UpdateGrid();
            GroupsDataGrid.SelectedItem = newGroup;
            GroupsDataGrid.ScrollIntoView(newGroup);
        }

        /// <summary>
        /// Сохраняет изменения в таблице групп.
        /// </summary>
        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            GroupsDataGrid.CommitEdit();
            GroupsDataGrid.CommitEdit();
            MessageBox.Show("Изменения сохранены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}