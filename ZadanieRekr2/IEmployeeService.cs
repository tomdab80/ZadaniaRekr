using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZadanieRekr2
{
    public interface IEmployeeService
    {
        IEnumerable<Employee> GetEmployees();
        IEnumerable<Vacation> GetVacations();
        IEnumerable<VacationPackage> GetVacationPackages();
        List<Employee> GetEmployeesWithVacation(string team, int year);
        Dictionary<Employee, int> GetEmployeesWithUsedVacationDays();
        int CountFreeDaysForEmployee(Employee employee, List<Vacation> vacations, VacationPackage vacationPackage);
        bool IfEmployeeCanRequestVacation(Employee employee, List<Vacation> vacations, VacationPackage vacationPackage);
        List<Team> GetTeamsWithNoVacationInYear(int year);
    }

}
