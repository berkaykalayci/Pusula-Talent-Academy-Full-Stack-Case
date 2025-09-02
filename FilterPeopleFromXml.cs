using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using System.Text.Json;

public class PersonFilterResult
{
    public List<string> Names { get; set; } = new List<string>();
    public int TotalSalary { get; set; }
    public int AverageSalary { get; set; }
    public int MaxSalary { get; set; }
    public int Count { get; set; }
}

public class Person
{
    public string Name { get; set; } = "";
    public int Age { get; set; }
    public string Department { get; set; } = "";
    public int Salary { get; set; }
    public DateTime HireDate { get; set; }
}

public static class XmlPersonFilter
{
    private const int MinAge = 30;
    private const string TargetDepartment = "IT";
    private const int MinSalary = 5000;
    private static readonly DateTime MaxHireDate = new DateTime(2019, 1, 1);
    
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public static string FilterPeopleFromXml(string xmlData)
    {
        if (string.IsNullOrEmpty(xmlData))
        {
            return SerializeEmptyResult();
        }

        try
        {
            var people = ParseXmlData(xmlData);
            var filteredPeople = ApplyFilters(people);
            var result = CalculateResults(filteredPeople);
            return JsonSerializer.Serialize(result, JsonOptions);
        }
        catch (Exception)
        {
            return SerializeEmptyResult();
        }
    }

    private static string SerializeEmptyResult()
    {
        return JsonSerializer.Serialize(new PersonFilterResult(), JsonOptions);
    }

    private static List<Person> ParseXmlData(string xmlData)
    {
        var doc = XDocument.Parse(xmlData);
        return doc.Descendants("Person")
                  .Select(CreatePersonFromElement)
                  .ToList();
    }

    private static Person CreatePersonFromElement(XElement personElement)
    {
        return new Person
        {
            Name = GetElementValue(personElement, "Name"),
            Age = ParseIntValue(personElement, "Age"),
            Department = GetElementValue(personElement, "Department"),
            Salary = ParseIntValue(personElement, "Salary"),
            HireDate = ParseDateTimeValue(personElement, "HireDate")
        };
    }

    private static string GetElementValue(XElement element, string elementName)
    {
        return element.Element(elementName)?.Value ?? "";
    }

    private static int ParseIntValue(XElement element, string elementName)
    {
        return int.TryParse(GetElementValue(element, elementName), out int value) ? value : 0;
    }

    private static DateTime ParseDateTimeValue(XElement element, string elementName)
    {
        return DateTime.TryParse(GetElementValue(element, elementName), out DateTime value) ? value : DateTime.MinValue;
    }

    private static List<Person> ApplyFilters(List<Person> people)
    {
        return people.Where(MeetsFilterCriteria).ToList();
    }

    private static bool MeetsFilterCriteria(Person person)
    {
        return person.Age > MinAge &&
               person.Department == TargetDepartment &&
               person.Salary > MinSalary &&
               person.HireDate < MaxHireDate;
    }

    private static PersonFilterResult CalculateResults(List<Person> filteredPeople)
    {
        var result = new PersonFilterResult
        {
            Names = filteredPeople.Select(p => p.Name).OrderBy(name => name).ToList(),
            TotalSalary = filteredPeople.Sum(p => p.Salary),
            Count = filteredPeople.Count
        };

        if (result.Count > 0)
        {
            result.AverageSalary = result.TotalSalary / result.Count;
            result.MaxSalary = filteredPeople.Max(p => p.Salary);
        }

        return result;
    }
}
