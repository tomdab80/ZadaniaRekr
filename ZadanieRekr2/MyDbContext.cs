using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.InMemory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace ZadanieRekr2
{

    public class MyDbContext : DbContext
    {
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Team> Teams { get; set; }
        public DbSet<Vacation> Vacations { get; set; }
        public DbSet<VacationPackage> VacationPackages { get; set; }

        public MyDbContext()
        {
            #region inicjalizacja danych
            Teams?.AddRange(
            new Team { Id = 1, Name = ".NET" },
            new Team { Id = 2, Name = "Java" }
            );

            VacationPackages?.AddRange(
                new VacationPackage { Id = 1, Name = "Standard 2019", GrantedDays = 26, Year = 2019 },
                new VacationPackage { Id = 2, Name = "Standard 2020", GrantedDays = 26, Year = 2020 },
                new VacationPackage { Id = 3, Name = "Standard 2021", GrantedDays = 26, Year = 2021 },
                new VacationPackage { Id = 4, Name = "Standard 2022", GrantedDays = 26, Year = 2022 },
                new VacationPackage { Id = 5, Name = "Standard 2023", GrantedDays = 26, Year = 2023 },
                new VacationPackage { Id = 6, Name = "Standard 2024", GrantedDays = 26, Year = 2024 },
                new VacationPackage { Id = 7, Name = "Standard 2025", GrantedDays = 26, Year = 2025 }
            );

            Employees?.AddRange(
                new Employee { Id = 1, Name = "Jan Kowalski", TeamId = 1, VacationPackageId = 1 },
                new Employee { Id = 2, Name = "Kamil Nowak", TeamId = 1, VacationPackageId = 1 },
                new Employee { Id = 3, Name = "Anna Mariacka", TeamId = 2, VacationPackageId = 2 }
            );

            Vacations?.AddRange(
                new Vacation { Id = 1, EmployeeId = 1, DateSince = new DateTime(2019, 7, 1), DateUntil = new DateTime(2019, 7, 5), NumberOfHours = 40, IsPartialVacation = false },
                new Vacation { Id = 2, EmployeeId = 1, DateSince = new DateTime(2020, 1, 10), DateUntil = new DateTime(2020, 1, 12), NumberOfHours = 24, IsPartialVacation = false },
                new Vacation { Id = 3, EmployeeId = 2, DateSince = new DateTime(2019, 9, 15), DateUntil = new DateTime(2019, 9, 20), NumberOfHours = 40, IsPartialVacation = false },
                new Vacation { Id = 4, EmployeeId = 1, DateSince = new DateTime(2025, 7, 1), DateUntil = new DateTime(2025, 7, 4), NumberOfHours = 32, IsPartialVacation = false },
                new Vacation { Id = 5, EmployeeId = 1, DateSince = new DateTime(2025, 8, 1), DateUntil = new DateTime(2025, 8, 4), NumberOfHours = 32, IsPartialVacation = false }
            );

            SaveChanges();
            #endregion
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseInMemoryDatabase("CompanyDatabase");
        }
    }
}
