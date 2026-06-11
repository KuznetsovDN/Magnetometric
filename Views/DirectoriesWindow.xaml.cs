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

namespace Magnetometric.Views
{
    /// <summary>
    /// Логика взаимодействия для DirectoriesWindow.xaml
    /// </summary>
    public partial class DirectoriesWindow : Window
    {
        private string _currentDirectoryType;
        private string _currentDirectoryName;

        public DirectoriesWindow()
        {
            InitializeComponent();
            LoadDirectories();
            SetupAccessRights();
        }

        #region Управление доступом

        private void SetupAccessRights()
        {
            // Только администратор может редактировать справочники
            if (CurrentUser.IsAdmin)
            {
                BtnAddValue.Visibility = Visibility.Visible;
            }
        }

        #endregion

        #region Загрузка справочников

        private void LoadDirectories()
        {
            try
            {
                using (var context = new MagnetometricContext())
                {
                    var directories = new[]
                    {
                    new {
                        Name = "Роли пользователей",
                        Type = "roles",
                        Description = "Администратор, Менеджер, Оператор",
                        Count = context.PersonRoles.Count()
                    },
                    new {
                        Name = "Статусы проектов",
                        Type = "project_statuses",
                        Description = "Планируется, Активный, Приостановлен, Завершен",
                        Count = context.ProjectStatuses.Count()
                    },
                    new {
                        Name = "Типы оборудования",
                        Type = "equipment_types",
                        Description = "Протонный, Квантовый, Феррозондовый, Градиентометр",
                        Count = context.EquipmentTypes.Count()
                    },
                    new {
                        Name = "Статусы оборудования",
                        Type = "equipment_statuses",
                        Description = "Исправен, На калибровке, В ремонте, Списано",
                        Count = context.EquipmentStatuses.Count()
                    }
                };

                    DirectoriesDataGrid.ItemsSource = directories;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки справочников: {ex.Message}", "Ошибка",
                               MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        #endregion

        #region Выбор справочника

        private void DirectoriesDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DirectoriesDataGrid.SelectedItem == null) return;

            dynamic selected = DirectoriesDataGrid.SelectedItem;
            _currentDirectoryType = selected.Type;
            _currentDirectoryName = selected.Name;

            SelectedDirectoryTitle.Text = $"Справочник: {_currentDirectoryName}";
            LoadDirectoryValues(_currentDirectoryType);
        }

        private void LoadDirectoryValues(string directoryType)
        {
            try
            {
                using (var context = new MagnetometricContext())
                {
                    switch (directoryType)
                    {
                        case "roles":
                            var roles = context.PersonRoles
                                .Select(r => new { Id = r.RoleId, Name = r.Name })
                                .ToList();
                            DirectoryValuesDataGrid.ItemsSource = roles;
                            break;

                        case "project_statuses":
                            var projectStatuses = context.ProjectStatuses
                                .Select(s => new { Id = s.ProjectStatusId, Name = s.Name })
                                .ToList();
                            DirectoryValuesDataGrid.ItemsSource = projectStatuses;
                            break;

                        case "equipment_types":
                            var equipmentTypes = context.EquipmentTypes
                                .Select(t => new { Id = t.EquipmentTypeId, Name = t.Name })
                                .ToList();
                            DirectoryValuesDataGrid.ItemsSource = equipmentTypes;
                            break;

                        case "equipment_statuses":
                            var equipmentStatuses = context.EquipmentStatuses
                                .Select(s => new { Id = s.EquipmentStatusId, Name = s.Name })
                                .ToList();
                            DirectoryValuesDataGrid.ItemsSource = equipmentStatuses;
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки значений справочника: {ex.Message}", "Ошибка",
                               MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        #endregion

        #region Добавление значения в справочник

        private void BtnAddValue_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(_currentDirectoryType))
            {
                MessageBox.Show("Выберите справочник из списка!", "Предупреждение",
                               MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (var context = new MagnetometricContext())
                {
                    var dialog = new Window
                    {
                        Title = $"Добавление значения в справочник \"{_currentDirectoryName}\"",
                        Width = 450,
                        Height = 220,
                        WindowStartupLocation = WindowStartupLocation.CenterOwner,
                        Owner = this,
                        ResizeMode = ResizeMode.NoResize
                    };

                    var grid = new Grid();
                    grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(50) });
                    grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(50) });
                    grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(60) });
                    grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(100) });
                    grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                    grid.Margin = new Thickness(15);

