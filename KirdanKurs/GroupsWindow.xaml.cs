using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace AttendanceApp
{
    public partial class GroupsWindow : Window
    {
        public GroupsWindow()
        {
            InitializeComponent();
            UpdateGrid();
        }

        private void UpdateGrid()
        {
            GroupsDataGrid.ItemsSource = null;
            GroupsDataGrid.ItemsSource = Database.GetGroups();
        }

        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            var newGroup = new Group { Name = "Новая группа" };
            Database.AddGroup(newGroup);
            UpdateGrid();
            GroupsDataGrid.SelectedItem = newGroup;
            GroupsDataGrid.ScrollIntoView(newGroup);
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            GroupsDataGrid.CommitEdit();
            GroupsDataGrid.CommitEdit();
            MessageBox.Show("Изменения сохранены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            if (btn?.DataContext is Group group)
            {
                if (MessageBox.Show($"Удалить группу \"{group.Name}\"?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    Database.DeleteGroup(group);
                    UpdateGrid();
                }
            }
        }
    }
}