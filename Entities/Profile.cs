using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using Magnetometric.Entities;
namespace Magnetometric.Entities
{
}
public partial class Profile
{
    public int ProfileId { get; set; }
    public int SiteId { get; set; }
    public string Name { get; set; } = null!;
    public decimal? StartPointX { get; set; }
    public decimal? StartPointY { get; set; }
    public decimal? EndPointX { get; set; }
    public decimal? EndPointY { get; set; }
    public decimal? LengthM { get; set; }
    public decimal? AzimuthDegrees { get; set; }

    public virtual Site Site { get; set; } = null!;
    public virtual ICollection<MagnetometricMeasurement> Measurements { get; set; } = new List<MagnetometricMeasurement>();
    public virtual ICollection<ProfileStatistic> Statistics { get; set; } = new List<ProfileStatistic>();
}