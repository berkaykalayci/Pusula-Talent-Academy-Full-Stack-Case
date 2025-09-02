using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

public class EmployeeFilterResult
{
    public List<string> Names { get; set; } = new List<string>();
    public decimal TotalSalary { get; set; }
    public decimal AverageSalary { get; set; }
    public decimal MinSalary { get; set; }
    public decimal MaxSalary { get; set; }
    public int Count { get; set; }
}

public static class EmployeeFilter
{
    private const int MinAge = 25;
    private const int MaxAge = 40;
    private const decimal MinSalary = 5000m;
    private const decimal MaxSalary = 9000m;
    private static readonly DateTime MinHireDate = new DateTime(2017, 12, 31);
    private static readonly string[] ValidDepartments = { "IT", "Finance" };
    
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public static string FilterEmployees(IEnumerable<(string Name, int Age, string Department, decimal Salary, DateTime HireDate)> employees)
    {
        if (employees == null)
        {
            return SerializeEmptyResult();
        }

        var filteredEmployees = ApplyFilters(employees);
        var result = CalculateResults(filteredEmployees);
        return JsonSerializer.Serialize(result, JsonOptions);
    }

    private static string SerializeEmptyResult()
    {
        return JsonSerializer.Serialize(new EmployeeFilterResult(), JsonOptions);
    }

    private static List<(string Name, int Age, string Department, decimal Salary, DateTime HireDate)> ApplyFilters(
        IEnumerable<(string Name, int Age, string Department, decimal Salary, DateTime HireDate)> employees)
    {
        return employees.Where(MeetsFilterCriteria).ToList();
    }

    private static bool MeetsFilterCriteria((string Name, int Age, string Department, decimal Salary, DateTime HireDate) employee)
    {
        return IsAgeInRange(employee.Age) &&
               IsValidDepartment(employee.Department) &&
               IsSalaryInRange(employee.Salary) &&
               IsHireDateValid(employee.HireDate);
    }

    private static bool IsAgeInRange(int age)
    {
        return age >= MinAge && age <= MaxAge;
    }

    private static bool IsValidDepartment(string department)
    {
        return ValidDepartments.Contains(department);
    }

    private static bool IsSalaryInRange(decimal salary)
    {
        return salary >= MinSalary && salary <= MaxSalary;
    }

    private static bool IsHireDateValid(DateTime hireDate)
    {
        return hireDate >= MinHireDate;
    }

    private static EmployeeFilterResult CalculateResults(
        List<(string Name, int Age, string Department, decimal Salary, DateTime HireDate)> filteredEmployees)
    {
        var result = new EmployeeFilterResult
        {
            Names = GetSortedNames(filteredEmployees),
            Count = filteredEmployees.Count
        };

        if (result.Count > 0)
        {
            CalculateSalaryStatistics(filteredEmployees, result);
        }

        return result;
    }

    private static List<string> GetSortedNames(
        List<(string Name, int Age, string Department, decimal Salary, DateTime HireDate)> employees)
    {
        return employees
            .OrderByDescending(emp => emp.Name.Length)
            .ThenBy(emp => emp.Name)
            .Select(emp => emp.Name)
            .ToList();
    }

    private static void CalculateSalaryStatistics(
        List<(string Name, int Age, string Department, decimal Salary, DateTime HireDate)> employees,
        EmployeeFilterResult result)
    {
        result.TotalSalary = employees.Sum(emp => emp.Salary);
        result.AverageSalary = result.TotalSalary / result.Count;
        result.MinSalary = employees.Min(emp => emp.Salary);
        result.MaxSalary = employees.Max(emp => emp.Salary);
    }
}