                    // Название
                    var lblName = new TextBlock { Text = "Название:", FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetRow(lblName, 0); Grid.SetColumn(lblName, 0);
                    var txtName = new TextBox { FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetRow(txtName, 0); Grid.SetColumn(txtName, 1);

                    // Подсказка
                    var lblHint = new TextBlock { Text = "Введите новое значение справочника", FontSize = 11, Foreground = Brushes.Gray };
                    Grid.SetRow(lblHint, 1); Grid.SetColumn(lblHint, 1);

                    // Кнопки
                    var btnPanel = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
                    Grid.SetRow(btnPanel, 2); Grid.SetColumn(btnPanel, 1);
                    var btnSave = new Button
                    {
                        Content = "Сохранить",
                        Width = 100,
                        Height = 32,
                        Background = new SolidColorBrush(Color.FromRgb(39, 174, 96)),
                        Foreground = Brushes.White,
                        Margin = new Thickness(0, 0, 10, 0)
                    };
                    var btnCancel = new Button { Content = "Отмена", Width = 100, Height = 32, Background = Brushes.LightGray };
                    btnPanel.Children.Add(btnSave);
                    btnPanel.Children.Add(btnCancel);

                    btnCancel.Click += (s, args) => dialog.Close();

                    btnSave.Click += (s, args) =>
                    {
                        if (string.IsNullOrWhiteSpace(txtName.Text))
                        {
                            MessageBox.Show("Введите название значения!", "Ошибка",
                                           MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }

                        string newName = txtName.Text.Trim();
                        bool success = false;

                        switch (_currentDirectoryType)
                        {
                            case "roles":
                                if (!context.PersonRoles.Any(r => r.Name == newName))
                                {
                                    context.PersonRoles.Add(new PersonRole { Name = newName });
                                    success = true;
                                }
                                break;
                            case "project_statuses":
                                if (!context.ProjectStatuses.Any(s => s.Name == newName))
                                {
                                    context.ProjectStatuses.Add(new ProjectStatus { Name = newName });
                                    success = true;
                                }
                                break;
                            case "equipment_types":
                                if (!context.EquipmentTypes.Any(t => t.Name == newName))
                                {
                                    context.EquipmentTypes.Add(new EquipmentType { Name = newName });
                                    success = true;
                                }
                                break;
                            case "equipment_statuses":
                                if (!context.EquipmentStatuses.Any(s => s.Name == newName))
                                {
                                    context.EquipmentStatuses.Add(new EquipmentStatus { Name = newName });
                                    success = true;
                                }
                                break;
                        }

                        if (!success)
                        {
                            MessageBox.Show("Значение с таким названием уже существует!", "Ошибка",
                                           MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }

                        context.SaveChanges();
                        MessageBox.Show("Значение успешно добавлено!", "Успех",
                                       MessageBoxButton.OK, MessageBoxImage.Information);
                        dialog.Close();
                        LoadDirectoryValues(_currentDirectoryType);
                        LoadDirectories(); // Обновляем количество записей
                    };

                    grid.Children.Add(lblName);
                    grid.Children.Add(txtName);
                    grid.Children.Add(lblHint);
                    grid.Children.Add(btnPanel);

                    dialog.Content = grid;
                    dialog.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении значения: {ex.Message}", "Ошибка",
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

        private void Button_Equipment_Click(object sender, RoutedEventArgs e)
        {
            new EquipmentWindow().Show();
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