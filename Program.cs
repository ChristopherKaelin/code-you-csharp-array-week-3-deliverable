Console.WriteLine("\n==========");

/*  Deliverables
    For this week, write a console application that does the following
    - Initializes and populates an array with a series of values. It can be an array of anything - just make sure it has more than 2 or 3 values.
    - Uses a ForEach loop to iterate over those values and display them to the console.
********************  */
string[] disneyCharacters = new string[] {
  "Olaf", "Elsa", "Kristoff", "Maui", "Moana", "Hei Hei", "Mulan", "Li Shing", "Mushu"
};
bool userSelectedAvailable = false;

Console.WriteLine("Enter your favorite Disney character");
var userCharacter = Console.ReadLine();

Console.WriteLine("\nHere is the list of available characters:");
foreach (string character in disneyCharacters)
{
  Console.Write($"{character}");
  if (userCharacter == character)
  {
    Console.WriteLine(" <-- Your favorite character. Nice choice!");
    userSelectedAvailable = true;
  }
  else
  {
    Console.WriteLine("");
  }
}

if (!userSelectedAvailable)
{
  Console.WriteLine($"\nSorry, {userCharacter} is not in the list of available characters.");
}

Console.WriteLine("==========\n");