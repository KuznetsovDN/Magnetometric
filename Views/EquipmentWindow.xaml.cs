using Magnetometric.Entities;
using Magnetometric.Services;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.EntityFrameworkCore;
namespace Magnetometric.Views
{
    /// <summary>
    /// Логика взаимодействия для EquipmentWindow.xaml
    /// </summary>
    public partial class EquipmentWindow : Window
    {
        private bool _requiresCalibrationOnly = false;
        public EquipmentWindow()
        {
            InitializeComponent();
            LoadEquipment();
            LoadFilters();
            SetupAccessRights();
        }

        #region Управление доступом

        private void SetupAccessRights()
        {
            // Только администратор может добавлять оборудование
            if (CurrentUser.IsAdmin)
            {
                BtnAddEquipment.Visibility = Visibility.Visible;
            }
        }

        #endregion

        #region Загрузка данных

        private void LoadEquipment()
        {
            try
            {
                using (var context = new MagnetometricContext())
                {
                    var equipment = context.Equipments
                        .Include(e => e.EquipmentType)
                        .Include(e => e.EquipmentStatus)
                        .OrderBy(e => e.EquipmentId)
                        .ToList();

                    EquipmentDataGrid.ItemsSource = equipment;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки оборудования: {ex.Message}", "Ошибка",
                               MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadFilters()
        {
            try
            {
                using (var context = new MagnetometricContext())
                {
                    // Загрузка типов оборудования
                    var types = context.EquipmentTypes.ToList();
                    types.Insert(0, new EquipmentType { EquipmentTypeId = 0, Name = "Все типы" });
                    TypeFilterComboBox.ItemsSource = types;
                    TypeFilterComboBox.DisplayMemberPath = "Name";
                    TypeFilterComboBox.SelectedValuePath = "EquipmentTypeId";
                    TypeFilterComboBox.SelectedIndex = 0;

                    // Загрузка статусов оборудования
                    var statuses = context.EquipmentStatuses.ToList();
                    statuses.Insert(0, new EquipmentStatus { EquipmentStatusId = 0, Name = "Все статусы" });
                    StatusFilterComboBox.ItemsSource = statuses;
                    StatusFilterComboBox.DisplayMemberPath = "Name";
                    StatusFilterComboBox.SelectedValuePath = "EquipmentStatusId";
                    StatusFilterComboBox.SelectedIndex = 0;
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
                    var query = context.Equipments
                        .Include(e => e.EquipmentType)
                        .Include(e => e.EquipmentStatus)
                        .AsQueryable();

                    if (TypeFilterComboBox.SelectedItem is EquipmentType type && type.EquipmentTypeId != 0)
                    {
                        query = query.Where(e => e.EquipmentTypeId == type.EquipmentTypeId);
                    }

                    if (StatusFilterComboBox.SelectedItem is EquipmentStatus status && status.EquipmentStatusId != 0)
                    {
                        query = query.Where(e => e.EquipmentStatusId == status.EquipmentStatusId);
                    }

                    if (_requiresCalibrationOnly)
                    {
                        var threshold = DateOnly.FromDateTime(DateTime.Now.AddDays(-180));
                        query = query.Where(e => e.LastCalibration < threshold || e.LastCalibration == null);
                    }

                    query = query.OrderBy(e => e.EquipmentId);
                    EquipmentDataGrid.ItemsSource = query.ToList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка применения фильтров: {ex.Message}", "Ошибка",
                               MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Filter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded) ApplyFilters();
        }

        private void CalibrationFilter_Changed(object sender, RoutedEventArgs e)
        {
            _requiresCalibrationOnly = RequiresCalibrationCheckBox.IsChecked == true;
            if (IsLoaded) ApplyFilters();
        }

        private void Button_ResetFilters_Click(object sender, RoutedEventArgs e)
        {
            TypeFilterComboBox.SelectedIndex = 0;
            StatusFilterComboBox.SelectedIndex = 0;
            RequiresCalibrationCheckBox.IsChecked = false;
            LoadEquipment();
        }

        #endregion

        #region Добавление оборудования

        private void BtnAddEquipment_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using (var context = new MagnetometricContext())
                {
                    var dialog = new Window
                    {
                        Title = "Добавление нового оборудования",
                        Width = 550,
                        Height = 550,
                        WindowStartupLocation = WindowStartupLocation.CenterOwner,
                        Owner = this,
                        ResizeMode = ResizeMode.NoResize
                    };

                    var grid = new Grid();
                    for (int i = 0; i < 7; i++)
                        grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(45) });
                    grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(60) });
                    grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(140) });
                    grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                    grid.Margin = new Thickness(15);

                    int row = 0;

