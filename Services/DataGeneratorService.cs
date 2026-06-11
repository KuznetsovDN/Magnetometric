using Magnetometric.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using Microsoft.EntityFrameworkCore;

namespace Magnetometric.Services;

public class DataGeneratorService
{
    private readonly Random _random;
    private readonly MagnetometricContext _context;

    // Списки для генерации случайных данных
    private List<string> _фамилии;
    private List<string> _имена;
    private List<string> _отчества;
    private List<string> _названияПлощадей;
    private List<string> _описанияПлощадей;
    private List<string> _названияПрофилей;
    private List<string> _заказчики;
    private List<string> _целиПроектов;
    private List<string> _комментарии;
    private List<string> _названияОборудования;
    private List<string> _серийныеНомера;

    public DataGeneratorService()
    {
        _context = new MagnetometricContext();
        _random = new Random();
        InitializeLists();
    }

    /// <summary>
    /// Инициализация списков для генерации данных
    /// </summary>
    private void InitializeLists()
    {
        _фамилии = new List<string>
        {
            "Иванов", "Петров", "Сидоров", "Смирнов", "Кузнецов",
            "Васильев", "Попов", "Соколов", "Михайлов", "Новиков",
            "Федоров", "Морозов", "Волков", "Алексеев", "Лебедев"
        };

        _имена = new List<string>
        {
            "Александр", "Дмитрий", "Максим", "Сергей", "Андрей",
            "Алексей", "Мария", "Елена", "Анна", "Татьяна",
            "Ольга", "Наталья", "Ирина", "Светлана", "Ксения"
        };

        _отчества = new List<string>
        {
            "Александрович", "Дмитриевич", "Максимович", "Сергеевич",
            "Андреевич", "Алексеевич", "Александровна", "Дмитриевна",
            "Максимовна", "Сергеевна", "Андреевна", "Алексеевна"
        };

        _названияПлощадей = new List<string>
        {
            "Михайловское рудное поле", "Северный участок", "Южный фланг",
            "Центральная зона", "Западный блок", "Восточная аномалия",
            "Приразломная зона", "Глубинный горизонт", "Контактовая зона",
            "Магнитная аномалия №1", "Рудное тело А", "Перспективная площадь"
        };

        _описанияПлощадей = new List<string>
        {
            "Сложнопостроенный участок с интенсивными тектоническими нарушениями",
            "Площадь характеризуется спокойным магнитным полем",
            "Высокоамплитудная магнитная аномалия",
            "Зона сочленения разнородных геологических тел",
            "Участок с повышенными значениями магнитного поля",
            "Площадь в пределах гранитного массива",
            "Зона развития скарново-магнетитового оруденения"
        };

        _названияПрофилей = new List<string>
        {
            "Основной профиль", "Дополнительный профиль", "Северный профиль",
            "Южный профиль", "Центральный профиль", "Широтный профиль",
            "Меридиональный профиль", "Контрольный профиль", "Главный профиль",
            "Вспомогательный профиль", "Разведочный профиль", "Детализационный профиль",
            "Магнитный профиль", "Градиентный профиль", "Опорный профиль"
        };

        _заказчики = new List<string>
        {
            "ООО 'Геологоразведка'", "АО 'Рудная компания'", "ПАО 'Норильский никель'",
            "ГК 'Росатом'", "ООО 'Геотехнологии'", "ФГУП 'Геологоразведка'",
            "АО 'Северсталь'", "ООО 'Уральская горная компания'", "Минприроды РФ"
        };

        _целиПроектов = new List<string>
        {
            "Поиски и оценка магнетитовых руд", "Детализация магнитной аномалии",
            "Картирование тектонических нарушений", "Поиски железорудных месторождений",
            "Оценка перспектив площади на железо", "Выявление зон магнетитовой минерализации",
            "Структурно-геологическое картирование", "Поиски скарново-магнетитовых руд"
        };

        _комментарии = new List<string>
        {
            "Измерения проводились в благоприятных метеоусловиях",
            "Отмечена повышенная магнитная активность",
            "Измерения выполнены с высокой точностью",
            "В период измерений наблюдались незначительные вариации поля",
            "Качество измерений удовлетворительное",
            "Выполнена повторная градуировка прибора",
            "Учтена суточная вариация геомагнитного поля"
        };

        _названияОборудования = new List<string>
        {
            "MMP-203", "G-857", "GSM-19T", "PM-2", "Квант", "Магнет",
            "Феррозонд-М", "ПМ-03", "Градиентометр", "Протонный магнитометр"
        };

        _серийныеНомера = new List<string>();
        for (int i = 0; i < 100; i++)
        {
            _серийныеНомера.Add($"SN-{_random.Next(10000, 99999)}");
        }
    }

