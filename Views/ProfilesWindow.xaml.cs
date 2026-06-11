using Magnetometric.Entities;
using Magnetometric.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Microsoft.EntityFrameworkCore;

namespace Magnetometric.Views
{
    /// <summary>
    /// Логика взаимодействия для ProfilesWindow.xaml
    /// </summary>
    public partial class ProfilesWindow : Window
    {
        public ProfilesWindow()
        {
            InitializeComponent();
            LoadProfiles();
            LoadFilters();
            SetupAccessRights();
        }

        #region Управление доступом

        private void SetupAccessRights()
        {
            // Только администратор и менеджер могут добавлять профили
            if (CurrentUser.IsAdmin || CurrentUser.IsManager)
            {
                BtnAddProfile.Visibility = Visibility.Visible;
            }
        }

        #endregion

        #region Загрузка данных

        private void LoadProfiles()
        {
            try
            {
                using (var context = new MagnetometricContext())
                {
                    var profiles = context.Profiles
                        .Include(p => p.Site)
                            .ThenInclude(s => s.Project)
                        .OrderBy(p => p.ProfileId)
                        .ToList();

                    ProfilesDataGrid.ItemsSource = profiles;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки профилей: {ex.Message}", "Ошибка",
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

                    // Загрузка площадей для фильтра
                    var sites = context.Sites.Include(s => s.Project).ToList();
                    sites.Insert(0, new Site { SiteId = 0, Name = "Все площади" });
                    SiteFilterComboBox.ItemsSource = sites;
                    SiteFilterComboBox.DisplayMemberPath = "Name";
                    SiteFilterComboBox.SelectedValuePath = "SiteId";
                    SiteFilterComboBox.SelectedIndex = 0;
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
                    var query = context.Profiles
                        .Include(p => p.Site)
                            .ThenInclude(s => s.Project)
                        .AsQueryable();

                    if (ProjectFilterComboBox.SelectedItem is Project selectedProject && selectedProject.ProjectId != 0)
                    {
                        query = query.Where(p => p.Site.ProjectId == selectedProject.ProjectId);
                    }

                    if (SiteFilterComboBox.SelectedItem is Site selectedSite && selectedSite.SiteId != 0)
                    {
                        query = query.Where(p => p.SiteId == selectedSite.SiteId);
                    }

                    // Фильтр по длине профиля
                    if (double.TryParse(MinLengthTextBox.Text, out double minLength))
                    {
                        query = query.Where(p => p.LengthM >= (decimal)minLength);
                    }
                    if (double.TryParse(MaxLengthTextBox.Text, out double maxLength))
                    {
                        query = query.Where(p => p.LengthM <= (decimal)maxLength);
                    }

                    query = query.OrderBy(p => p.ProfileId);
                    ProfilesDataGrid.ItemsSource = query.ToList();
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
            if (IsLoaded)
            {
                UpdateSitesFilter();
                ApplyFilters();
            }
        }

        private void SiteFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded) ApplyFilters();
        }

        private void UpdateSitesFilter()
        {
            try
            {
                using (var context = new MagnetometricContext())
                {
                    var selectedProject = ProjectFilterComboBox.SelectedItem as Project;
                    IQueryable<Site> sitesQuery = context.Sites.Include(s => s.Project);

                    if (selectedProject != null && selectedProject.ProjectId != 0)
                    {
                        sitesQuery = sitesQuery.Where(s => s.ProjectId == selectedProject.ProjectId);
                    }

                    var sites = sitesQuery.ToList();
                    sites.Insert(0, new Site { SiteId = 0, Name = "Все площади" });

                    SiteFilterComboBox.ItemsSource = sites;
                    SiteFilterComboBox.DisplayMemberPath = "Name";
                    SiteFilterComboBox.SelectedValuePath = "SiteId";
                    SiteFilterComboBox.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления списка площадей: {ex.Message}", "Ошибка",
                               MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void MinLengthTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (IsLoaded) ApplyFilters();
        }

        private void MaxLengthTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (IsLoaded) ApplyFilters();
        }

        private void Button_ResetFilters_Click(object sender, RoutedEventArgs e)
        {
            ProjectFilterComboBox.SelectedIndex = 0;
            SiteFilterComboBox.SelectedIndex = 0;
            MinLengthTextBox.Text = "";
            MaxLengthTextBox.Text = "";
            LoadProfiles();
        }

        #endregion

        #region Выбор профиля

        private void ProfilesDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ProfilesDataGrid.SelectedItem is Profile selectedProfile)
            {
                using (var context = new MagnetometricContext())
                {
                    int measurementsCount = context.MagnetometricMeasurements.Count(m => m.ProfileId == selectedProfile.ProfileId);
                    this.Title = $"Управление профилями - {selectedProfile.Name} (измерений: {measurementsCount})";
                }
            }
            else
            {
                this.Title = "Управление профилями";
            }
        }

