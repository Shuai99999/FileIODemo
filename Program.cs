// See https://aka.ms/new-console-template for more information
using FileIODemo;

string filePath = @"C:\vscodeC#\FileIODemo\text.txt";

List<string> lines = new List<string>();
List<Person> people = new List<Person>();

lines = File.ReadAllLines(filePath).ToList();
foreach (string line in lines)
{
    string[] items = line.Split(',');
    Person p = new Person(items[0], items[1], items[2]);
    people.Add(p);
}

List<string> outContents = new List<string>();

foreach (Person p in people)
{
    Console.WriteLine(p);
    outContents.Add(p.ToString());
}

string outFile = @"C:\vscodeC#\FileIODemo\outFile.txt";
File.WriteAllLines(outFile, outContents);
