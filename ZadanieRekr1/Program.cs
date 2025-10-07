using ZadanieRekr1;

var employees = new List<Employee> 
{
    new Employee { Id = 1, Name = "Jan Kowalski", SuperiorId = null },
    new Employee { Id = 2, Name = "Kamil Nowak", SuperiorId = 1 },
    new Employee { Id = 3, Name = "Anna Mariacka", SuperiorId = 1 },
    new Employee { Id = 4, Name = "Andrzej Abacki", SuperiorId = 2 },
};

var repo = new EmployeeRepo(employees, new EmployeeStructureService());
repo.FillEmployeesStructure();


Console.WriteLine("Przykładowe wywołania:");
var row1 = repo.GetSuperiorRowOfEmployee(2, 1); // row1 = 1
Console.WriteLine($"row1: {row1}");
var row2 = repo.GetSuperiorRowOfEmployee(4, 3); // row2 = null
Console.WriteLine($"row2: {row2}");
var row3 = repo.GetSuperiorRowOfEmployee(4, 1); // row3 = 2
Console.WriteLine($"row3: {row3}");
var row4 = repo.GetSuperiorRowOfEmployee(5, 1); // row4 = 1
Console.WriteLine($"row4: {row4}");

Console.ReadLine();
