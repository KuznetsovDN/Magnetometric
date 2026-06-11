using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magnetometric.Entities
{
}
public partial class MagnetometricMeasurement
{
    public long MeasurementId { get; set; }
    public int ProfileId { get; set; }
    public int ProjectId { get; set; }
    public int EquipmentId { get; set; }
    public int OperatorId { get; set; }

    public int PointNumber { get; set; }
    public decimal DistanceM { get; set; }
    public decimal? XCoord { get; set; }
    public decimal? YCoord { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public decimal? ElevationM { get; set; }

    public decimal TotalFieldNT { get; set; }
    public decimal? DiurnalVariationNT { get; set; }
    public decimal? GradientNT { get; set; }
    public decimal? AnomalyNT { get; set; }

    public DateTime MeasurementTime { get; set; }
    public decimal? TemperatureC { get; set; }
    public decimal? MagneticNoise { get; set; }
    public int? Quality { get; set; }
    public string? Comment { get; set; }

    public virtual Profile Profile { get; set; } = null!;
    public virtual Project Project { get; set; } = null!;
    public virtual Equipment Equipment { get; set; } = null!;
    public virtual Person Operator { get; set; } = null!;
}