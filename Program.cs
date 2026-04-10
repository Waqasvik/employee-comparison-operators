using System;

// This class defines an Employee entity
class Employee
{
    // Unique employee ID
    public int Id { get; set; }

    // First name of employee
    public string? FirstName { get; set; }

    // Last name of employee
    public string? LastName { get; set; }

    // Overloading equality operator to compare employees using Id
    public static bool operator ==(Employee? e1, Employee? e2)
    {
        // If both references are same, return true
        if (ReferenceEquals(e1, e2))
            return true;

        // If one is null, return false
        if (e1 is null || e2 is null)
            return false;

        // Compare IDs
        return e1.Id == e2.Id;
    }

    // Overloading inequality operator
    public static bool operator !=(Employee? e1, Employee? e2)
    {
        return !(e1 == e2);
    }

    // Override Equals method
    public override bool Equals(object? obj)
    {
        if (obj is Employee other)
        {
            return Id == other.Id;
        }
        return false;
    }

    // Override GetHashCode method
    public override int GetHashCode()
    {
        return Id.GetHashCode();
    }
}

// Main class where execution begins
class Program
{
    static void Main()
    {
        // Creating employee objects
        Employee empA = new Employee
        {
            Id = 5,
            FirstName = "Zara",
            LastName = "Noor"
        };

        Employee empB = new Employee
        {
            Id = 7,
            FirstName = "Usman",
            LastName = "Iqbal"
        };

        // Checking equality
        bool resultEqual = empA == empB;

        // Checking inequality
        bool resultNotEqual = empA != empB;

        // Display results in a slightly different format
        Console.WriteLine("Are both employees equal? " + resultEqual);
        Console.WriteLine("Are both employees different? " + resultNotEqual);
    }
}