    /// <summary>
    /// Обеспечение наличия справочных данных
    /// </summary>
    private void EnsureReferenceData()
    {
        // Роли пользователей
        if (!_context.PersonRoles.Any())
        {
            _context.PersonRoles.AddRange(new List<PersonRole>
            {
                new PersonRole { Name = "Администратор" },
                new PersonRole { Name = "Менеджер" },
                new PersonRole { Name = "Оператор" }
            });
            _context.SaveChanges();
        }

        // Статусы проектов
        if (!_context.ProjectStatuses.Any())
        {
            _context.ProjectStatuses.AddRange(new List<ProjectStatus>
            {
                new ProjectStatus { Name = "Планируется" },
                new ProjectStatus { Name = "Активный" },
                new ProjectStatus { Name = "Приостановлен" },
                new ProjectStatus { Name = "Завершен" }
            });
            _context.SaveChanges();
        }

        // Типы оборудования
        if (!_context.EquipmentTypes.Any())
        {
            _context.EquipmentTypes.AddRange(new List<EquipmentType>
            {
                new EquipmentType { Name = "Протонный" },
                new EquipmentType { Name = "Квантовый" },
                new EquipmentType { Name = "Феррозондовый" },
                new EquipmentType { Name = "Градиентометр" },
                new EquipmentType { Name = "ОВР-магнитометр" }
            });
            _context.SaveChanges();
        }

        // Статусы оборудования
        if (!_context.EquipmentStatuses.Any())
        {
            _context.EquipmentStatuses.AddRange(new List<EquipmentStatus>
            {
                new EquipmentStatus { Name = "Исправен" },
                new EquipmentStatus { Name = "На калибровке" },
                new EquipmentStatus { Name = "В ремонте" },
                new EquipmentStatus { Name = "Списано" }
            });
            _context.SaveChanges();
        }
    }

    /// <summary>
    /// Генерация пользователей
    /// </summary>
    private void GeneratePersons(int count)
    {
        var roles = _context.PersonRoles.ToList();
        var adminRole = roles.First(r => r.Name == "Администратор");
        var managerRole = roles.First(r => r.Name == "Менеджер");
        var operatorRole = roles.First(r => r.Name == "Оператор");

        var newPersons = new List<Person>();
        var existingLogins = _context.Persons.Select(p => p.Login).ToHashSet();

        for (int i = 0; i < count; i++)
        {
            int roleId;
            int randomValue = _random.Next(100);

            // Администратор ~5%, Менеджер ~15%, Оператор ~80%
            if (randomValue < 5)
                roleId = adminRole.RoleId;
            else if (randomValue < 20)
                roleId = managerRole.RoleId;
            else
                roleId = operatorRole.RoleId;

            string фамилия = _фамилии[_random.Next(_фамилии.Count)];
            string имя = _имена[_random.Next(_имена.Count)];
            string отчество = _отчества[_random.Next(_отчества.Count)];

            // Генерация уникального логина
            string login;
            do
            {
                int randomNum = _random.Next(100, 9999);
                string translitSurname = Transliterate(фамилия.ToLower());
                login = $"{translitSurname}_{имя.ToLower()[0]}{randomNum}";
                if (login.Length > 100)
                    login = login.Substring(0, 97);
            } while (existingLogins.Contains(login) || newPersons.Any(p => p.Login == login));

            existingLogins.Add(login);

            newPersons.Add(new Person
            {
                LastName = TruncateString(фамилия, 70),
                FirstName = TruncateString(имя, 50),
                MiddleName = TruncateString(отчество, 65),
                Login = login,
                Password = "password123",
                RoleId = roleId,
                CreatedAt = DateTime.Now.AddDays(-_random.Next(0, 730))
            });
        }

        _context.Persons.AddRange(newPersons);
        _context.SaveChanges();
    }

