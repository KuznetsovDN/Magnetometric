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
    /// Логика взаимодействия для AdminWindow.xaml
    /// </summary>
    public partial class AdminWindow : Window
    {
        public AdminWindow()
        {
            InitializeComponent();
            LoadUsers();
            LoadFilters();

            // Проверка прав доступа
            if (!CurrentUser.IsAdmin)
            {
                BtnAddUser.Visibility = Visibility.Collapsed;
                MessageBox.Show("Доступ запрещен! Только для администратора.",
                               "Ограничение доступа", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        #region Загрузка данных

        private void LoadUsers()
        {
            try
            {
                using (var context = new MagnetometricContext())
                {
                    var users = context.Persons
                        .Include(p => p.Role)
                        .OrderBy(p => p.PersonId)
                        .ToList();

                    UsersDataGrid.ItemsSource = users;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки пользователей: {ex.Message}", "Ошибка",
                               MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadFilters()
        {
            try
            {
                using (var context = new MagnetometricContext())
                {
                    // Загрузка ролей для фильтра
                    var roles = context.PersonRoles.ToList();
                    roles.Insert(0, new PersonRole { RoleId = 0, Name = "Все роли" });
                    RoleFilterComboBox.ItemsSource = roles;
                    RoleFilterComboBox.DisplayMemberPath = "Name";
                    RoleFilterComboBox.SelectedIndex = 0;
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
                    var query = context.Persons
                        .Include(p => p.Role)
                        .AsQueryable();

                    // Фильтр по роли
                    if (RoleFilterComboBox.SelectedItem is PersonRole role && role.RoleId != 0)
                    {
                        query = query.Where(p => p.RoleId == role.RoleId);
                    }

                    // Фильтр по дате регистрации
                    if (DateFilterPicker.SelectedDate.HasValue)
                    {
                        var selectedDate = DateFilterPicker.SelectedDate.Value;
                        var nextDay = selectedDate.AddDays(1);
                        query = query.Where(p => p.CreatedAt >= selectedDate && p.CreatedAt < nextDay);
                    }

                    // Поиск по фамилии
                    if (!string.IsNullOrWhiteSpace(SearchTextBox.Text))
                    {
                        string searchTerm = SearchTextBox.Text.Trim();
                        query = query.Where(p => p.LastName.Contains(searchTerm) ||
                                                p.FirstName.Contains(searchTerm) ||
                                                p.Login.Contains(searchTerm));
                    }

                    query = query.OrderBy(p => p.PersonId);
                    UsersDataGrid.ItemsSource = query.ToList();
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

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (IsLoaded) ApplyFilters();
        }

        private void Button_ResetFilters_Click(object sender, RoutedEventArgs e)
        {
            RoleFilterComboBox.SelectedIndex = 0;
            DateFilterPicker.SelectedDate = null;
            SearchTextBox.Text = "";
            LoadUsers();
        }

        #endregion

        #region Добавление пользователя

        private void BtnAddUser_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using (var context = new MagnetometricContext())
                {
                    var dialog = new Window
                    {
                        Title = "Добавление нового пользователя",
                        Width = 550,
                        Height = 580,
                        WindowStartupLocation = WindowStartupLocation.CenterOwner,
                        Owner = this,
                        ResizeMode = ResizeMode.NoResize
                    };

                    var grid = new Grid();
                    for (int i = 0; i < 8; i++)
                        grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(45) });
                    grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(60) });
                    grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(120) });
                    grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                    grid.Margin = new Thickness(15);

                    int row = 0;

                    // Фамилия
                    var lblLastName = new TextBlock { Text = "Фамилия:", FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetRow(lblLastName, row); Grid.SetColumn(lblLastName, 0);
                    var txtLastName = new TextBox { FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetRow(txtLastName, row); Grid.SetColumn(txtLastName, 1);
                    row++;

                    // Имя
                    var lblFirstName = new TextBlock { Text = "Имя:", FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetRow(lblFirstName, row); Grid.SetColumn(lblFirstName, 0);
                    var txtFirstName = new TextBox { FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetRow(txtFirstName, row); Grid.SetColumn(txtFirstName, 1);
                    row++;

                    // Отчество
                    var lblMiddleName = new TextBlock { Text = "Отчество:", FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetRow(lblMiddleName, row); Grid.SetColumn(lblMiddleName, 0);
                    var txtMiddleName = new TextBox { FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetRow(txtMiddleName, row); Grid.SetColumn(txtMiddleName, 1);
                    row++;

                    // Логин
                    var lblLogin = new TextBlock { Text = "Логин:", FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetRow(lblLogin, row); Grid.SetColumn(lblLogin, 0);
                    var txtLogin = new TextBox { FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetRow(txtLogin, row); Grid.SetColumn(txtLogin, 1);
                    row++;

                    // Пароль
                    var lblPassword = new TextBlock { Text = "Пароль:", FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetRow(lblPassword, row); Grid.SetColumn(lblPassword, 0);
                    var txtPassword = new TextBox { FontSize = 14, VerticalAlignment = VerticalAlignment.Center, Text = "password123" };
                    Grid.SetRow(txtPassword, row); Grid.SetColumn(txtPassword, 1);
                    row++;

                    // Роль
                    var lblRole = new TextBlock { Text = "Роль:", FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    Grid.SetRow(lblRole, row); Grid.SetColumn(lblRole, 0);
                    var cmbRole = new ComboBox { FontSize = 14, VerticalAlignment = VerticalAlignment.Center };
                    var roles = context.PersonRoles.ToList();
                    cmbRole.ItemsSource = roles;
                    cmbRole.DisplayMemberPath = "Name";
                    cmbRole.SelectedIndex = 2; // "Оператор" по умолчанию
                    Grid.SetRow(cmbRole, row); Grid.SetColumn(cmbRole, 1);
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
                        if (string.IsNullOrWhiteSpace(txtLastName.Text))
                        {
                            MessageBox.Show("Введите фамилию!", "Ошибка",
                                           MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                        if (string.IsNullOrWhiteSpace(txtFirstName.Text))
                        {
                            MessageBox.Show("Введите имя!", "Ошибка",
                                           MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                        if (string.IsNullOrWhiteSpace(txtLogin.Text))
                        {
                            MessageBox.Show("Введите логин!", "Ошибка",
                                           MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                        if (string.IsNullOrWhiteSpace(txtPassword.Text))
                        {
                            MessageBox.Show("Введите пароль!", "Ошибка",
                                           MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                        if (cmbRole.SelectedItem == null)
                        {
                            MessageBox.Show("Выберите роль!", "Ошибка",
                                           MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }

                        // Проверка уникальности логина
                        if (context.Persons.Any(p => p.Login == txtLogin.Text.Trim()))
                        {
                            MessageBox.Show("Пользователь с таким логином уже существует!", "Ошибка",
                                           MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }

                        var newUser = new Person
                        {
                            LastName = txtLastName.Text.Trim(),
                            FirstName = txtFirstName.Text.Trim(),
                            MiddleName = txtMiddleName.Text.Trim(),
                            Login = txtLogin.Text.Trim(),
                            Password = txtPassword.Text.Trim(),
                            RoleId = ((PersonRole)cmbRole.SelectedItem).RoleId,
                            CreatedAt = DateTime.Now
                        };

                        context.Persons.Add(newUser);
                        context.SaveChanges();

                        MessageBox.Show("Пользователь успешно добавлен!", "Успех",
                                       MessageBoxButton.OK, MessageBoxImage.Information);
                        dialog.Close();
                        LoadUsers();
                        ApplyFilters();
                    };

                    // Добавляем элементы на форму
                    grid.Children.Add(lblLastName);
                    grid.Children.Add(txtLastName);
                    grid.Children.Add(lblFirstName);
                    grid.Children.Add(txtFirstName);
                    grid.Children.Add(lblMiddleName);
                    grid.Children.Add(txtMiddleName);
                    grid.Children.Add(lblLogin);
                    grid.Children.Add(txtLogin);
                    grid.Children.Add(lblPassword);
                    grid.Children.Add(txtPassword);
                    grid.Children.Add(lblRole);
                    grid.Children.Add(cmbRole);
                    grid.Children.Add(btnPanel);

                    dialog.Content = grid;
                    dialog.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении пользователя: {ex.Message}", "Ошибка",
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

        private void Button_Directories_Click(object sender, RoutedEventArgs e)
        {
            new DirectoriesWindow().Show();
            this.Close();
        }

        #endregion
    }
}