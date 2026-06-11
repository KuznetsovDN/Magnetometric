using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magnetometric.Services;
public static class CurrentUser
{
    public static int PersonId { get; set; }
    public static string LastName { get; set; } = string.Empty;
    public static string FirstName { get; set; } = string.Empty;
    public static string RoleName { get; set; } = string.Empty;
    public static string Login { get; set; } = string.Empty;

    public static bool IsAdmin => RoleName == "Администратор";
    public static bool IsManager => RoleName == "Менеджер";
    public static bool IsOperator => RoleName == "Оператор";

    public static void SetUser(Person person)
    {
        PersonId = person.PersonId;
        LastName = person.LastName;
        FirstName = person.FirstName;
        Login = person.Login;
        RoleName = person.Role?.Name ?? "Оператор";
    }

    public static void Clear()
    {
        PersonId = 0;
        LastName = string.Empty;
        FirstName = string.Empty;
        Login = string.Empty;
        RoleName = string.Empty;
    }
}