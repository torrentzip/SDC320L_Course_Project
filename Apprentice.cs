// Torren Moore
// Date: 11/25/2026
// SDC320L Course Project - Week 2 Demo
// File: Apprentice.cs
// Purpose: Apprentice is an hourly employee. It demonstrates inheritance by
//          deriving from Employee, and polymorphism by overriding the pay
//          methods that Employee requires through the IPayable interface.

using System;

/// <summary>
/// Apprentice is an HOURLY employee. It inherits from Employee.
/// </summary>
public class Apprentice : Employee
{
    private decimal hourlyRate;
    private decimal hoursWorked;

    public Apprentice(int id, string firstName, string lastName,
        ContactInfo contact, decimal hourlyRate, decimal hoursWorked)
        : base(id, firstName, lastName, contact)
    {
        this.hourlyRate = hourlyRate;
        this.hoursWorked = hoursWorked;
    }

    public decimal HourlyRate
    {
        get { return hourlyRate; }
        set { hourlyRate = value; }
    }

    public decimal HoursWorked
    {
        get { return hoursWorked; }
        set { hoursWorked = value; }
    }

    public override string EmployeeType
    {
        get { return "Hourly"; }
    }

    // POLYMORPHISM: the hourly version of CalculateWeeklyPay.
    // Time and a half for any hours over 40 in a week.
    public override decimal CalculateWeeklyPay()
    {
        if (hoursWorked <= 40)
        {
            return hourlyRate * hoursWorked;
        }
        decimal overtimeHours = hoursWorked - 40;
        return (hourlyRate * 40) + (overtimeHours * hourlyRate * 1.5m);
    }

    // POLYMORPHISM: the hourly version of GetPayDetails
    public override string GetPayDetails()
    {
        if (hoursWorked <= 40)
        {
            return "Hourly: " + hoursWorked + " hours at " + hourlyRate.ToString("C");
        }
        decimal overtimeHours = hoursWorked - 40;
        decimal overtimeRate = hourlyRate * 1.5m;
        return "Hourly: 40 regular hours at " + hourlyRate.ToString("C")
            + " + " + overtimeHours + " overtime hours at " + overtimeRate.ToString("C");
    }

    public override string ToString()
    {
        return base.ToString() + Environment.NewLine
            + "    Rate: " + hourlyRate.ToString("C") + "/hr, Hours: " + hoursWorked;
    }
}
