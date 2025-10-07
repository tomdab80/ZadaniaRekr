using System;
using System.Collections.Generic;
using System.Linq;

namespace ZadanieRekr2
{
    public class EmployeeService : IEmployeeService
    {
        private readonly MyDbContext _context;

        public EmployeeService(MyDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Employee> GetEmployees() => _context.Employees;

        public List<Employee> GetEmployeesWithVacation(string team, int year)
        {
            return [.. _context.Employees.Where(e => e.Team.Name == team && e.Vacations.Any(v => v.DateSince.Year == year || v.DateUntil.Year == year))];
        }

        public Dictionary<Employee, int> GetEmployeesWithUsedVacationDays()
        {
            return _context.Employees
                .Select(e => new
                {
                    Employee = e,
                    UsedDays = e.Vacations
                        .Where(v => v.DateSince < DateTime.Now && v.DateUntil < DateTime.Now)
                        .Where(v => v.DateSince.Year == DateTime.Now.Year && v.DateUntil.Year == DateTime.Now.Year)
                        .Sum(v => (v.DateUntil - v.DateSince).Days + 1)
                })
                .ToDictionary(e => e.Employee, e => e.UsedDays);
        }

        public int CountFreeDaysForEmployee(Employee employee, List<Vacation> vacations, VacationPackage vacationPackage)
        {
            if (employee == null || vacations == null || vacationPackage == null)
                return 0;
            int totalGrantedDays = vacationPackage.GrantedDays;
            int usedDays = vacations
                .Where(v => v.DateSince >= new DateTime(vacationPackage.Year, 1, 1) && v.DateSince <= new DateTime(vacationPackage.Year, 12, 31, 23, 59, 59))
                .Where(v => v.DateUntil < DateTime.Now)
                .Sum(v => v.NumberOfHours / 8);
            return totalGrantedDays - usedDays;
        }

        public bool IfEmployeeCanRequestVacation(Employee employee, List<Vacation> vacations, VacationPackage vacationPackage)
        {
            if (employee == null || vacations == null || vacationPackage == null)
                return false;
            return CountFreeDaysForEmployee(employee, vacations, vacationPackage) > 0;
        }

        public List<Team> GetTeamsWithNoVacationInYear(int year)
        {
            return [.. _context.Teams.Where(t => t.Employees.All(e => e.Vacations.All(v => v.DateSince.Year != year && v.DateUntil.Year != year)))];
        }

        public IEnumerable<Vacation> GetVacations()
        {
            return _context.Vacations;
        }

        public IEnumerable<VacationPackage> GetVacationPackages()
        {
            return _context.VacationPackages;
        }
    }
}