                    // Название оборудования
                    var lblName = new TextBlock { Text = "Название:", FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetRow(lblName, row); Grid.SetColumn(lblName, 0);
                    var txtName = new TextBox { FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetRow(txtName, row); Grid.SetColumn(txtName, 1);
                    row++;

                    // Серийный номер
                    var lblSerial = new TextBlock { Text = "Серийный номер:", FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetRow(lblSerial, row); Grid.SetColumn(lblSerial, 0);
                    var txtSerial = new TextBox { FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetRow(txtSerial, row); Grid.SetColumn(txtSerial, 1);
                    row++;

                    // Тип оборудования
                    var lblType = new TextBlock { Text = "Тип оборудования:", FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetRow(lblType, row); Grid.SetColumn(lblType, 0);
                    var cmbType = new ComboBox { FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    var types = context.EquipmentTypes.ToList();
                    cmbType.ItemsSource = types;
                    cmbType.DisplayMemberPath = "Name";
                    cmbType.SelectedIndex = 0;
                    Grid.SetRow(cmbType, row); Grid.SetColumn(cmbType, 1);
                    row++;

                    // Статус
                    var lblStatus = new TextBlock { Text = "Статус:", FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetRow(lblStatus, row); Grid.SetColumn(lblStatus, 0);
                    var cmbStatus = new ComboBox { FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    var statuses = context.EquipmentStatuses.ToList();
                    cmbStatus.ItemsSource = statuses;
                    cmbStatus.DisplayMemberPath = "Name";
                    cmbStatus.SelectedIndex = 0; // "Исправен"
                    Grid.SetRow(cmbStatus, row); Grid.SetColumn(cmbStatus, 1);
                    row++;

                    // Чувствительность
                    var lblSensitivity = new TextBlock { Text = "Чувствительность (нТл):", FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetRow(lblSensitivity, row); Grid.SetColumn(lblSensitivity, 0);
                    var txtSensitivity = new TextBox { FontSize = 14, VerticalAlignment = VerticalAlignment.Center, Text = "0.01" };
                    Grid.SetRow(txtSensitivity, row); Grid.SetColumn(txtSensitivity, 1);
                    row++;

                    // Дата калибровки
                    var lblCalibration = new TextBlock { Text = "Дата калибровки:", FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetRow(lblCalibration, row); Grid.SetColumn(lblCalibration, 0);
                    var dpCalibration = new DatePicker { FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    dpCalibration.SelectedDate = DateTime.Now;
                    Grid.SetRow(dpCalibration, row); Grid.SetColumn(dpCalibration, 1);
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
                            MessageBox.Show("Введите название оборудования!", "Ошибка",
                                           MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                        if (cmbType.SelectedItem == null)
                        {
                            MessageBox.Show("Выберите тип оборудования!", "Ошибка",
                                           MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                        if (cmbStatus.SelectedItem == null)
                        {
                            MessageBox.Show("Выберите статус оборудования!", "Ошибка",
                                           MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                        if (!decimal.TryParse(txtSensitivity.Text, out decimal sensitivity))
                        {
                            MessageBox.Show("Введите корректную чувствительность!", "Ошибка",
                                           MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }

                        var newEquipment = new Equipment
                        {
                            Name = txtName.Text.Trim(),
                            SerialNumber = txtSerial.Text.Trim(),
                            EquipmentTypeId = ((EquipmentType)cmbType.SelectedItem).EquipmentTypeId,
                            EquipmentStatusId = ((EquipmentStatus)cmbStatus.SelectedItem).EquipmentStatusId,
                            SensitivityNT = sensitivity,
                            LastCalibration = dpCalibration.SelectedDate.HasValue ?
                                DateOnly.FromDateTime(dpCalibration.SelectedDate.Value) :
                                DateOnly.FromDateTime(DateTime.Now),
                            CreatedAt = DateTime.Now
                        };

                        context.Equipments.Add(newEquipment);
                        context.SaveChanges();

                        MessageBox.Show("Оборудование успешно добавлено!", "Успех",
                                       MessageBoxButton.OK, MessageBoxImage.Information);
                        dialog.Close();
                        LoadEquipment();
                        ApplyFilters();
                    };

                    // Добавляем элементы на форму
                    grid.Children.Add(lblName);
                    grid.Children.Add(txtName);
                    grid.Children.Add(lblSerial);
                    grid.Children.Add(txtSerial);
                    grid.Children.Add(lblType);
                    grid.Children.Add(cmbType);
                    grid.Children.Add(lblStatus);
                    grid.Children.Add(cmbStatus);
                    grid.Children.Add(lblSensitivity);
                    grid.Children.Add(txtSensitivity);
                    grid.Children.Add(lblCalibration);
                    grid.Children.Add(dpCalibration);
                    grid.Children.Add(btnPanel);

                    dialog.Content = grid;
                    dialog.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении оборудования: {ex.Message}", "Ошибка",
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

        private void Button_Profiles_Click(object sender, RoutedEventArgs e)
        {
            new ProfilesWindow().Show();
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