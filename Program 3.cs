using System;
using System.Collections.Generic;

namespace Attendance_Recorde;

public static class Program
{
    public static void Main()
    {

        List<string> names = new List<string>();
        string input;

        Console.WriteLine("Enter student names (type 'done' to finish):");

        while (true)
        {
            Console.Write("Name: ");
            input = Console.ReadLine();

            if (input.ToLower() == "done") // Stop if user types "done"
                break;

            names.Add(input.ToUpper()); // Store in uppercase
        }

        Console.WriteLine("\nStudents Present (Uppercase):");
        foreach (string name in names)
        {
            Console.WriteLine(name);
        }

        // Count names starting with 'A'
        int countA = 0;
        foreach (string name in names)
        {
            if (name.StartsWith("A"))
                countA++;
        }

        Console.WriteLine($"\nNumber of names starting with 'A': {countA}");
    }
}


