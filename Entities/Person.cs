using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Magnetometric.Entities
{
}
public partial class Person
{
    public int PersonId { get; set; }
    public string LastName { get; set; } = null!;
    public string FirstName { get; set; } = null!;
    public string? MiddleName { get; set; }
    public string Login { get; set; } = null!;
    public string Password { get; set; } = null!;
    public int RoleId { get; set; }
    public DateTime? CreatedAt { get; set; }

    public virtual PersonRole Role { get; set; } = null!;
    public virtual ICollection<Project> Projects { get; set; } = new List<Project>();
    public virtual ICollection<MagnetometricMeasurement> Measurements { get; set; } = new List<MagnetometricMeasurement>();
}