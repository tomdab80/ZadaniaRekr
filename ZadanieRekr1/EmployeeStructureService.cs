using System;
using System.Collections.Generic;
using System.Linq;

namespace ZadanieRekr1
{
    public class EmployeeStructureService : IEmployeeStructureService
    {
        public List<EmployeeStructure> FillEmployeesStructure(List<Employee> employees)
        {
            if (employees == null || employees.Count == 0)
                return [];

            List<EmployeeStructure> structure = [];

            foreach (var employee in employees.OrderBy(e => e.SuperiorId))
            {
                int row = 1;
                var superior = employees.FirstOrDefault(e => e.Id == employee.SuperiorId);
                while (superior != null)
                {
                    structure.Add(new EmployeeStructure
                    {
                        EmployeeId = employee.Id,
                        SuperiorId = superior.Id,
                        Row = row
                    });
                    superior = employees.FirstOrDefault(e => e.Id == superior.SuperiorId);
                    row++;
                }
            }

            return structure;
        }

        public int? GetSuperiorRowOfEmployee(List<EmployeeStructure> structure, int employeeId, int superiorId)
        {
            return structure.FirstOrDefault(s => s.EmployeeId == employeeId && s.SuperiorId == superiorId)?.Row;
        }
    }
}