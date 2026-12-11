using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace AttendanceApp
{
    /// <summary>
    /// Логика взаимодействия для окна дисциплин
    /// </summary>
    public partial class DisciplinesWindow : Window
    {
        public DisciplinesWindow()
        {
            InitializeComponent();
            UpdateGrid();

            if (DatabaseFacade.Instance.CurrentUser != null && DatabaseFacade.Instance.CurrentUser.Role != "Администратор")
            {
                if (AddBtn != null) AddBtn.Visibility = Visibility.Collapsed;
                if (SaveBtn != null) SaveBtn.Visibility = Visibility.Collapsed;
                if (DisciplinesDataGrid != null)
                {
                    DisciplinesDataGrid.IsReadOnly = true;
                    DisciplinesDataGrid.CanUserAddRows = false;
                }
            }
        }

        private void UpdateGrid()
        {
            DisciplinesDataGrid.ItemsSource = null;
            DisciplinesDataGrid.ItemsSource = DatabaseFacade.Instance.GetDisciplines();
        }

        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            var newItem = new Discipline { Id = DatabaseFacade.Instance.GetDisciplines().Count + 1, Code = "Новый код", Name = "Название", Category = "МДК", Teacher = "ФИО", Hours = 0, ControlType = "Зачёт" };
            DatabaseFacade.Instance.GetDisciplines().Add(newItem);
            DatabaseFacade.Instance.Save();
            UpdateGrid();

            DisciplinesDataGrid.SelectedItem = newItem;
            DisciplinesDataGrid.ScrollIntoView(newItem);
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            DisciplinesDataGrid.CommitEdit();
            DisciplinesDataGrid.CommitEdit();
            DatabaseFacade.Instance.Save();
            MessageBox.Show("Данные успешно сохранены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void EditBtn_Click(object sender, RoutedEventArgs e)
        {
            if (DatabaseFacade.Instance.CurrentUser?.Role != "Администратор") return;

            var btn = sender as Button;
            if (btn?.DataContext is Discipline item)
            {
                DisciplinesDataGrid.SelectedItem = item;
                DisciplinesDataGrid.CurrentCell = new DataGridCellInfo(item, DisciplinesDataGrid.Columns[0]);
                DisciplinesDataGrid.BeginEdit();
            }
        }

        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            if (DatabaseFacade.Instance.CurrentUser?.Role != "Администратор") return;

            var btn = sender as Button;
            if (btn?.DataContext is Discipline item)
            {
                if (MessageBox.Show($"Удалить \"{item.Name}\"?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    DatabaseFacade.Instance.GetDisciplines().Remove(item);
                    DatabaseFacade.Instance.Save();
                    UpdateGrid();
                }
            }
        }

        private void Filter_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            string? category = btn?.Tag?.ToString();

            if (string.IsNullOrEmpty(category) || category == "Все")
                DisciplinesDataGrid.ItemsSource = DatabaseFacade.Instance.GetDisciplines();
            else
                DisciplinesDataGrid.ItemsSource = DatabaseFacade.Instance.GetDisciplines().Where(d => d.Category == category).ToList();
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string searchText = SearchTextBox.Text?.ToLower() ?? "";
            if (string.IsNullOrWhiteSpace(searchText))
            {
                DisciplinesDataGrid.ItemsSource = DatabaseFacade.Instance.GetDisciplines();
                return;
            }
            DisciplinesDataGrid.ItemsSource = DatabaseFacade.Instance.GetDisciplines().Where(d =>
                (d.Name != null && d.Name.ToLower().Contains(searchText)) ||
                (d.Code != null && d.Code.ToLower().Contains(searchText)) ||
                (d.Teacher != null && d.Teacher.ToLower().Contains(searchText))
            ).ToList();
        }
    }
}