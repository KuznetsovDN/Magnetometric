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
public partial class Equipment
{
    public int EquipmentId { get; set; }
    public string Name { get; set; } = null!;
    public string? SerialNumber { get; set; }
    public int EquipmentTypeId { get; set; }
    public int EquipmentStatusId { get; set; }
    public DateOnly? LastCalibration { get; set; }
    public decimal? SensitivityNT { get; set; }
    public DateTime? CreatedAt { get; set; }

    public virtual EquipmentType EquipmentType { get; set; } = null!;
    public virtual EquipmentStatus EquipmentStatus { get; set; } = null!;
    public virtual ICollection<MagnetometricMeasurement> Measurements { get; set; } = new List<MagnetometricMeasurement>();
}