    /// <summary>
    /// Транслитерация кириллицы в латиницу
    /// </summary>
    private string Transliterate(string text)
    {
        var translitMap = new Dictionary<char, string>
        {
            {'а', "a"}, {'б', "b"}, {'в', "v"}, {'г', "g"}, {'д', "d"},
            {'е', "e"}, {'ё', "yo"}, {'ж', "zh"}, {'з', "z"}, {'и', "i"},
            {'й', "y"}, {'к', "k"}, {'л', "l"}, {'м', "m"}, {'н', "n"},
            {'о', "o"}, {'п', "p"}, {'р', "r"}, {'с', "s"}, {'т', "t"},
            {'у', "u"}, {'ф', "f"}, {'х', "kh"}, {'ц', "ts"}, {'ч', "ch"},
            {'ш', "sh"}, {'щ', "sch"}, {'ъ', ""}, {'ы', "y"}, {'ь', ""},
            {'э', "e"}, {'ю', "yu"}, {'я', "ya"}
        };

        var result = new StringBuilder();
        foreach (char c in text)
        {
            if (translitMap.ContainsKey(c))
                result.Append(translitMap[c]);
            else
                result.Append(c);
        }
        return result.ToString();
    }

    /// <summary>
    /// Обрезка строки до максимальной длины
    /// </summary>
    private string TruncateString(string value, int maxLength)
    {
        if (string.IsNullOrEmpty(value)) return value;
        if (value.Length <= maxLength) return value;
        return value.Substring(0, maxLength - 3) + "...";
    }

    /// <summary>
    /// Генерация проектов
    /// </summary>
    private void GenerateProjects(int count)
    {
        var managers = _context.Persons
            .Where(p => p.Role.Name == "Менеджер")
            .ToList();

        if (!managers.Any())
        {
            GeneratePersons(5);
            managers = _context.Persons
                .Where(p => p.Role.Name == "Менеджер")
                .ToList();
        }

        var projectStatuses = _context.ProjectStatuses.ToList();
        var newProjects = new List<Project>();

        for (int i = 0; i < count; i++)
        {
            DateTime startDate = DateTime.Now.AddMonths(-_random.Next(0, 24));
            DateTime endDate = startDate.AddMonths(_random.Next(3, 18));

            string projectName = $"Договор №{2020 + _random.Next(1, 6)}-{_random.Next(100, 999)}: {_целиПроектов[_random.Next(_целиПроектов.Count)]}";
            projectName = TruncateString(projectName, 100);

            newProjects.Add(new Project
            {
                Name = projectName,
                Client = _заказчики[_random.Next(_заказчики.Count)],
                ContractorId = managers[_random.Next(managers.Count)].PersonId,
                StartDate = DateOnly.FromDateTime(startDate),
                EndDate = DateOnly.FromDateTime(endDate),
                Purpose = _целиПроектов[_random.Next(_целиПроектов.Count)],
                StatusId = projectStatuses[_random.Next(projectStatuses.Count)].ProjectStatusId
            });
        }

        _context.Projects.AddRange(newProjects);
        _context.SaveChanges();
    }

    /// <summary>
    /// Генерация площадей работ
    /// </summary>
    private void GenerateSites(int projectsCount)
    {
        var projects = _context.Projects.ToList();

        if (!projects.Any())
        {
            throw new Exception("Нет проектов для создания площадей. Сначала выполните GenerateProjects().");
        }

        var newSites = new List<Site>();

        foreach (var project in projects)
        {
            int sitesCount = _random.Next(1, 4);
            for (int i = 0; i < sitesCount; i++)
            {
                newSites.Add(new Site
                {
                    Name = $"{_названияПлощадей[_random.Next(_названияПлощадей.Count)]}",
                    Description = _описанияПлощадей[_random.Next(_описанияПлощадей.Count)],
                    Latitude = (decimal)(50.0 + _random.NextDouble() * 20.0),
                    Longitude = (decimal)(30.0 + _random.NextDouble() * 60.0),
                    AreaKm2 = (decimal)(_random.NextDouble() * 100),
                    ProjectId = project.ProjectId
                });
            }
        }

        _context.Sites.AddRange(newSites);
        _context.SaveChanges();
    }

