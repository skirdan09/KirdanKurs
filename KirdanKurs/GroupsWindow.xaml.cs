using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace AttendanceApp
{
    /// <summary>
    /// Логика взаимодействия для окна групп.
    /// </summary>
    public partial class GroupsWindow : Window
    {
        /// <summary>
        /// Инициализирует окно групп.
        /// </summary>
        public GroupsWindow()
        {
            InitializeComponent();
            UpdateGrid();
        }

        /// <summary>
        /// Обновляет таблицу групп.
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
            try
            {
                var newGroup = new Group { Name = "Новая группа" };
                DatabaseFacade.Instance.AddGroup(newGroup);
                UpdateGrid();
                GroupsDataGrid.SelectedItem = newGroup;
                GroupsDataGrid.ScrollIntoView(newGroup);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Сохраняет изменения в таблице.
        /// </summary>
        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            GroupsDataGrid.CommitEdit();
            GroupsDataGrid.CommitEdit();
            MessageBox.Show("Изменения сохранены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        /// <summary>
        /// Удаляет выбранную группу.
        /// </summary>
        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            if (btn?.DataContext is Group group)
            {
                if (MessageBox.Show($"Удалить группу \"{group.Name}\"?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    try
                    {
                        DatabaseFacade.Instance.DeleteGroup(group);
                        UpdateGrid();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }
    }
}