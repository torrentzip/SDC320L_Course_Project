// Torren Moore
// Date: 12/09/2026
// SDC320L Course Project - Week 3 Demo
// File: Program.cs
// Purpose: Runs the Inkwell Studio Staff Manager demo for Project Week 3. It
//          shows a welcome message, creates sample employees, and lets the user
//          display them, run reports, and see a paystub. It demonstrates
//          ABSTRACTION (abstract Employee and Report classes), CONSTRUCTORS
//          (menu option 6 builds objects with every constructor), and ACCESS
//          SPECIFIERS (private data and helpers, public only where needed).

using System;
using System.Collections.Generic;

public class Program
{
    // ACCESS SPECIFIER: private static. Only Program uses the staff list.
    // The list holds every employee as the abstract base type Employee.
    private static List<Employee> staff = new List<Employee>();

    public static void Main(string[] args)
    {
        ShowWelcome();
        LoadSampleStaff();

        // Keep running until the user chooses to quit
        bool running = true;
        while (running)
        {
            ShowMenu();
            string choice = (Console.ReadLine() ?? "").Trim();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    ShowAllStaff();
                    break;
                case "2":
                    ShowOneEmployee();
                    break;
                case "3":
                    RunPayrollReport();
                    break;
                case "4":
                    ShowStaffDirectory();
                    break;
                case "5":
                    ShowPaystub();
                    break;
                case "6":
                    RunConstructorDemo();
                    break;
                case "0":
                    running = false;
                    break;
                default:
                    Console.WriteLine("Sorry, that is not a menu option. Please try again.");
                    break;
            }
            Console.WriteLine();
        }