    /// <summary>
    /// Генерация профилей (по аналогии с гидрологическим проектом)
    /// </summary>
    private void GenerateProfiles()
    {
        var sites = _context.Sites.ToList();

        if (!sites.Any())
        {
            throw new Exception("Нет площадей работ для создания профилей. Сначала выполните GenerateSites().");
        }

        var newProfiles = new List<Profile>();

        foreach (var site in sites)
        {
            int profilesCount = _random.Next(2, 6);

            for (int i = 0; i < profilesCount; i++)
            {
                decimal lengthM = (decimal)(_random.Next(500, 5000) + _random.NextDouble());
                decimal azimuth = (decimal)(_random.NextDouble() * 360);

                // Формируем уникальное имя профиля: базовое название + номер
                string baseName = _названияПрофилей[_random.Next(_названияПрофилей.Count)];
                string profileName = $"{baseName} {i + 1}";

                newProfiles.Add(new Profile
                {
                    SiteId = site.SiteId,
                    Name = profileName,
                    LengthM = lengthM,
                    AzimuthDegrees = azimuth,
                    StartPointX = (decimal)(_random.NextDouble() * 1000),
                    StartPointY = (decimal)(_random.NextDouble() * 1000),
                    EndPointX = (decimal)(_random.NextDouble() * 1000),
                    EndPointY = (decimal)(_random.NextDouble() * 1000)
                });
            }
        }

        _context.Profiles.AddRange(newProfiles);
        _context.SaveChanges();
    }

    /// <summary>
    /// Генерация оборудования
    /// </summary>
    private void GenerateEquipment(int count)
    {
        var equipmentTypes = _context.EquipmentTypes.ToList();
        var equipmentStatuses = _context.EquipmentStatuses.ToList();

        var newEquipment = new List<Equipment>();

        for (int i = 0; i < count; i++)
        {
            newEquipment.Add(new Equipment
            {
                Name = _названияОборудования[_random.Next(_названияОборудования.Count)],
                SerialNumber = _серийныеНомера[_random.Next(_серийныеНомера.Count)],
                EquipmentTypeId = equipmentTypes[_random.Next(equipmentTypes.Count)].EquipmentTypeId,
                EquipmentStatusId = equipmentStatuses[_random.Next(equipmentStatuses.Count)].EquipmentStatusId,
                LastCalibration = DateOnly.FromDateTime(DateTime.Now.AddDays(-_random.Next(0, 365))),
                SensitivityNT = (decimal)(0.01 + _random.NextDouble() * 0.1),
                CreatedAt = DateTime.Now.AddDays(-_random.Next(0, 730))
            });
        }

        _context.Equipments.AddRange(newEquipment);
        _context.SaveChanges();
    }

    /// <summary>
    /// Генерация магнитной аномалии вдоль профиля
    /// </summary>
    private decimal GenerateMagneticAnomaly(double distance, double profileLength)
    {
        // Создаем синтетическую аномалию с несколькими пиками
        double anomaly = 0;

        // Основной аномальный объект (рудное тело) - в центре профиля
        double center = profileLength / 2;
        double width = profileLength / 5;
        anomaly += 500 * Math.Exp(-Math.Pow((distance - center) / width, 2));

        // Второстепенные аномалии
        for (int i = 0; i < 3; i++)
        {
            double pos = profileLength * (0.2 + i * 0.3);
            double amp = 50 + _random.NextDouble() * 100;
            double w = profileLength / 10;
            anomaly += amp * Math.Exp(-Math.Pow((distance - pos) / w, 2));
        }

        // Нормальное поле с шумом
        anomaly += _random.NextDouble() * 40 - 20;

        return (decimal)Math.Round(anomaly, 2);
    }

