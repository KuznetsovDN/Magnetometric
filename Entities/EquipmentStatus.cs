using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Magnetometric.Entities;
public partial class EquipmentStatus
{
    public int EquipmentStatusId { get; set; }
    public string Name { get; set; } = null!;

    public virtual ICollection<Equipment> Equipments { get; set; } = new List<Equipment>();
}