using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
namespace Magnetometric.Entities
{
}
public partial class Project
{
    public int ProjectId { get; set; }
    public string Name { get; set; } = null!;
    public string Client { get; set; } = null!;
    public int ContractorId { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public string? Purpose { get; set; }
    public int StatusId { get; set; }

    public virtual Person Contractor { get; set; } = null!;
    public virtual ProjectStatus Status { get; set; } = null!;
    public virtual ICollection<Site> Sites { get; set; } = new List<Site>();
    public virtual ICollection<MagnetometricMeasurement> Measurements { get; set; } = new List<MagnetometricMeasurement>();
}