    /// <summary>
    /// Генерация измерений для профиля
    /// </summary>
    private List<MagnetometricMeasurement> GenerateMeasurementsForProfile(
        Profile profile, Project project, Equipment equipment, Person operator_,
        int pointsCount, DateTime startDate)
    {
        var measurements = new List<MagnetometricMeasurement>();
        double profileLength = (double)(profile.LengthM ?? 1000);
        double step = profileLength / (pointsCount - 1);

        DateTime currentTime = startDate;

        for (int i = 0; i < pointsCount; i++)
        {
            double distance = i * step;
            decimal anomaly = GenerateMagneticAnomaly(distance, profileLength);
            decimal totalField = 50000m + anomaly; // Нормальное поле ~50000 нТл + аномалия

            measurements.Add(new MagnetometricMeasurement
            {
                ProfileId = profile.ProfileId,
                ProjectId = project.ProjectId,
                EquipmentId = equipment.EquipmentId,
                OperatorId = operator_.PersonId,
                PointNumber = i + 1,
                DistanceM = (decimal)Math.Round(distance, 2),
                TotalFieldNT = totalField,
                AnomalyNT = anomaly,
                DiurnalVariationNT = (decimal)(_random.NextDouble() * 20 - 10),
                GradientNT = (decimal)(_random.NextDouble() * 10),
                MeasurementTime = currentTime,
                TemperatureC = (decimal)(15 + _random.NextDouble() * 15),
                MagneticNoise = (decimal)(_random.NextDouble() * 5),
                Quality = _random.Next(1, 6),
                Comment = _random.Next(10) == 0 ? _комментарии[_random.Next(_комментарии.Count)] : null
            });

            // Добавляем случайный интервал между точками (1-3 минуты)
            currentTime = currentTime.AddMinutes(_random.Next(1, 4));
        }

        return measurements;
    }

    /// <summary>
    /// Генерация всех измерений
    /// </summary>
    private void GenerateMeasurements(int measurementsPerProject)
    {
        var projects = _context.Projects
            .Include(p => p.Sites)
            .ThenInclude(s => s.Profiles)
            .ToList();

        var equipments = _context.Equipments
            .Where(e => e.EquipmentStatus.Name == "Исправен")
            .ToList();

        var operators_ = _context.Persons
            .Where(p => p.Role.Name == "Оператор")
            .ToList();

        if (!equipments.Any())
        {
            GenerateEquipment(5);
            equipments = _context.Equipments
                .Where(e => e.EquipmentStatus.Name == "Исправен")
                .ToList();
        }

        if (!operators_.Any())
        {
            GeneratePersons(10);
            operators_ = _context.Persons
                .Where(p => p.Role.Name == "Оператор")
                .ToList();
        }

        var allMeasurements = new List<MagnetometricMeasurement>();
        int totalGenerated = 0;

        foreach (var project in projects)
        {
            if (project.Sites == null || !project.Sites.Any())
                continue;

            foreach (var site in project.Sites)
            {
                if (site.Profiles == null || !site.Profiles.Any())
                    continue;

                foreach (var profile in site.Profiles)
                {
                    if (profile == null) continue;

                    var equipment = equipments[_random.Next(equipments.Count)];
                    var operator_ = operators_[_random.Next(operators_.Count)];

                    int pointsCount = _random.Next(20, 101);
                    DateTime startDate = project.StartDate.ToDateTime(TimeOnly.MinValue)
                        .AddDays(_random.Next(0, Math.Max(1, (project.EndDate?.DayOfYear ?? 365) - project.StartDate.DayOfYear)));

                    var measurements = GenerateMeasurementsForProfile(
                        profile, project, equipment, operator_, pointsCount, startDate);

                    allMeasurements.AddRange(measurements);
                    totalGenerated += measurements.Count;

                    if (allMeasurements.Count >= 1000)
                    {
                        _context.MagnetometricMeasurements.AddRange(allMeasurements);
                        _context.SaveChanges();
                        allMeasurements.Clear();
                    }
                }
            }
        }

        if (allMeasurements.Any())
        {
            _context.MagnetometricMeasurements.AddRange(allMeasurements);
            _context.SaveChanges();
        }
    }

