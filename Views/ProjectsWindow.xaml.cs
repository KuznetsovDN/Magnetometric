using Magnetometric.Entities;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.EntityFrameworkCore;

namespace Magnetometric.Views
{
    /// <summary>
    /// Логика взаимодействия для ProjectsWindow.xaml
    /// </summary>
    public partial class ProjectsWindow : Window
    {
        public ProjectsWindow()
        {
            InitializeComponent();
            LoadProjects();
            LoadFilters();
        }

        #region Загрузка данных

        private void LoadProjects()
        {
            try
            {
                using (var context = new MagnetometricContext())
                {
                    var projects = context.Projects
                        .Include(p => p.Contractor)
                        .Include(p => p.Status)
                        .OrderByDescending(p => p.StartDate)
                        .ToList();

                    ProjectsDataGrid.ItemsSource = projects;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки проектов: {ex.Message}", "Ошибка",
                               MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadFilters()
        {
            try
            {
                using (var context = new MagnetometricContext())
                {
                    // Загрузка статусов проектов
                    var statuses = context.ProjectStatuses.ToList();
                    statuses.Insert(0, new ProjectStatus { ProjectStatusId = 0, Name = "Все статусы" });
                    StatusFilterComboBox.ItemsSource = statuses;
                    StatusFilterComboBox.DisplayMemberPath = "Name";
                    StatusFilterComboBox.SelectedValuePath = "ProjectStatusId";
                    StatusFilterComboBox.SelectedIndex = 0;

                    // Загрузка менеджеров
                    var managers = context.Persons
                        .Where(p => p.Role.Name == "Менеджер")
                        .ToList();
                    managers.Insert(0, new Person { PersonId = 0, LastName = "Все менеджеры" });
                    ManagerFilterComboBox.ItemsSource = managers;
                    ManagerFilterComboBox.DisplayMemberPath = "LastName";
                    ManagerFilterComboBox.SelectedValuePath = "PersonId";
                    ManagerFilterComboBox.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки фильтров: {ex.Message}", "Ошибка",
                               MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        #endregion

        #region Фильтрация

        private void ApplyFilters()
        {
            try
            {
                using (var context = new MagnetometricContext())
                {
                    var query = context.Projects
                        .Include(p => p.Contractor)
                        .Include(p => p.Status)
                        .AsQueryable();

                    if (StatusFilterComboBox.SelectedItem is ProjectStatus status && status.ProjectStatusId != 0)
                    {
                        query = query.Where(p => p.StatusId == status.ProjectStatusId);
                    }

                    if (ManagerFilterComboBox.SelectedItem is Person manager && manager.PersonId != 0)
                    {
                        query = query.Where(p => p.ContractorId == manager.PersonId);
                    }

                    if (StartDateFilterPicker.SelectedDate.HasValue)
                    {
                        var selectedDate = DateOnly.FromDateTime(StartDateFilterPicker.SelectedDate.Value);
                        query = query.Where(p => p.StartDate == selectedDate);
                    }

                    query = query.OrderByDescending(p => p.StartDate);
                    ProjectsDataGrid.ItemsSource = query.ToList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка применения фильтров: {ex.Message}", "Ошибка",
                               MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void StatusFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded) ApplyFilters();
        }

        private void ManagerFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded) ApplyFilters();
        }

        private void StartDateFilterPicker_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded) ApplyFilters();
        }

        private void Button_ResetFilters_Click(object sender, RoutedEventArgs e)
        {
            StatusFilterComboBox.SelectedIndex = 0;
            ManagerFilterComboBox.SelectedIndex = 0;
            StartDateFilterPicker.SelectedDate = null;
            LoadProjects();
        }

        #endregion

        #region Добавление проекта

        private void BtnAddProject_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using (var context = new MagnetometricContext())
                {
                    var dialog = new Window
                    {
                        Title = "Добавление нового проекта",
                        Width = 550,
                        Height = 600,
                        WindowStartupLocation = WindowStartupLocation.CenterOwner,
                        Owner = this,
                        ResizeMode = ResizeMode.NoResize
                    };

                    var grid = new Grid();
                    for (int i = 0; i < 8; i++)
                        grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(45) });
                    grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(60) });
                    grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(130) });
                    grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                    grid.Margin = new Thickness(15);

                    int row = 0;

                    // Название проекта
                    var lblName = new TextBlock { Text = "Название проекта:", FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetRow(lblName, row); Grid.SetColumn(lblName, 0);
                    var txtName = new TextBox { FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetRow(txtName, row); Grid.SetColumn(txtName, 1);
                    row++;

                    // Заказчик
                    var lblClient = new TextBlock { Text = "Заказчик:", FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetRow(lblClient, row); Grid.SetColumn(lblClient, 0);
                    var txtClient = new TextBox { FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetRow(txtClient, row); Grid.SetColumn(txtClient, 1);
                    row++;

                    // Менеджер проекта
                    var lblManager = new TextBlock { Text = "Менеджер:", FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetRow(lblManager, row); Grid.SetColumn(lblManager, 0);
                    var cmbManager = new ComboBox { FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    var managers = context.Persons.Where(p => p.Role.Name == "Менеджер").ToList();
                    cmbManager.ItemsSource = managers;
                    cmbManager.DisplayMemberPath = "LastName";
                    if (managers.Any()) cmbManager.SelectedIndex = 0;
                    Grid.SetRow(cmbManager, row); Grid.SetColumn(cmbManager, 1);
                    row++;

                    // Дата начала
                    var lblStart = new TextBlock { Text = "Дата начала:", FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetRow(lblStart, row); Grid.SetColumn(lblStart, 0);
                    var dpStart = new DatePicker { FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    dpStart.SelectedDate = DateTime.Now;
                    Grid.SetRow(dpStart, row); Grid.SetColumn(dpStart, 1);
                    row++;

                    // Дата окончания
                    var lblEnd = new TextBlock { Text = "Дата окончания:", FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetRow(lblEnd, row); Grid.SetColumn(lblEnd, 0);
                    var dpEnd = new DatePicker { FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    dpEnd.SelectedDate = DateTime.Now.AddMonths(6);
                    Grid.SetRow(dpEnd, row); Grid.SetColumn(dpEnd, 1);
                    row++;

                    // Цель работ
                    var lblPurpose = new TextBlock { Text = "Цель работ:", FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetRow(lblPurpose, row); Grid.SetColumn(lblPurpose, 0);
                    var txtPurpose = new TextBox { FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetRow(txtPurpose, row); Grid.SetColumn(txtPurpose, 1);
                    row++;

                    // Статус проекта
                    var lblStatus = new TextBlock { Text = "Статус:", FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetRow(lblStatus, row); Grid.SetColumn(lblStatus, 0);
                    var cmbStatus = new ComboBox { FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    var statuses = context.ProjectStatuses.ToList();
                    cmbStatus.ItemsSource = statuses;
                    cmbStatus.DisplayMemberPath = "Name";
                    cmbStatus.SelectedIndex = 1; // "Активный" по умолчанию
                    Grid.SetRow(cmbStatus, row); Grid.SetColumn(cmbStatus, 1);
                    row++;

                    // Кнопки
                    var btnPanel = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
                    Grid.SetRow(btnPanel, row); Grid.SetColumn(btnPanel, 1);
                    var btnSave = new Button
                    {
                        Content = "Сохранить",
                        Width = 100,
                        Height = 35,
                        Background = new SolidColorBrush(Color.FromRgb(39, 174, 96)),
                        Foreground = Brushes.White,
                        Margin = new Thickness(0, 0, 10, 0)
                    };
                    var btnCancel = new Button { Content = "Отмена", Width = 100, Height = 35, Background = Brushes.LightGray };
                    btnPanel.Children.Add(btnSave);
                    btnPanel.Children.Add(btnCancel);

                    btnCancel.Click += (s, args) => dialog.Close();

                    btnSave.Click += (s, args) =>
                    {
                        // Валидация
                        if (string.IsNullOrWhiteSpace(txtName.Text))
                        {
                            MessageBox.Show("Введите название проекта!", "Ошибка",
                                           MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                        if (string.IsNullOrWhiteSpace(txtClient.Text))
                        {
                            MessageBox.Show("Введите заказчика!", "Ошибка",
                                           MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                        if (cmbManager.SelectedItem == null)
                        {
                            MessageBox.Show("Выберите менеджера проекта!", "Ошибка",
                                           MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                        if (!dpStart.SelectedDate.HasValue)
                        {
                            MessageBox.Show("Выберите дату начала!", "Ошибка",
                                           MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                        if (cmbStatus.SelectedItem == null)
                        {
                            MessageBox.Show("Выберите статус проекта!", "Ошибка",
                                           MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }

                        var newProject = new Project
                        {
                            Name = txtName.Text.Trim(),
                            Client = txtClient.Text.Trim(),
                            ContractorId = ((Person)cmbManager.SelectedItem).PersonId,
                            StartDate = DateOnly.FromDateTime(dpStart.SelectedDate.Value),
                            EndDate = dpEnd.SelectedDate.HasValue ? DateOnly.FromDateTime(dpEnd.SelectedDate.Value) : (DateOnly?)null,
                            Purpose = txtPurpose.Text.Trim(),
                            StatusId = ((ProjectStatus)cmbStatus.SelectedItem).ProjectStatusId
                        };

                        context.Projects.Add(newProject);
                        context.SaveChanges();

                        MessageBox.Show("Проект успешно добавлен!", "Успех",
                                       MessageBoxButton.OK, MessageBoxImage.Information);
                        dialog.Close();
                        LoadProjects();
                        ApplyFilters();
                    };

                    // Добавляем элементы на форму
                    grid.Children.Add(lblName);
                    grid.Children.Add(txtName);
                    grid.Children.Add(lblClient);
                    grid.Children.Add(txtClient);
                    grid.Children.Add(lblManager);
                    grid.Children.Add(cmbManager);
                    grid.Children.Add(lblStart);
                    grid.Children.Add(dpStart);
                    grid.Children.Add(lblEnd);
                    grid.Children.Add(dpEnd);
                    grid.Children.Add(lblPurpose);
                    grid.Children.Add(txtPurpose);
                    grid.Children.Add(lblStatus);
                    grid.Children.Add(cmbStatus);
                    grid.Children.Add(btnPanel);

                    dialog.Content = grid;
                    dialog.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении проекта: {ex.Message}", "Ошибка",
                               MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        #endregion

        #region Навигация

        private void Button_Main_Click(object sender, RoutedEventArgs e)
        {
            new MainWindow().Show();
            this.Close();
        }

        private void Button_Sites_Click(object sender, RoutedEventArgs e)
        {
            new SitesWindow().Show();
            this.Close();
        }

        private void Button_Profiles_Click(object sender, RoutedEventArgs e)
        {
            new ProfilesWindow().Show();
            this.Close();
        }

        private void Button_Equipment_Click(object sender, RoutedEventArgs e)
        {
            new EquipmentWindow().Show();
            this.Close();
        }

        private void Button_Directories_Click(object sender, RoutedEventArgs e)
        {
            new DirectoriesWindow().Show();
            this.Close();
        }

        private void Button_Admin_Click(object sender, RoutedEventArgs e)
        {
            new AdminWindow().Show();
            this.Close();
        }

        #endregion
    }
}