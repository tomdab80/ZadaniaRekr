using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZadanieRekr2
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int TeamId { get; set; }
        public int VacationPackageId { get; set; }

        public Team Team { get; set; }
        public VacationPackage VacationPackage { get; set; }
        public ICollection<Vacation> Vacations { get; set; }
    }
}
