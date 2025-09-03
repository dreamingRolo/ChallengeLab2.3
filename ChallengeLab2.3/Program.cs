/*
Write a C# Sharp program that takes a number and a width also a number, as input and then 
displays a triangle of that width, using that number.
Test Data
Enter a number: 6
Enter the desired width: 6
Expected Output:
666666
66666
6666
666
66
6
*/

Console.WriteLine("Enter a character for the pyramid: ");
string pyramidVariable = Console.ReadLine();

Console.WriteLine("Enter the desired width");
//int width = Convert.ToInt32(Console.ReadLine());
if (!int.TryParse(Console.ReadLine(), out int width) || width <= 0)
{
    Console.WriteLine("Invalid, please enter a positive number.");
    return;
}

for (int i = width; i >= 1; i--)
{
    for (int j = 0; j < i; j++)
    {
        Console.Write(pyramidVariable);
    }
    Console.WriteLine();
}