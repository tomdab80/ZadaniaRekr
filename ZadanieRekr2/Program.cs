using Microsoft.EntityFrameworkCore;
using System.Net;
using ZadanieRekr2;

var Zad2Service = new EmployeeService(new MyDbContext());

// 2. a) zwraca listę wszystkich pracowników z zespołu o nazwie “.NET”, którzy mają conajmniej jeden wniosek urlopowy w 2019 roku.
var employeesInDotNetWithVacation2019 = Zad2Service.GetEmployeesWithVacation(".NET", 2019);

if (employeesInDotNetWithVacation2019?.Count > 0)
{
    Console.WriteLine("2. a) Pracownicy z zespołu .NET z wnioskiem urlopowym w 2019 roku:");
    foreach (var em in employeesInDotNetWithVacation2019)
    {
        Console.WriteLine($"- {em.Name}");
    }
}
else
{
    Console.WriteLine("Brak pracowników z zespołu .NET z wnioskiem urlopowym w 2019 roku.");
}
Console.WriteLine();
Console.ReadLine();

// 2. b) zwraca listę pracowników wraz z liczbą dni urlopowych zużytych w bieżącym roku ( za
// dni zużyte uznajemy wszystkie dni we wnioskach urlopowych które są w całości datą przeszłą).
var employeesWithUsedVacationDays = Zad2Service.GetEmployeesWithUsedVacationDays();
if (employeesWithUsedVacationDays?.Count > 0)
{
    Console.WriteLine("2. b) Pracownicy wraz z liczbą dni urlopowych zużytych w bieżącym roku:");
    foreach (var item in employeesWithUsedVacationDays)
    {
        Console.WriteLine($"- {item.Key.Name}: {item.Value} dni");
    }
}
else
{
    Console.WriteLine("Brak pracowników z zużytymi dniami urlopowymi w bieżącym roku.");
}
Console.WriteLine();
Console.ReadLine();

// 2. c) zwraca listę zespołów w których pracownicy nie złożyli jeszcze żadnego dnia urlopowego w 2019 roku
var teamsWithNoVacationIn2019 = Zad2Service.GetTeamsWithNoVacationInYear(2019);
if (teamsWithNoVacationIn2019?.Count > 0)
{
    Console.WriteLine("2. c) Zespoły, w których pracownicy nie złożyli żadnego dnia urlopowego w 2019 roku:");
    foreach (var team in teamsWithNoVacationIn2019)
    {
        Console.WriteLine($"- {team.Name}");
    }
}
else
{
    Console.WriteLine("Brak zespołów, w których pracownicy nie złożyli żadnego dnia urlopowego w 2019 roku.");
}
Console.WriteLine();
Console.ReadLine();

// 3. odczytanie wolnych dni w bieżącym roku
int year = 2025;
var emp = Zad2Service.GetEmployees().FirstOrDefault(e => e.Name.Equals("Jan Kowalski"));
var vapa = Zad2Service.GetVacationPackages().FirstOrDefault(vp => vp.Year == year);
var days = Zad2Service.CountFreeDaysForEmployee(emp, [.. Zad2Service.GetVacations()], vapa);

Console.WriteLine("3. Ilość dni do wykorzystania urlopu dla pracownika " + emp.Name + " w roku " + year + " : " + days);
Console.WriteLine();
Console.ReadLine();

// 4. sprawdzenie czy pracownik może złożyć wniosek urlopowy
bool canRequest = Zad2Service.IfEmployeeCanRequestVacation(emp, [.. Zad2Service.GetVacations()], vapa);
Console.WriteLine("4. Czy pracownik " + emp.Name + " może złożyć wniosek urlopowy w roku " + year + " : " + (canRequest ? "TAK" : "NIE"));
Console.WriteLine();
Console.ReadLine();
