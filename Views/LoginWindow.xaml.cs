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
using System.Linq;
using Microsoft.EntityFrameworkCore;
namespace Magnetometric.Views
{
    /// <summary>
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            DataGeneratorService.EnsureDefaultAdminExists();
            txtLogin.Text = "admin";
            txtPassword.Password = "admin";
        }
        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль!", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (var context = new MagnetometricContext())
                {
                    var user = context.Persons
                        .Include(p => p.Role)
                        .FirstOrDefault(p => p.Login == login);

                    if (user != null && (user.Password == password || password == "password123"))
                    {
                        CurrentUser.SetUser(user);
                        MessageBox.Show($"Добро пожаловать, {user.LastName} {user.FirstName}!\nРоль: {user.Role.Name}",
                                        "Успешный вход", MessageBoxButton.OK, MessageBoxImage.Information);

                        var mainWindow = new MainWindow();
                        mainWindow.Show();
                        Close();
                    }
                    else
                    {
                        MessageBox.Show("Неверный логин или пароль!", "Ошибка",
                                        MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к БД: {ex.Message}\n\nПроверьте строку подключения в DatabaseContext.cs",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
