using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZadanieRekr1
{
    public interface IEmployeeStructureService
    {
        List<EmployeeStructure> FillEmployeesStructure(List<Employee> employees);
        int? GetSuperiorRowOfEmployee(List<EmployeeStructure> structure, int employeeId, int superiorId);
    }

}