        Console.WriteLine("Thanks for using Inkwell Studio Staff Manager. Goodbye!");
    }

    // Shows the project week, title, name, and basic instructions
    private static void ShowWelcome()
    {
        Console.WriteLine("==================================================");
        Console.WriteLine(" PROJECT WEEK 3");
        Console.WriteLine(" Abstraction, Constructors, and Access Specifiers");
        Console.WriteLine(" Inkwell Studio Staff Manager");
        Console.WriteLine(" By Torren Moore");
        Console.WriteLine("==================================================");
        Console.WriteLine();
        Console.WriteLine("Welcome to Inkwell Studio! This program keeps track of the");
        Console.WriteLine("people who work at the shop and works out their weekly pay.");
        Console.WriteLine();
        Console.WriteLine("How to use it:");
        Console.WriteLine("  - Type the number of a menu option and press Enter.");
        Console.WriteLine("  - Choose 5 to see a paystub, or 6 to see the constructors in action.");
        Console.WriteLine("  - Choose 0 at any time to quit.");
        Console.WriteLine();
    }

    private static void ShowMenu()
    {
        Console.WriteLine("----- MAIN MENU -----");
        Console.WriteLine("1. View all employees");
        Console.WriteLine("2. View one employee by ID");
        Console.WriteLine("3. Run payroll report");
        Console.WriteLine("4. Show staff directory");
        Console.WriteLine("5. Show a paystub");
        Console.WriteLine("6. Constructor demo");
        Console.WriteLine("0. Quit");
        Console.Write("Enter your choice: ");
    }

    // Creates one employee of each type with realistic information.
    // CONSTRUCTORS: these use the full constructor of each class.
    // INHERITANCE: ShopManager, Apprentice, and TattooArtist are all Employees.
    // COMPOSITION: each one is given its own ContactInfo object.
    private static void LoadSampleStaff()
    {
        staff.Add(new ShopManager(
            1, "Dana", "Brooks",
            new ContactInfo("757-555-0101", "dana@inkwell.example", "Norfolk"),
            62400m));

        staff.Add(new Apprentice(
            2, "Marcus", "Reed",
            new ContactInfo("757-555-0102", "marcus@inkwell.example", "Chesapeake"),
            15m, 44m));

        staff.Add(new TattooArtist(
            3, "Priya", "Nair",
            new ContactInfo("757-555-0103", "priya@inkwell.example", "Virginia Beach"),
            2500m, 0.60m));
    }

    // Prints every employee in a table
    private static void ShowAllStaff()
    {
        Console.WriteLine("{0,-4}{1,-18}{2,-12}{3,12}", "ID", "Name", "Type", "Weekly Pay");
        Console.WriteLine(new string('-', 46));
        foreach (Employee e in staff)
        {
            // ABSTRACTION + POLYMORPHISM: Program only knows these are Employees.
            // Each object runs its own version of CalculateWeeklyPay.
            Console.WriteLine("{0,-4}{1,-18}{2,-12}{3,12}",
                e.Id, e.FullName, e.EmployeeType, e.CalculateWeeklyPay().ToString("C"));
        }
    }

    // Asks for an ID and prints that employee's full details
    private static void ShowOneEmployee()
    {
        Employee e = AskForEmployee();
        if (e != null)
        {
            // ToString shows the details, including the ContactInfo object that
            // is composed inside the Employee
            Console.WriteLine(e);
        }
    }

    // Asks for an ID and prints that employee's paystub
    private static void ShowPaystub()
    {
        Employee e = AskForEmployee();
        if (e != null)
        {
            // ABSTRACTION: GetPaystub is written once in Employee, yet each
            // type of employee fills in its own duties and pay details
            Console.WriteLine(e.GetPaystub());
        }
    }

    // ACCESS SPECIFIER: private helper shared by options 2 and 5. Asks for an
    // ID and returns the matching employee, or null if there isn't one (after
    // printing a message that explains why).
    private static Employee AskForEmployee()
    {
        Console.Write("Enter the employee ID: ");
        string input = (Console.ReadLine() ?? "").Trim();
        Console.WriteLine();

        int id;
        if (!int.TryParse(input, out id))
        {
            Console.WriteLine("Please enter a whole number for the ID.");
            return null;
        }

        foreach (Employee e in staff)
        {
            if (e.Id == id)
            {
                return e;
            }
        }

        Console.WriteLine("No employee was found with ID " + id + ".");
        return null;
    }

    // Builds the payroll report using the IPayable INTERFACE
    private static void RunPayrollReport()
    {
        PayrollReport report = new PayrollReport();

        // INTERFACE: each Employee is added as an IPayable
        foreach (Employee e in staff)
        {
            report.Add(e);
        }

        // ABSTRACTION: Print comes from the abstract Report class
        report.Print();
    }

    // Builds the staff directory, the second report that extends Report
    private static void ShowStaffDirectory()
    {
        StaffDirectoryReport directory = new StaffDirectoryReport(staff);
        directory.Print();
    }

    // Shows the different ways each class can be constructed.
    // These demo employees are NOT added to the staff list.
    private static void RunConstructorDemo()
    {
        Console.WriteLine("----- CONSTRUCTOR DEMO -----");
        Console.WriteLine("Each class has more than one constructor. Here is each one in use.");
        Console.WriteLine();

        // ContactInfo constructors: default, partial, full, and copy
        ContactInfo empty = new ContactInfo();
        ContactInfo partial = new ContactInfo("757-555-0110", "jules@inkwell.example");
        ContactInfo full = new ContactInfo("757-555-0111", "ray@inkwell.example", "Norfolk");
        ContactInfo copy = new ContactInfo(full);
        Console.WriteLine("ContactInfo default constructor:  " + empty);
        Console.WriteLine("ContactInfo partial constructor:  " + partial);
        Console.WriteLine("ContactInfo full constructor:     " + full);
        Console.WriteLine("ContactInfo copy constructor:     " + copy);
        Console.WriteLine();

        // ShopManager constructors
        ShowDemoLine("ShopManager with contact and salary", new ShopManager(
            10, "Lena", "Cho", full, 70200m));
        ShowDemoLine("ShopManager with no contact info", new ShopManager(
            11, "Omar", "Webb", 48000m));
        ShowDemoLine("ShopManager with default salary", new ShopManager(
            12, "Ray", "Kim", full));

        // Apprentice constructors
        ShowDemoLine("Apprentice with rate and hours", new Apprentice(
            13, "Jules", "Park", partial, 16m, 30m));
        ShowDemoLine("Apprentice with rate, no hours", new Apprentice(
            14, "Tess", "Ortiz", partial, 15.5m));
        ShowDemoLine("Apprentice new hire (name only)", new Apprentice(
            15, "Ivy", "Lane"));

        // TattooArtist constructors
        ShowDemoLine("TattooArtist with sales and rate", new TattooArtist(
            16, "Jo", "Lee", full, 1800m, 0.65m));
        ShowDemoLine("TattooArtist with default rate", new TattooArtist(
            17, "Sam", "Diaz", full, 1800m));
        ShowDemoLine("TattooArtist new artist", new TattooArtist(
            18, "Nia", "Cole", full));
        Console.WriteLine();

        // The constructors also check their data. Bad data is rejected.
        Console.WriteLine("Constructors reject bad data:");
        try
        {
            new TattooArtist(19, "Bad", "Rate", full, 1000m, 1.5m);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine("  Rejected: " + ex.Message);
        }
        try
        {
            new Apprentice(20, "", "Blank");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine("  Rejected: " + ex.Message);
        }
    }

    // ACCESS SPECIFIER: private helper that prints one line for the constructor demo
    private static void ShowDemoLine(string label, Employee e)
    {
        Console.WriteLine(label + ":");
        Console.WriteLine("    " + e.FullName + " | " + e.GetPayDetails()
            + " | Weekly pay: " + e.CalculateWeeklyPay().ToString("C"));
    }
}
