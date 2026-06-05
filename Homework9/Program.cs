// Ask the user for a comma-separated list of first names (no spaces).
// Split the string into a string array.
// Loop through the array and print "Hello <name>" to the console for each person.

string firstNames;

Console.Write("Please enter a comma-separated list of first names: ");
firstNames = Console.ReadLine();

List<string> names = new();
names = firstNames.Split(',').ToList();

for (int i = 0; i < names.Count; i++)
{
    Console.WriteLine($"Hello {names[i]}");
}