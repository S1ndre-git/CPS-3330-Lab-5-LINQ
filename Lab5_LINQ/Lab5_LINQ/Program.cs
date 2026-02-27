using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
static void PrintArray(IEnumerable<int> arr, string message)
{
    Console.WriteLine(message);
    foreach (var element in arr)
        Console.Write($"{element} ");
    Console.WriteLine("\n");
}


int[] array = { 1,3,0,6,2,3,9 }; 

var filteredArray =
    from element in array
    where element < 7
    select element;

PrintArray(filteredArray, "All values less than 7:");

//Task2
int threshold = 3;  

var filteredArray2 =
    from element in array
    where element >= threshold
    select element;

PrintArray(filteredArray2, $"All values >= {threshold}:");

// Task3
IEnumerable<int> filteredArray3 = array.Where(element => element < 7);

filteredArray3
    .ToList()
    .ForEach(element => Console.WriteLine(element));

Console.WriteLine("\n");


// Task4
var filteredArray4 = array.Where(x => x >= threshold);

filteredArray4
    .ToList()
    .ForEach(x => Console.WriteLine(x));
Console.WriteLine("\n");

//Task5
var orderedFilteredArray =
    from element in array
    where element < 7
    orderby element
    select element;

PrintArray(orderedFilteredArray, "All values less than 7 and sorted:");
Console.WriteLine("\n");

//Task6
var orderedFilteredArrayDesc =
    from element in array
    where element < 7
    orderby element descending
    select element;

PrintArray(orderedFilteredArrayDesc, "All values less than 7 and sorted DESC:");




//Task7
StudentInfo[] students =
{
    new StudentInfo { ID = 1, Name = "Alice", GPA = 3.5 },
    new StudentInfo { ID = 2, Name = "Bob", GPA = 3.8 },
    new StudentInfo { ID = 3, Name = "Charlie", GPA = 3.2 },
    new StudentInfo { ID = 4, Name = "David", GPA = 3.8 }
};
var sortedStudents =
    from student in students
    orderby student.GPA
    select student;

Console.WriteLine("\nStudents sorted by GPA (ascending):");

foreach (var s in sortedStudents)
{
    Console.WriteLine($"{s.Name} - {s.GPA}");
}


// Task8
var sortedStudents2 =
    from student in students
    orderby student.GPA, student.Name
    select student;

Console.WriteLine("\nStudents sorted by GPA then Name:");

foreach (var s in sortedStudents2)
{
    Console.WriteLine($"{s.Name} - {s.GPA}");
}


// Task9
var filteredStudents =
    from student in students
    where student.GPA > 3.5
    orderby student.GPA
    select student;

Console.WriteLine("\nStudents with GPA > 3.5 sorted by GPA:");

foreach (var s in filteredStudents)
{
    Console.WriteLine($"{s.Name} - {s.GPA}");
}

// Task10
List<StudentInfo> studentList = students.ToList();
Console.WriteLine("\nTotal number of students:");
Console.WriteLine(studentList.Count());

Console.WriteLine("\nIs there any student with GPA > 3.9?");
Console.WriteLine(studentList.Any(s => s.GPA > 3.9));

Console.WriteLine("\nFirst student:");
Console.WriteLine(studentList.First().Name);

Console.WriteLine("\nLast student:");
Console.WriteLine(studentList.Last().Name);

// Task11
var distinctGPAs =
    (from student in students
     select student.GPA)
    .Distinct();

Console.WriteLine("\nDistinct GPAs:");

foreach (var g in distinctGPAs)
{
    Console.WriteLine(g);
}

// Task12
var nameAndGPA =
    from student in students
    select new
    {
        student.Name,
        student.GPA
    };

Console.WriteLine("\nName and GPA only:");

foreach (var s in nameAndGPA)
{
    Console.WriteLine($"{s.Name} - {s.GPA}");
}

// Task13
var highScoreStudents =
    from student in students
    let score = student.GPA * 25
    where score >= 90
    select new
    {
        student.Name,
        student.GPA,
        Score = score
    };

Console.WriteLine("\nStudents with converted score >= 90:");

foreach (var s in highScoreStudents)
{
    Console.WriteLine($"{s.Name} - GPA:{s.GPA} - Score:{s.Score}");
}

// Task14
XDocument xmlDoc =
    new XDocument(
        new XElement("Students",
            from student in students
            select new XElement("Student",
                new XElement("Name", student.Name),
                new XElement("GPA", student.GPA)
            )
        )
    );

Console.WriteLine("\nGenerated XML:");
Console.WriteLine(xmlDoc);

// Task15
var highGPAFromXml =
    from student in xmlDoc.Descendants("Student")
    where double.Parse(student.Element("GPA").Value) > 3.5
    select student;

Console.WriteLine("\nStudents from XML with GPA > 3.5:");

foreach (var s in highGPAFromXml)
{
    Console.WriteLine(s.Element("Name").Value + " - " +
                      s.Element("GPA").Value);
}

// Task16
Console.WriteLine("\n==================== Task16 ====================\n");
var namesFromXml =
    from student in xmlDoc.Descendants("Student")
    select student.Element("Name")!.Value;

Console.WriteLine("\nAll student names from XML:");

foreach (var name in namesFromXml)
{
    Console.WriteLine(name);
}

// Task17
Console.WriteLine("\n==================== Task17 ====================\n");

string json = Newtonsoft.Json.JsonConvert.SerializeObject(students, Newtonsoft.Json.Formatting.Indented);

Console.WriteLine("Generated JSON:");
Console.WriteLine(json);

// Task18
Console.WriteLine("\n==================== Task18 ====================\n");

var studentsFromJson =
    Newtonsoft.Json.JsonConvert.DeserializeObject<List<StudentInfo>>(json);

var highGPAFromJson =
    from student in studentsFromJson
    where student.GPA > 3.5
    select student;

Console.WriteLine("Students from JSON with GPA > 3.5:");

foreach (var s in highGPAFromJson)
{
    Console.WriteLine($"{s.Name} - {s.GPA}");
}

// Task19
Console.WriteLine("\n==================== Task19 ====================\n");

Func<StudentInfo, double> convertScore = s => s.GPA * 25;

Console.WriteLine("Converted scores using Func:");

foreach (var s in students)
{
    Console.WriteLine($"{s.Name} -> {convertScore(s)}");
}

// Task20
Console.WriteLine("\n==================== Task20 ====================\n");

double totalGPA = students.Aggregate(0.0, (sum, s) => sum + s.GPA);
double avgGPA = totalGPA / students.Count();

Console.WriteLine($"Average GPA (using Aggregate): {avgGPA}");
public class StudentInfo
{
    public int ID { get; set; }
    public string Name { get; set; }
    public double GPA { get; set; }
}

