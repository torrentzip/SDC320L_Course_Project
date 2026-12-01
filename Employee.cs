// Torren Moore
// Date: 11/25/2026
// SDC320L Course Project - Week 2 Demo
// File: Employee.cs
// Purpose: Employee is the abstract base class for all studio employees. It
//          demonstrates inheritance (as the parent class), composition (it
//          contains a ContactInfo object), and it IMPLEMENTS the IPayable
//          interface so every kind of employee can be paid.

using System;

/// <summary>
/// Employee is the BASE class for ShopManager, Apprentice, and TattooArtist.
/// It is abstract, so you can't create a plain Employee.
/// INTERFACE: Employee implements IPayable (see the colon after the class name).
/// COMPOSITION: an Employee has a ContactInfo object.
/// </summary>
public abstract class Employee : IPayable
{
    // Private fields
    private int id;
    private string firstName;
    private string lastName;
    private ContactInfo contact; // composition: Employee "has a" ContactInfo

    // Constructor: derived classes call this using ": base(...)"
    public Employee(int id, string firstName, string lastName, ContactInfo contact)
    {
        this.id = id;
        this.firstName = firstName;
        this.lastName = lastName;
        this.contact = contact;
    }

    // Public properties
    public int Id
    {
        get { return id; }
    }

    public string FirstName
    {
        get { return firstName; }
        set { firstName = value; }
    }

    public string LastName
    {
        get { return lastName; }
        set { lastName = value; }
    }

    public string FullName
    {
        get { return firstName + " " + lastName; }
    }

    public ContactInfo Contact
    {
        get { return contact; }
        set { contact = value; }
    }

    // INTERFACE: this property is required by IPayable
    public string PayeeName
    {
        get { return FullName; }
    }

    // Each derived class must say what type it is (Salaried, Hourly, Commission)
    public abstract string EmployeeType { get; }

    // INTERFACE + POLYMORPHISM: IPayable requires these two methods. They are
    // abstract here, so each derived class MUST override them with its own rule.
    public abstract decimal CalculateWeeklyPay();

    public abstract string GetPayDetails();

    // Text shown whenever an employee is printed
    public override string ToString()
    {
        return "[" + id + "] " + FullName + " (" + EmployeeType + ")" + Environment.NewLine
            + "    Contact: " + contact + Environment.NewLine
            + "    Weekly pay: " + CalculateWeeklyPay().ToString("C");
    }
}