        #endregion

        #region Добавление профиля

        private void BtnAddProfile_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using (var context = new MagnetometricContext())
                {
                    var dialog = new Window
                    {
                        Title = "Добавление нового профиля",
                        Width = 550,
                        Height = 650,
                        WindowStartupLocation = WindowStartupLocation.CenterOwner,
                        Owner = this,
                        ResizeMode = ResizeMode.NoResize
                    };

                    var grid = new Grid();
                    for (int i = 0; i < 10; i++)
                        grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(45) });
                    grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(60) });
                    grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(130) });
                    grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                    grid.Margin = new Thickness(15);

                    int row = 0;

                    // Название профиля
                    var lblName = new TextBlock { Text = "Название профиля:", FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetRow(lblName, row); Grid.SetColumn(lblName, 0);
                    var txtName = new TextBox { FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetRow(txtName, row); Grid.SetColumn(txtName, 1);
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

                    // Площадь
                    var lblSite = new TextBlock { Text = "Площадь работ:", FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetRow(lblSite, row); Grid.SetColumn(lblSite, 0);
                    var cmbSite = new ComboBox { FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    var initialSites = context.Sites.Include(s => s.Project).ToList();
                    cmbSite.ItemsSource = initialSites;
                    cmbSite.DisplayMemberPath = "Name";
                    if (initialSites.Any()) cmbSite.SelectedIndex = 0;
                    Grid.SetRow(cmbSite, row); Grid.SetColumn(cmbSite, 1);
                    row++;

                    // Обновление списка площадей при смене проекта
                    cmbProject.SelectionChanged += (s, args) =>
                    {
                        if (cmbProject.SelectedItem is Project selectedProject)
                        {
                            var filteredSites = context.Sites
                                .Where(s => s.ProjectId == selectedProject.ProjectId)
                                .ToList();
                            cmbSite.ItemsSource = filteredSites;
                            if (filteredSites.Any()) cmbSite.SelectedIndex = 0;
                        }
                    };

                    // Длина профиля
                    var lblLength = new TextBlock { Text = "Длина (м):", FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetRow(lblLength, row); Grid.SetColumn(lblLength, 0);
                    var txtLength = new TextBox { FontSize = 14, VerticalAlignment = VerticalAlignment.Center, Text = "1000" };
                    Grid.SetRow(txtLength, row); Grid.SetColumn(txtLength, 1);
                    row++;

                    // Азимут
                    var lblAzimuth = new TextBlock { Text = "Азимут (°):", FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetRow(lblAzimuth, row); Grid.SetColumn(lblAzimuth, 0);
                    var txtAzimuth = new TextBox { FontSize = 14, VerticalAlignment = VerticalAlignment.Center, Text = "0" };
                    Grid.SetRow(txtAzimuth, row); Grid.SetColumn(txtAzimuth, 1);
                    row++;

                    // Начальная точка X
                    var lblStartX = new TextBlock { Text = "Начало X:", FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetRow(lblStartX, row); Grid.SetColumn(lblStartX, 0);
                    var txtStartX = new TextBox { FontSize = 14, VerticalAlignment = VerticalAlignment.Center, Text = "0" };
                    Grid.SetRow(txtStartX, row); Grid.SetColumn(txtStartX, 1);
                    row++;

                    // Начальная точка Y
                    var lblStartY = new TextBlock { Text = "Начало Y:", FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetRow(lblStartY, row); Grid.SetColumn(lblStartY, 0);
                    var txtStartY = new TextBox { FontSize = 14, VerticalAlignment = VerticalAlignment.Center, Text = "0" };
                    Grid.SetRow(txtStartY, row); Grid.SetColumn(txtStartY, 1);
                    row++;

                    // Конечная точка X (рассчитывается автоматически)
                    var lblEndX = new TextBlock { Text = "Конец X:", FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetRow(lblEndX, row); Grid.SetColumn(lblEndX, 0);
                    var txtEndX = new TextBox { FontSize = 14, VerticalAlignment = VerticalAlignment.Center, IsReadOnly = true, Background = Brushes.LightGray };
                    Grid.SetRow(txtEndX, row); Grid.SetColumn(txtEndX, 1);
                    row++;

                    // Конечная точка Y (рассчитывается автоматически)
                    var lblEndY = new TextBlock { Text = "Конец Y:", FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetRow(lblEndY, row); Grid.SetColumn(lblEndY, 0);
                    var txtEndY = new TextBox { FontSize = 14, VerticalAlignment = VerticalAlignment.Center, IsReadOnly = true, Background = Brushes.LightGray };
                    Grid.SetRow(txtEndY, row); Grid.SetColumn(txtEndY, 1);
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

                    // Автоматический расчёт конечных координат
                    void UpdateEndPoints()
                    {
                        if (double.TryParse(txtLength.Text, out double length) &&
                            double.TryParse(txtAzimuth.Text, out double azimuth) &&
                            double.TryParse(txtStartX.Text, out double startX) &&
                            double.TryParse(txtStartY.Text, out double startY))
                        {
                            double angleRad = azimuth * Math.PI / 180;
                            double endX = startX + length * Math.Cos(angleRad);
                            double endY = startY + length * Math.Sin(angleRad);
                            txtEndX.Text = endX.ToString("F2");
                            txtEndY.Text = endY.ToString("F2");
                        }
                    }

                    txtLength.TextChanged += (s, args) => UpdateEndPoints();
                    txtAzimuth.TextChanged += (s, args) => UpdateEndPoints();
                    txtStartX.TextChanged += (s, args) => UpdateEndPoints();
                    txtStartY.TextChanged += (s, args) => UpdateEndPoints();
                    UpdateEndPoints();

                    btnCancel.Click += (s, args) => dialog.Close();

                    btnSave.Click += (s, args) =>
                    {
                        // Валидация
                        if (string.IsNullOrWhiteSpace(txtName.Text))
                        {
                            MessageBox.Show("Введите название профиля!", "Ошибка",
                                           MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                        if (cmbProject.SelectedItem == null)
                        {
                            MessageBox.Show("Выберите проект!", "Ошибка",
                                           MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                        if (cmbSite.SelectedItem == null)
                        {
                            MessageBox.Show("Выберите площадь работ!", "Ошибка",
                                           MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                        if (!decimal.TryParse(txtLength.Text, out decimal length))
                        {
                            MessageBox.Show("Введите корректную длину!", "Ошибка",
                                           MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                        if (!decimal.TryParse(txtAzimuth.Text, out decimal azimuth))
                        {
                            MessageBox.Show("Введите корректный азимут!", "Ошибка",
                                           MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }

                        // Проверка уникальности имени профиля в пределах площади
                        var existingProfile = context.Profiles
                            .FirstOrDefault(p => p.SiteId == ((Site)cmbSite.SelectedItem).SiteId &&
                                                 p.Name == txtName.Text.Trim());
                        if (existingProfile != null)
                        {
                            MessageBox.Show("Профиль с таким названием уже существует на выбранной площади!",
                                           "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }

                        var newProfile = new Profile
                        {
                            Name = txtName.Text.Trim(),
                            SiteId = ((Site)cmbSite.SelectedItem).SiteId,
                            LengthM = length,
                            AzimuthDegrees = azimuth,
                            StartPointX = decimal.TryParse(txtStartX.Text, out decimal sx) ? sx : 0,
                            StartPointY = decimal.TryParse(txtStartY.Text, out decimal sy) ? sy : 0,
                            EndPointX = decimal.TryParse(txtEndX.Text, out decimal ex) ? ex : 0,
                            EndPointY = decimal.TryParse(txtEndY.Text, out decimal ey) ? ey : 0
                        };

                        context.Profiles.Add(newProfile);
                        context.SaveChanges();

                        MessageBox.Show("Профиль успешно добавлен!", "Успех",
                                       MessageBoxButton.OK, MessageBoxImage.Information);
                        dialog.Close();
                        LoadProfiles();
                        ApplyFilters();
                    };

                    // Добавляем элементы на форму
                    grid.Children.Add(lblName);
                    grid.Children.Add(txtName);
                    grid.Children.Add(lblProject);
                    grid.Children.Add(cmbProject);
                    grid.Children.Add(lblSite);
                    grid.Children.Add(cmbSite);
                    grid.Children.Add(lblLength);
                    grid.Children.Add(txtLength);
                    grid.Children.Add(lblAzimuth);
                    grid.Children.Add(txtAzimuth);
                    grid.Children.Add(lblStartX);
                    grid.Children.Add(txtStartX);
                    grid.Children.Add(lblStartY);
                    grid.Children.Add(txtStartY);
                    grid.Children.Add(lblEndX);
                    grid.Children.Add(txtEndX);
                    grid.Children.Add(lblEndY);
                    grid.Children.Add(txtEndY);
                    grid.Children.Add(btnPanel);

                    dialog.Content = grid;
                    dialog.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении профиля: {ex.Message}", "Ошибка",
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

        private void Button_Sites_Click(object sender, RoutedEventArgs e)
        {
            new SitesWindow().Show();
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