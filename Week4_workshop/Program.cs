using System;
using Week4_workshop;

class Program
{
    static void Main (string[] args)
    {
        // student 1
        Student s1 = new Student();
        s1.name = "Sanjay Karki";
        s1.age = 15;
        s1.grade = 9;

        // display student 1 details
        Console.WriteLine("===Student 1===");
        Console.WriteLine("Name: " + s1.name);
        Console.WriteLine("Age: " +s1.age);
        Console.WriteLine("Grade: " + s1.grade);

        // student 2
        Student s2 = new Student();
        s2.name = "Asutosh Basnet";
        s2.age = 18;
        s2.grade = 11;

        // display student 2 details
        Console.WriteLine("\n===Student 2===");
        Console.WriteLine("Name: " + s2.name);
        Console.WriteLine("Age: " + s2.age);
        Console.WriteLine("Grade: " + s2.grade);

        // display static data
        Console.WriteLine("\nSchool Name: " + Student.schoolName);

        // object of calculator
        Calculator obj = new Calculator();

        // welcome message
        obj.PrintWelcome();

        // calling add method
        int sum = obj.Add(12, 5);

        // calling multiply method
        int multiply = obj.Multiply(12);

        // display results of calculator
        Console.WriteLine("Addition results: " + sum);
        Console.WriteLine("Multiplication results: " + multiply);

        // creating ParameterDemo Object
        ParameterDemo demo = new ParameterDemo();

        // calling ref increase method
        int value = 20;
        demo.Increase(ref value);
        Console.WriteLine("\nValue after Increase: " + value);

        // calling fulname out parameter
        demo.GetFullName(out string myFullName);
        Console.WriteLine("Full Name: " +  myFullName);

        // calling params method
        int totalSum = demo.SumAll(5, 10, 15, 20);
        Console.WriteLine("Sum of all numbers: " + totalSum);

        // creating object of default constructor
        Players p1 = new Players();

        // assigning value 
        p1.playerName = "Anish Shakya";
        p1.level = 1;
        p1.health = 50;

        // displaying player 1
        Console.WriteLine("\n===Player 1 (Default Constructor)===");
        Console.WriteLine("Name: " + p1.playerName);
        Console.WriteLine("Level: " + p1.level);
        Console.WriteLine("Health: " + p1.health);

        // creating object for parameterized constructor
        Players p2 = new Players("Kunden Chaudary", 5, 60);

        // displaying player 2
        Console.WriteLine("\n===Player 2 (Parameterized Constructor)===");
        Console.WriteLine("Name: " + p2.playerName);
        Console.WriteLine("Level: " + p2.level);
        Console.WriteLine("Health: " + p2.health);

        // enum 
        Console.Write("\nEnter a day: ");
        string inputDay = Console.ReadLine().Trim().ToLower();

        DayType dayType;

        if (inputDay == "friday" || inputDay == "saturday")
        {
            dayType = DayType.Weekend;
        }
        else
        {
            dayType = DayType.Weekday;
        }
        Console.WriteLine("It is " + dayType);

        // book record
        // First Book object
        Book book1 = new Book("Harry Potter", "J.K. Rowling", 999.99);

        // Create another object using 'with' expression
        Book book2 = book1 with
        {
            title = "The Hobbit",
            price = 799.50
        };

        // Print book1
        Console.WriteLine("\n===Book 1===");
        Console.WriteLine(book1);

        // Deconstruct book2
        var (title, author, price) = book2;

        Console.WriteLine("\n===Book 2 (Deconstructed)===");
        Console.WriteLine("Title: " + title);
        Console.WriteLine("Author: " + author);
        Console.WriteLine("Price: " + price);
    }
}