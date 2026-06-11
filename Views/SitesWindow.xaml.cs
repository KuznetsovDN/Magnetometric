using Magnetometric.Entities;
using Magnetometric.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Magnetometric.Views
{
    /// <summary>
    /// Логика взаимодействия для SitesWindow.xaml
    /// </summary>
    public partial class SitesWindow : Window
    {
          public SitesWindow()
        {
            InitializeComponent();
            LoadSites();
            LoadFilters();
            SetupAccessRights();
        }

        #region Управление доступом

        private void SetupAccessRights()
        {
            // Только администратор и менеджер могут добавлять площади
            if (CurrentUser.IsAdmin || CurrentUser.IsManager)
            {
                BtnAddSite.Visibility = Visibility.Visible;
            }
        }

        #endregion

        #region Загрузка данных

        private void LoadSites()
        {
            try
            {
                using (var context = new MagnetometricContext())
                {
                    var sites = context.Sites
                        .Include(s => s.Project)
                        .OrderBy(s => s.SiteId)
                        .ToList();

                    SitesDataGrid.ItemsSource = sites;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки площадей: {ex.Message}", "Ошибка",
                               MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadFilters()
        {
            try
            {
                using (var context = new MagnetometricContext())
                {
                    // Загрузка проектов для фильтра
                    var projects = context.Projects.ToList();
                    projects.Insert(0, new Project { ProjectId = 0, Name = "Все проекты" });
                    ProjectFilterComboBox.ItemsSource = projects;
                    ProjectFilterComboBox.DisplayMemberPath = "Name";
                    ProjectFilterComboBox.SelectedValuePath = "ProjectId";
                    ProjectFilterComboBox.SelectedIndex = 0;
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
                    var query = context.Sites
                        .Include(s => s.Project)
                        .AsQueryable();

                    if (ProjectFilterComboBox.SelectedItem is Project selectedProject && selectedProject.ProjectId != 0)
                    {
                        query = query.Where(s => s.ProjectId == selectedProject.ProjectId);
                    }

                    // Фильтр по площади
                    if (double.TryParse(MinAreaTextBox.Text, out double minArea))
                    {
                        query = query.Where(s => s.AreaKm2 >= (decimal)minArea);
                    }
                    if (double.TryParse(MaxAreaTextBox.Text, out double maxArea))
                    {
                        query = query.Where(s => s.AreaKm2 <= (decimal)maxArea);
                    }

                    query = query.OrderBy(s => s.SiteId);
                    SitesDataGrid.ItemsSource = query.ToList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка применения фильтров: {ex.Message}", "Ошибка",
                               MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProjectFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded) ApplyFilters();
        }

        private void MinAreaTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (IsLoaded) ApplyFilters();
        }

        private void MaxAreaTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (IsLoaded) ApplyFilters();
        }

        private void Button_ResetFilters_Click(object sender, RoutedEventArgs e)
        {
            ProjectFilterComboBox.SelectedIndex = 0;
            MinAreaTextBox.Text = "";
            MaxAreaTextBox.Text = "";
            LoadSites();
        }

        #endregion

        #region Выбор площади

        private void SitesDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (SitesDataGrid.SelectedItem is Site selectedSite)
            {
                // Можно добавить дополнительную информацию при выборе площади
                // Например, показать количество профилей на этой площади
                using (var context = new MagnetometricContext())
                {
                    int profilesCount = context.Profiles.Count(p => p.SiteId == selectedSite.SiteId);
                    this.Title = $"Управление площадями работ - {selectedSite.Name} (профилей: {profilesCount})";
                }
            }
            else
            {
                this.Title = "Управление площадями работ";
            }
        }

        #endregion

        #region Добавление площади

        private void BtnAddSite_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using (var context = new MagnetometricContext())
                {
                    var dialog = new Window
                    {
                        Title = "Добавление новой площади работ",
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

                    // Название площади
                    var lblName = new TextBlock { Text = "Название площади:", FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetRow(lblName, row); Grid.SetColumn(lblName, 0);
                    var txtName = new TextBox { FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetRow(txtName, row); Grid.SetColumn(txtName, 1);
                    row++;

                    // Описание
                    var lblDesc = new TextBlock { Text = "Описание:", FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetRow(lblDesc, row); Grid.SetColumn(lblDesc, 0);
                    var txtDesc = new TextBox { FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetRow(txtDesc, row); Grid.SetColumn(txtDesc, 1);
                    row++;

                    // Проект
                    var lblProject = new TextBlock { Text = "Проект:", FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetRow(lblProject, row); Grid.SetColumn(lblProject, 0);
                    var cmbProject = new ComboBox { FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    var projects = context.Projects.ToList();
                    cmbProject.ItemsSource = projects;
                    cmbProject.DisplayMemberPath = "Name";
                    if (projects.Any()) cmbProject.SelectedIndex = 0;
                    Grid.SetRow(cmbProject, row); Grid.SetColumn(cmbProject, 1);
                    row++;

                    // Широта
                    var lblLat = new TextBlock { Text = "Широта:", FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetRow(lblLat, row); Grid.SetColumn(lblLat, 0);
                    var txtLat = new TextBox { FontSize = 14, VerticalAlignment = VerticalAlignment.Center, Text = "55.0" };
                    Grid.SetRow(txtLat, row); Grid.SetColumn(txtLat, 1);
                    row++;

                    // Долгота
                    var lblLon = new TextBlock { Text = "Долгота:", FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetRow(lblLon, row); Grid.SetColumn(lblLon, 0);
                    var txtLon = new TextBox { FontSize = 14, VerticalAlignment = VerticalAlignment.Center, Text = "37.0" };
                    Grid.SetRow(txtLon, row); Grid.SetColumn(txtLon, 1);
                    row++;

                    // Площадь в км²
                    var lblArea = new TextBlock { Text = "Площадь (км²):", FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetRow(lblArea, row); Grid.SetColumn(lblArea, 0);
                    var txtArea = new TextBox { FontSize = 14, VerticalAlignment = VerticalAlignment.Center, Text = "10.0" };
                    Grid.SetRow(txtArea, row); Grid.SetColumn(txtArea, 1);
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
                            MessageBox.Show("Введите название площади!", "Ошибка",
                                           MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                        if (cmbProject.SelectedItem == null)
                        {
                            MessageBox.Show("Выберите проект!", "Ошибка",
                                           MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                        if (!decimal.TryParse(txtLat.Text, out decimal lat))
                        {
                            MessageBox.Show("Введите корректную широту!", "Ошибка",
                                           MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                        if (!decimal.TryParse(txtLon.Text, out decimal lon))
                        {
                            MessageBox.Show("Введите корректную долготу!", "Ошибка",
                                           MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                        if (!decimal.TryParse(txtArea.Text, out decimal area))
                        {
                            MessageBox.Show("Введите корректную площадь!", "Ошибка",
                                           MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }

                        var newSite = new Site
                        {
                            Name = txtName.Text.Trim(),
                            Description = txtDesc.Text.Trim(),
                            ProjectId = ((Project)cmbProject.SelectedItem).ProjectId,
                            Latitude = lat,
                            Longitude = lon,
                            AreaKm2 = area
                        };

                        context.Sites.Add(newSite);
                        context.SaveChanges();

                        MessageBox.Show("Площадь успешно добавлена!", "Успех",
                                       MessageBoxButton.OK, MessageBoxImage.Information);
                        dialog.Close();
                        LoadSites();
                        ApplyFilters();
                    };

                    // Добавляем элементы на форму
                    grid.Children.Add(lblName);
                    grid.Children.Add(txtName);
                    grid.Children.Add(lblDesc);
                    grid.Children.Add(txtDesc);
                    grid.Children.Add(lblProject);
                    grid.Children.Add(cmbProject);
                    grid.Children.Add(lblLat);
                    grid.Children.Add(txtLat);
                    grid.Children.Add(lblLon);
                    grid.Children.Add(txtLon);
                    grid.Children.Add(lblArea);
                    grid.Children.Add(txtArea);
                    grid.Children.Add(btnPanel);

                    dialog.Content = grid;
                    dialog.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении площади: {ex.Message}", "Ошибка",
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

        private void Button_Projects_Click(object sender, RoutedEventArgs e)
        {
            new ProjectsWindow().Show();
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