using System;
using System.Collections.Generic;

namespace ZadanieRekr1
{
    public class EmployeeRepo
    {
        private readonly List<Employee> _employees;
        private readonly List<EmployeeStructure> _employeeStructure;
        private readonly IEmployeeStructureService _structureService;

        public EmployeeRepo(List<Employee> employees, IEmployeeStructureService structureService)
        {
            _employees = employees;
            _structureService = structureService;
            _employeeStructure = _structureService.FillEmployeesStructure(_employees);
        }

        public List<EmployeeStructure> FillEmployeesStructure()
        {
            return _employeeStructure;
        }

        public int? GetSuperiorRowOfEmployee(int employeeId, int superiorId)
        {
            return _structureService.GetSuperiorRowOfEmployee(_employeeStructure, employeeId, superiorId);
        }
    }
}

