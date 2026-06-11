using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Magnetometric.Entities;
public partial class ProfileStatistic
{
    public int ProfileStatId { get; set; }
    public int ProfileId { get; set; }
    public decimal? MinAnomalyNT { get; set; }
    public decimal? MaxAnomalyNT { get; set; }
    public decimal? MeanAnomalyNT { get; set; }
    public decimal? StdDevNT { get; set; }
    public DateTime? CalculatedAt { get; set; }

    public virtual Profile Profile { get; set; } = null!;
}