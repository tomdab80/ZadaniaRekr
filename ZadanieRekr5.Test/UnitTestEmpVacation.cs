using ZadanieRekr2;

namespace ZadanieRekr5.Test
{
    public class UnitTestEmpVacation
    {
        [Fact]
        public void employee_can_request_vacation()
        {
            // Przygotowanie danych testowych - wykorzystany urlop: 5 dni
            var employee = new Employee { Id = 1, Name = "Jan Kowalski", TeamId = 1, VacationPackageId = 1 };
            List<Vacation> vacations =
            [
                new Vacation { Id = 5, EmployeeId = 1, DateSince = new DateTime(2025, 8, 1), DateUntil = new DateTime(2025, 8, 5), NumberOfHours =  8 * 5, IsPartialVacation = false }
            ];
            var vacationPackage = new VacationPackage { Id = 8, Name = "Standard 2025", GrantedDays = 26, Year = 2025 };

            // Act
            var canRequest = new EmployeeService(new MyDbContext()).IfEmployeeCanRequestVacation(employee, vacations, vacationPackage);

            // Asercja
            Assert.True(canRequest);
        }

        [Fact]
        public void employee_cant_request_vacation()
        {
            // Przygotowanie danych testowych - wykorzystany urlop: 26 dni (pe³ny pakiet)
            var employee = new Employee { Id = 1, Name = "Jan Kowalski", TeamId = 1, VacationPackageId = 1 };
            List<Vacation> vacations =
            [
                new Vacation { Id = 5, EmployeeId = 1, DateSince = new DateTime(2025, 8, 1), DateUntil = new DateTime(2025, 8, 26), NumberOfHours = 26 * 8, IsPartialVacation = false }
            ];
            var vacationPackage = new VacationPackage { Id = 7, Name = "Standard 2025", GrantedDays = 26, Year = 2025 };

            // Act
            var canRequest = new EmployeeService(null).IfEmployeeCanRequestVacation(employee, vacations, vacationPackage);

            // Asercja
            Assert.False(canRequest);
        }
    }
}