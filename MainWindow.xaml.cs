using Magnetometric.Entities;
using Magnetometric.Services;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Magnetometric
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private DataGeneratorService _generator;
        private string _currentGraphType = "Магнитное поле (T)";

        public MainWindow()
        {
            InitializeComponent();
            _generator = new DataGeneratorService();
            LoadMeasurements();
            LoadFilters();
            SetupAccessRights();
        }

        #region Управление доступом (по ролям)

        private void SetupAccessRights()
        {
            // Обновляем заголовок окна
            this.Title = $"Магниторазведка | {CurrentUser.LastName} {CurrentUser.FirstName} ({CurrentUser.RoleName})";

            // Настройка видимости кнопок в зависимости от роли
            if (CurrentUser.IsOperator)
            {
                // Оператор видит только главную
                BtnDirectories.Visibility = Visibility.Collapsed;
                BtnAdmin.Visibility = Visibility.Collapsed;
                BtnAddMeasurement.Visibility = Visibility.Visible;

                // Скрываем кнопки управления данными для оператора
                Button_AddSyntheticData.Visibility = Visibility.Collapsed;
                Button_ClearDatabase.Visibility = Visibility.Collapsed;
            }
            else if (CurrentUser.IsManager)
            {
                // Менеджер не видит администрирование и справочники
                BtnDirectories.Visibility = Visibility.Collapsed;
                BtnAdmin.Visibility = Visibility.Collapsed;
                Button_AddSyntheticData.Visibility = Visibility.Visible;
                Button_ClearDatabase.Visibility = Visibility.Collapsed;
            }
            else if (CurrentUser.IsAdmin)
            {
                // Администратор видит всё
                BtnDirectories.Visibility = Visibility.Visible;
                BtnAdmin.Visibility = Visibility.Visible;
                Button_AddSyntheticData.Visibility = Visibility.Visible;
                Button_ClearDatabase.Visibility = Visibility.Visible;
            }
        }

        #endregion

        #region Загрузка данных и фильтры

        private void LoadMeasurements()
        {
            try
            {
                using (var context = new MagnetometricContext())
                {
                    var measurements = context.MagnetometricMeasurements
                        .Include(m => m.Project)
                        .Include(m => m.Profile)
                            .ThenInclude(p => p.Site)
                        .Include(m => m.Equipment)
                        .Include(m => m.Operator)
                        .OrderByDescending(m => m.MeasurementTime)
                        .ToList();

                    MeasurementsDataGrid.ItemsSource = measurements;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки измерений: {ex.Message}", "Ошибка");
            }
        }

        private void LoadFilters()
        {
            try
            {
                using (var context = new MagnetometricContext())
                {
                    // Загрузка проектов
                    var projects = context.Projects.ToList();
                    projects.Insert(0, new Project { ProjectId = 0, Name = "Все проекты" });
                    ProjectFilterComboBox.ItemsSource = projects;
                    ProjectFilterComboBox.DisplayMemberPath = "Name";
                    ProjectFilterComboBox.SelectedValuePath = "ProjectId";
                    ProjectFilterComboBox.SelectedIndex = 0;

                    // Загрузка площадей
                    var sites = context.Sites.Include(s => s.Project).ToList();
                    sites.Insert(0, new Site { SiteId = 0, Name = "Все площади" });
                    SiteFilterComboBox.ItemsSource = sites;
                    SiteFilterComboBox.DisplayMemberPath = "Name";
                    SiteFilterComboBox.SelectedValuePath = "SiteId";
                    SiteFilterComboBox.SelectedIndex = 0;

                    // Загрузка профилей
                    var profiles = context.Profiles.Include(p => p.Site).ToList();
                    profiles.Insert(0, new Profile { ProfileId = 0, Name = "Все профили" });
                    ProfileFilterComboBox.ItemsSource = profiles;
                    ProfileFilterComboBox.DisplayMemberPath = "Name";
                    ProfileFilterComboBox.SelectedValuePath = "ProfileId";
                    ProfileFilterComboBox.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки фильтров: {ex.Message}", "Ошибка");
            }
        }

        private void ApplyFilters()
        {
            try
            {
                using (var context = new MagnetometricContext())
                {
                    var query = context.MagnetometricMeasurements
                        .Include(m => m.Project)
                        .Include(m => m.Profile)
                            .ThenInclude(p => p.Site)
                        .Include(m => m.Equipment)
                        .Include(m => m.Operator)
                        .AsQueryable();

                    if (ProjectFilterComboBox.SelectedItem is Project selectedProject && selectedProject.ProjectId != 0)
                        query = query.Where(m => m.ProjectId == selectedProject.ProjectId);

                    if (SiteFilterComboBox.SelectedItem is Site selectedSite && selectedSite.SiteId != 0)
                        query = query.Where(m => m.Profile.SiteId == selectedSite.SiteId);

                    if (ProfileFilterComboBox.SelectedItem is Profile selectedProfile && selectedProfile.ProfileId != 0)
                        query = query.Where(m => m.ProfileId == selectedProfile.ProfileId);

                    if (DateFilterPicker.SelectedDate.HasValue)
                    {
                        var selectedDate = DateFilterPicker.SelectedDate.Value.Date;
                        var nextDay = selectedDate.AddDays(1);
                        query = query.Where(m => m.MeasurementTime >= selectedDate && m.MeasurementTime < nextDay);
                    }

                    query = query.OrderByDescending(m => m.MeasurementTime);
                    MeasurementsDataGrid.ItemsSource = query.ToList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка применения фильтров: {ex.Message}", "Ошибка");
            }
        }

        private void UpdateProfilesFilter()
        {
            try
            {
                using (var context = new MagnetometricContext())
                {
                    var selectedSite = SiteFilterComboBox.SelectedItem as Site;
                    IQueryable<Profile> profilesQuery = context.Profiles.Include(p => p.Site);

                    if (selectedSite != null && selectedSite.SiteId != 0)
                        profilesQuery = profilesQuery.Where(p => p.SiteId == selectedSite.SiteId);

                    var profiles = profilesQuery.ToList();
                    profiles.Insert(0, new Profile { ProfileId = 0, Name = "Все профили" });

                    ProfileFilterComboBox.ItemsSource = profiles;
                    ProfileFilterComboBox.DisplayMemberPath = "Name";
                    ProfileFilterComboBox.SelectedValuePath = "ProfileId";
                    ProfileFilterComboBox.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления списка профилей: {ex.Message}", "Ошибка");
            }
        }

        #endregion

        #region Обработчики событий фильтров

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            DrawProfilesScheme();
            DrawGraph();
        }

        protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
        {
            base.OnRenderSizeChanged(sizeInfo);
            if (IsLoaded)
            {
                DrawProfilesScheme();
                DrawGraph();
            }
        }

        private void ProjectFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded) { ApplyFilters(); DrawGraph(); }
        }

        private void SiteFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded)
            {
                UpdateProfilesFilter();
                DrawProfilesScheme();
                ApplyFilters();
                DrawGraph();
            }
        }

        private void ProfileFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded)
            {
                ApplyFilters();
                DrawGraph();
                UpdateProfileStats();
            }
        }

        private void DateFilterPicker_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded) { ApplyFilters(); DrawGraph(); }
        }

        private void Button_ResetFilters_Click(object sender, RoutedEventArgs e)
        {
            ProjectFilterComboBox.SelectedIndex = 0;
            SiteFilterComboBox.SelectedIndex = 0;
            ProfileFilterComboBox.SelectedIndex = 0;
            DateFilterPicker.SelectedDate = null;
            LoadMeasurements();
            DrawProfilesScheme();
            DrawGraph();
        }

        #endregion

        #region Визуализация схемы профилей

        private void DrawProfilesScheme()
        {
            try
            {
                MapCanvas.Children.Clear();

                using (var context = new MagnetometricContext())
                {
                    Site selectedSite = null;
                    if (SiteFilterComboBox.SelectedItem is Site site && site.SiteId != 0)
                        selectedSite = site;
                    else
                        selectedSite = context.Sites.FirstOrDefault();

                    if (selectedSite == null)
                    {
                        DrawNoDataOnMap("Нет данных о площадях работ");
                        return;
                    }

                    var profiles = context.Profiles
                        .Where(p => p.SiteId == selectedSite.SiteId)
                        .ToList();

                    double canvasWidth = MapCanvas.ActualWidth > 0 ? MapCanvas.ActualWidth : 500;
                    double canvasHeight = MapCanvas.ActualHeight > 0 ? MapCanvas.ActualHeight : 350;
                    double margin = 40;

                    // Заголовок
                    TextBlock titleText = new TextBlock
                    {
                        Text = $"Площадь: {selectedSite.Name}",
                        FontSize = 12,
                        FontWeight = FontWeights.Bold,
                        Foreground = Brushes.DarkBlue
                    };
                    Canvas.SetLeft(titleText, 10);
                    Canvas.SetTop(titleText, 5);
                    MapCanvas.Children.Add(titleText);

                    // Координаты
                    TextBlock coordsText = new TextBlock
                    {
                        Text = $"Координаты: {(double)selectedSite.Latitude:F4}°, {(double)selectedSite.Longitude:F4}°",
                        FontSize = 10,
                        Foreground = Brushes.Gray
                    };
                    Canvas.SetLeft(coordsText, 10);
                    Canvas.SetTop(coordsText, 22);
                    MapCanvas.Children.Add(coordsText);

                    if (!profiles.Any())
                    {
                        DrawNoDataOnMap("Нет профилей на данной площади");
                        return;
                    }

                    // Рисуем линии профилей
                    double stepY = (canvasHeight - 2 * margin) / (profiles.Count + 1);
                    for (int i = 0; i < profiles.Count; i++)
                    {
                        double y = margin + stepY * (i + 1);

                        // Линия профиля
                        Line profileLine = new Line
                        {
                            X1 = margin,
                            Y1 = y,
                            X2 = canvasWidth - margin,
                            Y2 = y,
                            Stroke = new SolidColorBrush(Colors.Red) { Opacity = 0.7 },
                            StrokeThickness = 2
                        };
                        MapCanvas.Children.Add(profileLine);

                        // Название профиля
                        TextBlock label = new TextBlock
                        {
                            Text = profiles[i].Name,
                            FontSize = 10,
                            Foreground = Brushes.DarkRed,
                            Background = Brushes.White,
                            Padding = new Thickness(2)
                        };
                        Canvas.SetLeft(label, margin - 5);
                        Canvas.SetTop(label, y - 8);
                        MapCanvas.Children.Add(label);

                        // Длина профиля
                        if (profiles[i].LengthM.HasValue)
                        {
                            TextBlock lengthLabel = new TextBlock
                            {
                                Text = $"{(double)profiles[i].LengthM.Value:F0} м",
                                FontSize = 8,
                                Foreground = Brushes.Gray
                            };
                            Canvas.SetLeft(lengthLabel, canvasWidth - margin - 50);
                            Canvas.SetTop(lengthLabel, y - 8);
                            MapCanvas.Children.Add(lengthLabel);
                        }
                    }

                    // Легенда
                    StackPanel legend = new StackPanel { Orientation = Orientation.Vertical };
                    Canvas.SetRight(legend, 10);
                    Canvas.SetBottom(legend, 10);
                    legend.Children.Add(CreateLegendItem(new SolidColorBrush(Colors.Red) { Opacity = 0.7 }, "Профиль"));
                    MapCanvas.Children.Add(legend);
                }
            }
            catch (Exception ex)
            {
                DrawNoDataOnMap($"Ошибка: {ex.Message}");
            }
        }

        private void DrawNoDataOnMap(string message)
        {
            MapCanvas.Children.Clear();
            TextBlock msg = new TextBlock
            {
                Text = message,
                FontSize = 14,
                Foreground = Brushes.Gray
            };
            Canvas.SetLeft(msg, MapCanvas.ActualWidth / 2 - 80);
            Canvas.SetTop(msg, MapCanvas.ActualHeight / 2);
            MapCanvas.Children.Add(msg);
        }

        private StackPanel CreateLegendItem(Brush color, string text)
        {
            StackPanel panel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 2, 0, 0) };
            Rectangle rect = new Rectangle { Width = 20, Height = 3, Fill = color, Margin = new Thickness(0, 0, 5, 0) };
            TextBlock label = new TextBlock { Text = text, FontSize = 10 };
            panel.Children.Add(rect);
            panel.Children.Add(label);
            return panel;
        }

        private void UpdateProfileStats()
        {
            if (ProfileFilterComboBox.SelectedItem is Profile selectedProfile && selectedProfile.ProfileId != 0)
            {
                SelectedProfileText.Text = selectedProfile.Name;

                using (var context = new MagnetometricContext())
                {
                    var measurements = context.MagnetometricMeasurements
                        .Where(m => m.ProfileId == selectedProfile.ProfileId)
                        .ToList();

                    if (measurements.Any())
                    {
                        // Явное преобразование decimal? -> double
                        double? minAnomaly = measurements.Min(m => (double?)m.AnomalyNT);
                        double? maxAnomaly = measurements.Max(m => (double?)m.AnomalyNT);
                        double? avgAnomaly = measurements.Average(m => (double?)m.AnomalyNT);

                        StatsText.Text = $"Мин: {minAnomaly:F1} нТл | Макс: {maxAnomaly:F1} нТл | Сред: {avgAnomaly:F1} нТл";
                    }
                    else
                    {
                        StatsText.Text = "Нет измерений на данном профиле";
                    }
                }
            }
            else
            {
                SelectedProfileText.Text = "Не выбран";
                StatsText.Text = "Нет данных";
            }
        }

        #endregion

        #region Графики

        private void GraphType_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button)
            {
                _currentGraphType = button.Content.ToString();
                var parent = button.Parent as StackPanel;
                if (parent != null)
                {
                    foreach (var child in parent.Children)
                    {
                        if (child is Button btn)
                            btn.Style = btn == button
                                ? (Style)FindResource("ActiveButtonStyle")
                                : (Style)FindResource("InactiveButtonStyle");
                    }
                }
                DrawGraph();
            }
        }

        private void DrawGraph()
        {
            GraphCanvas.Children.Clear();

            using (var context = new MagnetometricContext())
            {
                var measurements = GetFilteredMeasurements(context);

                if (!measurements.Any())
                {
                    DrawNoDataMessage();
                    return;
                }

                double canvasWidth = GraphCanvas.ActualWidth > 0 ? GraphCanvas.ActualWidth : 500;
                double canvasHeight = GraphCanvas.ActualHeight > 0 ? GraphCanvas.ActualHeight : 350;
                double marginLeft = 60, marginRight = 30, marginTop = 30, marginBottom = 40;
                double plotWidth = canvasWidth - marginLeft - marginRight;
                double plotHeight = canvasHeight - marginTop - marginBottom;

                DrawAxes(marginLeft, marginTop, plotWidth, plotHeight);

                switch (_currentGraphType)
                {
                    case "Магнитное поле (T)":
                        DrawMagneticFieldGraph(measurements, marginLeft, marginTop, plotWidth, plotHeight);
                        break;
                    case "Магнитная аномалия (ΔT)":
                        DrawAnomalyGraph(measurements, marginLeft, marginTop, plotWidth, plotHeight);
                        break;
                    case "Градиент (dT/dz)":
                        DrawGradientGraph(measurements, marginLeft, marginTop, plotWidth, plotHeight);
                        break;
                }
            }
        }

        private List<MagnetometricMeasurement> GetFilteredMeasurements(MagnetometricContext context)
        {
            var query = context.MagnetometricMeasurements
                .Include(m => m.Profile)
                .OrderBy(m => m.DistanceM)
                .AsQueryable();

            if (ProjectFilterComboBox.SelectedItem is Project proj && proj.ProjectId != 0)
                query = query.Where(m => m.ProjectId == proj.ProjectId);
            if (SiteFilterComboBox.SelectedItem is Site site && site.SiteId != 0)
                query = query.Where(m => m.Profile.SiteId == site.SiteId);
            if (ProfileFilterComboBox.SelectedItem is Profile prof && prof.ProfileId != 0)
                query = query.Where(m => m.ProfileId == prof.ProfileId);
            if (DateFilterPicker.SelectedDate.HasValue)
            {
                var date = DateFilterPicker.SelectedDate.Value.Date;
                var nextDay = date.AddDays(1);
                query = query.Where(m => m.MeasurementTime >= date && m.MeasurementTime < nextDay);
            }

            return query.ToList();
        }

        private void DrawAxes(double marginLeft, double marginTop, double plotWidth, double plotHeight)
        {
            // Ось Y
            Line yAxis = new Line
            {
                X1 = marginLeft,
                Y1 = marginTop,
                X2 = marginLeft,
                Y2 = marginTop + plotHeight,
                Stroke = Brushes.Black,
                StrokeThickness = 1
            };
            GraphCanvas.Children.Add(yAxis);

            // Ось X
            Line xAxis = new Line
            {
                X1 = marginLeft,
                Y1 = marginTop + plotHeight,
                X2 = marginLeft + plotWidth,
                Y2 = marginTop + plotHeight,
                Stroke = Brushes.Black,
                StrokeThickness = 1
            };
            GraphCanvas.Children.Add(xAxis);

            // Подпись оси X
            TextBlock xLabel = new TextBlock
            {
                Text = "Расстояние, м",
                FontSize = 9,
                Foreground = Brushes.Gray
            };
            Canvas.SetLeft(xLabel, marginLeft + plotWidth / 2 - 40);
            Canvas.SetTop(xLabel, marginTop + plotHeight + 5);
            GraphCanvas.Children.Add(xLabel);
        }

        private void DrawMagneticFieldGraph(List<MagnetometricMeasurement> measurements,
            double marginLeft, double marginTop, double plotWidth, double plotHeight)
        {
            var validData = measurements.Where(m => m.TotalFieldNT > 0).OrderBy(m => m.DistanceM).ToList();
            if (!validData.Any()) { DrawNoDataMessage(); return; }

            // Явное преобразование decimal -> double
            double minValue = (double)validData.Min(m => m.TotalFieldNT);
            double maxValue = (double)validData.Max(m => m.TotalFieldNT);
            double range = maxValue - minValue;
            if (range == 0) range = 1;

            Polyline polyline = new Polyline
            {
                Stroke = Brushes.DodgerBlue,
                StrokeThickness = 2
            };

            for (int i = 0; i < validData.Count; i++)
            {
                double x = marginLeft + (i / (double)(validData.Count - 1)) * plotWidth;
                double y = marginTop + plotHeight - (((double)validData[i].TotalFieldNT - minValue) / range * plotHeight);
                polyline.Points.Add(new Point(x, y));
            }

            GraphCanvas.Children.Add(polyline);
            DrawGraphTitle("График магнитного поля T = f(расстояние)");
            DrawAxisLabels(minValue, maxValue, marginLeft, marginTop, plotHeight, "нТл");
        }

        private void DrawAnomalyGraph(List<MagnetometricMeasurement> measurements,
            double marginLeft, double marginTop, double plotWidth, double plotHeight)
        {
            var validData = measurements.Where(m => m.AnomalyNT.HasValue).OrderBy(m => m.DistanceM).ToList();
            if (!validData.Any()) { DrawNoDataMessage(); return; }

            // Явное преобразование decimal? -> double
            double minValue = (double)validData.Min(m => m.AnomalyNT.Value);
            double maxValue = (double)validData.Max(m => m.AnomalyNT.Value);
            double range = maxValue - minValue;
            if (range == 0) range = 1;

            Polygon areaFill = new Polygon
            {
                Fill = new SolidColorBrush(Color.FromArgb(60, 255, 100, 100)),
                Stroke = null
            };
            areaFill.Points.Add(new Point(marginLeft, marginTop + plotHeight));

            Polyline polyline = new Polyline
            {
                Stroke = Brushes.Red,
                StrokeThickness = 2
            };

            for (int i = 0; i < validData.Count; i++)
            {
                double x = marginLeft + (i / (double)(validData.Count - 1)) * plotWidth;
                double y = marginTop + plotHeight - (((double)validData[i].AnomalyNT.Value - minValue) / range * plotHeight);
                polyline.Points.Add(new Point(x, y));
                areaFill.Points.Add(new Point(x, y));
            }

            areaFill.Points.Add(new Point(marginLeft + plotWidth, marginTop + plotHeight));

            GraphCanvas.Children.Add(areaFill);
            GraphCanvas.Children.Add(polyline);
            DrawGraphTitle("График магнитной аномалии ΔT = f(расстояние)");
            DrawAxisLabels(minValue, maxValue, marginLeft, marginTop, plotHeight, "нТл");
        }

        private void DrawGradientGraph(List<MagnetometricMeasurement> measurements,
            double marginLeft, double marginTop, double plotWidth, double plotHeight)
        {
            var validData = measurements.Where(m => m.GradientNT.HasValue).OrderBy(m => m.DistanceM).ToList();
            if (!validData.Any()) { DrawNoDataMessage(); return; }

            // Явное преобразование decimal? -> double
            double minValue = (double)validData.Min(m => m.GradientNT.Value);
            double maxValue = (double)validData.Max(m => m.GradientNT.Value);
            double range = maxValue - minValue;
            if (range == 0) range = 1;

            Polyline polyline = new Polyline
            {
                Stroke = Brushes.Green,
                StrokeThickness = 2
            };

            for (int i = 0; i < validData.Count; i++)
            {
                double x = marginLeft + (i / (double)(validData.Count - 1)) * plotWidth;
                double y = marginTop + plotHeight - (((double)validData[i].GradientNT.Value - minValue) / range * plotHeight);
                polyline.Points.Add(new Point(x, y));
            }

            GraphCanvas.Children.Add(polyline);
            DrawGraphTitle("График вертикального градиента dT/dz = f(расстояние)");
            DrawAxisLabels(minValue, maxValue, marginLeft, marginTop, plotHeight, "нТл/м");
        }

        private void DrawGraphTitle(string title)
        {
            TextBlock titleText = new TextBlock
            {
                Text = title,
                FontSize = 10,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.DarkBlue
            };
            Canvas.SetLeft(titleText, 10);
            Canvas.SetTop(titleText, 5);
            GraphCanvas.Children.Add(titleText);
        }

        private void DrawAxisLabels(double minVal, double maxVal, double marginLeft, double marginTop, double plotHeight, string unit)
        {
            TextBlock maxLabel = new TextBlock
            {
                Text = $"{maxVal:F1} {unit}",
                FontSize = 8,
                Foreground = Brushes.Gray
            };
            Canvas.SetLeft(maxLabel, marginLeft - 45);
            Canvas.SetTop(maxLabel, marginTop - 5);
            GraphCanvas.Children.Add(maxLabel);

            TextBlock minLabel = new TextBlock
            {
                Text = $"{minVal:F1} {unit}",
                FontSize = 8,
                Foreground = Brushes.Gray
            };
            Canvas.SetLeft(minLabel, marginLeft - 45);
            Canvas.SetTop(minLabel, marginTop + plotHeight - 5);
            GraphCanvas.Children.Add(minLabel);
        }

        private void DrawNoDataMessage()
        {
            TextBlock msg = new TextBlock
            {
                Text = "Нет данных для построения графика",
                FontSize = 14,
                Foreground = Brushes.Gray
            };
            Canvas.SetLeft(msg, GraphCanvas.ActualWidth / 2 - 120);
            Canvas.SetTop(msg, GraphCanvas.ActualHeight / 2);
            GraphCanvas.Children.Add(msg);
        }

        #endregion

        #region Координаты и мышь

        private void MapCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            var pos = e.GetPosition(MapCanvas);
            UpdateCoordinateFields(pos.X, pos.Y);
        }

        private void GraphCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            var pos = e.GetPosition(GraphCanvas);
            UpdateCoordinateFields(pos.X, pos.Y);
        }

        private void UpdateCoordinateFields(double x, double y)
        {
            if (CoordXTextBox != null) CoordXTextBox.Text = $"{x:F1}";
            if (CoordYTextBox != null) CoordYTextBox.Text = $"{y:F1}";
        }

        #endregion

        #region Кнопки управления

        private void Button_AddSyntheticData_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Mouse.OverrideCursor = Cursors.Wait;
                _generator.GenerateAllData();
                LoadFilters();
                LoadMeasurements();
                DrawProfilesScheme();
                DrawGraph();
                Mouse.OverrideCursor = null;
                MessageBox.Show("Данные успешно сгенерированы!", "Успех",
                                MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                Mouse.OverrideCursor = null;
                MessageBox.Show($"Ошибка при генерации: {ex.Message}", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Button_ClearDatabase_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Удалить ВСЕ данные из базы данных?\n\nЭто действие нельзя отменить!",
                                          "Подтверждение очистки", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    Mouse.OverrideCursor = Cursors.Wait;
                    _generator.ClearDataOnly();
                    LoadFilters();
                    LoadMeasurements();
                    MapCanvas.Children.Clear();
                    GraphCanvas.Children.Clear();
                    Mouse.OverrideCursor = null;
                    MessageBox.Show("База данных успешно очищена!", "Очистка БД",
                                    MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    Mouse.OverrideCursor = null;
                    MessageBox.Show($"Ошибка при очистке: {ex.Message}", "Ошибка",
                                    MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BtnAddMeasurement_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Форма добавления измерений будет реализована позже",
                            "В разработке", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        #endregion

        #region Навигация по формам

        private void Button_Projects_Click(object sender, RoutedEventArgs e)
        {
            var projectsWindow = new Views.ProjectsWindow();
            projectsWindow.Show();
            this.Close();
        }

        private void Button_Sites_Click(object sender, RoutedEventArgs e)
        {
            var sitesWindow = new Views.SitesWindow();
            sitesWindow.Show();
            this.Close();
        }

        private void Button_Profiles_Click(object sender, RoutedEventArgs e)
        {
            var profilesWindow = new Views.ProfilesWindow();
            profilesWindow.Show();
            this.Close();
        }

        private void Button_Equipment_Click(object sender, RoutedEventArgs e)
        {
            var equipmentWindow = new Views.EquipmentWindow();
            equipmentWindow.Show();
            this.Close();
        }

        private void Button_Directories_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentUser.IsAdmin)
            {
                var directoriesWindow = new Views.DirectoriesWindow();
                directoriesWindow.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Доступ запрещен! Только для администратора.",
                                "Ограничение доступа", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Button_Admin_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentUser.IsAdmin)
            {
                var adminWindow = new Views.AdminWindow();
                adminWindow.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Доступ запрещен! Только для администратора.",
                                "Ограничение доступа", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        #endregion
    }
}