    /// <summary>
    /// Главный метод генерации всех данных
    /// </summary>
    public void GenerateAllData(int personsCount = 30, int projectsCount = 8, int equipmentCount = 10, int measurementsPerProject = 100)
    {
        try
        {
            using (var transaction = _context.Database.BeginTransaction())
            {
                // 1. Справочные данные
                EnsureReferenceData();
                _context.SaveChanges();

                // 2. Пользователи
                GeneratePersons(personsCount);
                _context.SaveChanges();

                // 3. Проекты
                GenerateProjects(projectsCount);
                _context.SaveChanges();

                // 4. Площади работ
                GenerateSites(projectsCount);
                _context.SaveChanges();

                // 5. Профили
                GenerateProfiles();
                _context.SaveChanges();

                // 6. Оборудование
                GenerateEquipment(equipmentCount);
                _context.SaveChanges();

                // 7. Измерения
                GenerateMeasurements(measurementsPerProject);

                transaction.Commit();

                MessageBox.Show($"Данные успешно сгенерированы!\n\n" +
                               $"Пользователей: {personsCount}\n" +
                               $"Проектов: {projectsCount}\n" +
                               $"Оборудования: {equipmentCount}\n" +
                               $"Измерения сгенерированы автоматически",
                               "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка при генерации данных:\n{ex.Message}\n\n{ex.InnerException?.Message}",
                           "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    /// <summary>
    /// Проверка существования администратора по умолчанию
    /// </summary>
    public static void EnsureDefaultAdminExists()
    {
        try
        {
            using (var context = new MagnetometricContext())
            {
                // Проверяем наличие ролей
                if (!context.PersonRoles.Any())
                {
                    context.PersonRoles.AddRange(new List<PersonRole>
                    {
                        new PersonRole { Name = "Администратор" },
                        new PersonRole { Name = "Менеджер" },
                        new PersonRole { Name = "Оператор" }
                    });
                    context.SaveChanges();
                }

                // Проверяем наличие администратора
                var adminRole = context.PersonRoles.FirstOrDefault(r => r.Name == "Администратор");
                if (adminRole != null && !context.Persons.Any(p => p.RoleId == adminRole.RoleId))
                {
                    var admin = new Person
                    {
                        LastName = "Администратор",
                        FirstName = "Системы",
                        MiddleName = "Главный",
                        Login = "admin",
                        Password = "admin",
                        RoleId = adminRole.RoleId,
                        CreatedAt = DateTime.Now
                    };
                    context.Persons.Add(admin);
                    context.SaveChanges();
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка создания администратора по умолчанию: {ex.Message}",
                           "Ошибка инициализации", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    /// <summary>
    /// Очистка только пользовательских данных (сохранение справочников и администратора)
    /// </summary>
    public void ClearDataOnly()
    {
        try
        {
            // Отключаем проверку внешних ключей
            _context.Database.ExecuteSqlRaw("EXEC sp_MSforeachtable 'ALTER TABLE ? NOCHECK CONSTRAINT ALL'");

            // Очищаем только таблицы с данными
            _context.Database.ExecuteSqlRaw("DELETE FROM MagnetometricMeasurements");
            _context.Database.ExecuteSqlRaw("DELETE FROM ProfileStatistics");
            _context.Database.ExecuteSqlRaw("DELETE FROM Profiles");
            _context.Database.ExecuteSqlRaw("DELETE FROM Equipments");
            _context.Database.ExecuteSqlRaw("DELETE FROM Sites");
            _context.Database.ExecuteSqlRaw("DELETE FROM Projects");
            _context.Database.ExecuteSqlRaw("DELETE FROM Persons WHERE RoleId != 1");

            // Сбрасываем автоинкремент
            _context.Database.ExecuteSqlRaw("DBCC CHECKIDENT ('MagnetometricMeasurements', RESEED, 0)");
            _context.Database.ExecuteSqlRaw("DBCC CHECKIDENT ('ProfileStatistics', RESEED, 0)");
            _context.Database.ExecuteSqlRaw("DBCC CHECKIDENT ('Profiles', RESEED, 0)");
            _context.Database.ExecuteSqlRaw("DBCC CHECKIDENT ('Equipments', RESEED, 0)");
            _context.Database.ExecuteSqlRaw("DBCC CHECKIDENT ('Sites', RESEED, 0)");
            _context.Database.ExecuteSqlRaw("DBCC CHECKIDENT ('Projects', RESEED, 0)");
            _context.Database.ExecuteSqlRaw("DBCC CHECKIDENT ('Persons', RESEED, 0)");

            // Включаем проверку внешних ключей обратно
            _context.Database.ExecuteSqlRaw("EXEC sp_MSforeachtable 'ALTER TABLE ? WITH CHECK CHECK CONSTRAINT ALL'");

            // Восстанавливаем администратора
            RestoreDefaultAdmin();

            MessageBox.Show("База данных успешно очищена!\n" +
                           "Справочники (роли, статусы) и администратор сохранены.",
                           "Очистка БД", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка при очистке базы данных:\n{ex.Message}",
                           "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    /// <summary>
    /// Полная очистка всех таблиц (включая справочники)
    /// </summary>
    public void ClearAllTables()
    {
        try
        {
            _context.Database.ExecuteSqlRaw("EXEC sp_MSforeachtable 'ALTER TABLE ? NOCHECK CONSTRAINT ALL'");

            _context.Database.ExecuteSqlRaw("DELETE FROM MagnetometricMeasurements");
            _context.Database.ExecuteSqlRaw("DELETE FROM ProfileStatistics");
            _context.Database.ExecuteSqlRaw("DELETE FROM Profiles");
            _context.Database.ExecuteSqlRaw("DELETE FROM Equipments");
            _context.Database.ExecuteSqlRaw("DELETE FROM Sites");
            _context.Database.ExecuteSqlRaw("DELETE FROM Projects");
            _context.Database.ExecuteSqlRaw("DELETE FROM Persons");
            _context.Database.ExecuteSqlRaw("DELETE FROM PersonRoles");
            _context.Database.ExecuteSqlRaw("DELETE FROM EquipmentTypes");
            _context.Database.ExecuteSqlRaw("DELETE FROM EquipmentStatuses");
            _context.Database.ExecuteSqlRaw("DELETE FROM ProjectStatuses");

            _context.Database.ExecuteSqlRaw("DBCC CHECKIDENT ('MagnetometricMeasurements', RESEED, 0)");
            _context.Database.ExecuteSqlRaw("DBCC CHECKIDENT ('ProfileStatistics', RESEED, 0)");
            _context.Database.ExecuteSqlRaw("DBCC CHECKIDENT ('Profiles', RESEED, 0)");
            _context.Database.ExecuteSqlRaw("DBCC CHECKIDENT ('Equipments', RESEED, 0)");
            _context.Database.ExecuteSqlRaw("DBCC CHECKIDENT ('Sites', RESEED, 0)");
            _context.Database.ExecuteSqlRaw("DBCC CHECKIDENT ('Projects', RESEED, 0)");
            _context.Database.ExecuteSqlRaw("DBCC CHECKIDENT ('Persons', RESEED, 0)");
            _context.Database.ExecuteSqlRaw("DBCC CHECKIDENT ('PersonRoles', RESEED, 0)");
            _context.Database.ExecuteSqlRaw("DBCC CHECKIDENT ('EquipmentTypes', RESEED, 0)");
            _context.Database.ExecuteSqlRaw("DBCC CHECKIDENT ('EquipmentStatuses', RESEED, 0)");
            _context.Database.ExecuteSqlRaw("DBCC CHECKIDENT ('ProjectStatuses', RESEED, 0)");

            _context.Database.ExecuteSqlRaw("EXEC sp_MSforeachtable 'ALTER TABLE ? WITH CHECK CHECK CONSTRAINT ALL'");

            MessageBox.Show("База данных полностью очищена!", "Очистка БД",
                           MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка при очистке базы данных:\n{ex.Message}",
                           "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    /// <summary>
    /// Восстановление администратора по умолчанию
    /// </summary>
    private void RestoreDefaultAdmin()
    {
        // Проверяем наличие роли "Администратор"
        var adminRole = _context.PersonRoles.FirstOrDefault(r => r.Name == "Администратор");
        if (adminRole == null)
        {
            adminRole = new PersonRole { Name = "Администратор" };
            _context.PersonRoles.Add(adminRole);
            _context.SaveChanges();
        }

        // Проверяем наличие администратора
        var admin = _context.Persons.FirstOrDefault(p => p.Login == "admin");
        if (admin == null)
        {
            admin = new Person
            {
                LastName = "Администратор",
                FirstName = "Системы",
                MiddleName = "Главный",
                Login = "admin",
                Password = "admin",
                RoleId = adminRole.RoleId,
                CreatedAt = DateTime.Now
            };
            _context.Persons.Add(admin);
            _context.SaveChanges();
        }
    }
}