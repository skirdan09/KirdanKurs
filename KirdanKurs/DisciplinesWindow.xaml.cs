using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace AttendanceApp
{
    /// <summary>
    /// Логика взаимодействия для окна дисциплин.
    /// </summary>
    public partial class DisciplinesWindow : Window
    {
        /// <summary>
        /// Инициализирует окно дисциплин.
        /// </summary>
        public DisciplinesWindow()
        {
            InitializeComponent();
            UpdateGrid();
        }

        /// <summary>
        /// Обновляет таблицу дисциплин.
        /// </summary>
        private void UpdateGrid()
        {
            DisciplinesDataGrid.ItemsSource = null;
            DisciplinesDataGrid.ItemsSource = DatabaseFacade.Instance.GetDisciplines();
        }

        /// <summary>
        /// Добавляет новую дисциплину.
        /// </summary>
        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var newItem = new Discipline { Id = DatabaseFacade.Instance.GetDisciplines().Count + 1, Code = "Новый код", Name = "Название", Category = "МДК", Teacher = "ФИО", Hours = 0 };
                DatabaseFacade.Instance.GetDisciplines().Add(newItem);
                UpdateGrid();

                DisciplinesDataGrid.SelectedItem = newItem;
                DisciplinesDataGrid.ScrollIntoView(newItem);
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
            DisciplinesDataGrid.CommitEdit();
            DisciplinesDataGrid.CommitEdit();
            MessageBox.Show("Данные успешно сохранены в общую базу!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        /// <summary>
        /// Включает режим редактирования для выбранной дисциплины.
        /// </summary>
        private void EditBtn_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            if (btn?.DataContext is Discipline item)
            {
                DisciplinesDataGrid.SelectedItem = item;
                DisciplinesDataGrid.CurrentCell = new DataGridCellInfo(item, DisciplinesDataGrid.Columns[0]);
                DisciplinesDataGrid.BeginEdit();
            }
        }

        /// <summary>
        /// Удаляет выбранную дисциплину.
        /// </summary>
        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            if (btn?.DataContext is Discipline item)
            {
                if (MessageBox.Show($"Удалить \"{item.Name}\"?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    try
                    {
                        DatabaseFacade.Instance.GetDisciplines().Remove(item);
                        UpdateGrid();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        /// <summary>
        /// Фильтрует дисциплины по категории.
        /// </summary>
        private void Filter_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            string? category = btn?.Tag?.ToString();

            if (string.IsNullOrEmpty(category) || category == "Все")
                DisciplinesDataGrid.ItemsSource = DatabaseFacade.Instance.GetDisciplines();
            else
                DisciplinesDataGrid.ItemsSource = DatabaseFacade.Instance.GetDisciplines().Where(d => d.Category == category).ToList();
        }

        /// <summary>
        /// Выполняет поиск по дисциплинам.
        /// </summary>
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