using System;

class Program
{
    static void Main()
    {
        // P01 
        //Console.Write("Enter a number: ");
        //int number = Convert.ToInt32(Console.ReadLine());

        //if (number % 2 == 0)
        //{
        //    Console.WriteLine(number + " is even.");
        //}
        //else
        //{
        //    Console.WriteLine(number + " is odd.");
        //}

        // P02 
        //if (number > 0)
        //{
        //    Console.WriteLine("The number " + number + " is positive.");
        //}
        //else if (number < 0)
        //{
        //    Console.WriteLine("The number " + number + " is negative.");
        //}
        //else
        //{
        //    Console.WriteLine("The number is zero.");
        //}

        // P03
        //Console.Write("Enter age: ");
        //int age = Convert.ToInt32(Console.ReadLine());

        //Console.Write("Enter monthly income: ");
        //double income = Convert.ToDouble(Console.ReadLine());

        //if (age >= 25 && age <= 35 && income > 50000)
        //{
        //    Console.WriteLine("Category: Young Professional");
        //}
        //else if (age >= 36 && age <= 55 && income > 70000)
        //{
        //    Console.WriteLine("Category: Middle-Aged Professional");
        //}
        //else if (age >= 56)
        //{
        //    Console.WriteLine("Category: Senior Citizen");
        //}
        //else
        //{
        //    Console.WriteLine("Category: Other");
        //}

        // P04 
        //Console.Write("Enter score: ");
        //int score = Convert.ToInt32(Console.ReadLine());

        //string result = (score >= 50) ? "Passed" : "Failed";
        //Console.WriteLine(result);

        // P05 
        Console.Write("Enter radius of the circle: ");
        double radius = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Choose an option:");
        Console.WriteLine("A - Compute the area of the circle");
        Console.WriteLine("P - Compute the area of the Perimeter");
        Console.WriteLine("E - Exit");

        Console.Write("Enter your choice: ");
        string choice = Console.ReadLine();

        if (choice == "A" || choice == "a")
        {
            double area = Math.PI * radius * radius;
            Console.WriteLine("the area of the circle is: " + area);
        }
        else if (choice == "P" || choice == "p")
        {
            double perimeter = 2 * Math.PI * radius;
            Console.WriteLine("The perimeter of the circle is: " + perimeter);
        }
        else if (choice == "E" || choice == "e")
        {
            Console.WriteLine("closing the program");
        }
        else
        {
            Console.WriteLine("Invalid choice.");
        }

        Console.WriteLine("Press enter to close");
        Console.ReadLine();

    }
}

