using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
namespace Magnetometric.Entities
{
}
public partial class PersonRole
{
    public int RoleId { get; set; }
    public string Name { get; set; } = null!;

    public virtual ICollection<Person> Persons { get; set; } = new List<Person>();
}