using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace Magnetometric.Entities
{
}
public partial class Site
{
    public int SiteId { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public decimal? AreaKm2 { get; set; }
    public int ProjectId { get; set; }

    public virtual Project Project { get; set; } = null!;
    public virtual ICollection<Profile> Profiles { get; set; } = new List<Profile>();
}