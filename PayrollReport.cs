// Torren Moore
// Date: 11/25/2026
// SDC320L Course Project - Week 2 Demo
// File: PayrollReport.cs
// Purpose: PayrollReport builds and prints the weekly payroll. It only knows
//          about the IPayable interface, so it can total the pay for any mix of
//          employee types without knowing which type each one is. This is the
//          main demonstration of POLYMORPHISM.

using System;
using System.Collections.Generic;

public class PayrollReport
{
    // The report holds a list of the INTERFACE type, not a specific class
    private List<IPayable> payables = new List<IPayable>();

    // Accepts anything that implements IPayable
    public void Add(IPayable payable)
    {
        payables.Add(payable);
    }

    // Adds up the weekly pay for everyone on the report
    public decimal GetTotal()
    {
        decimal total = 0m;
        foreach (IPayable payable in payables)
        {
            // POLYMORPHISM: the same call runs a different version of the
            // method depending on whether the object is a ShopManager,
            // Apprentice, or TattooArtist
            total += payable.CalculateWeeklyPay();
        }
        return total;
    }

    // Prints one entry per payee, then the total
    public void Print()
    {
        Console.WriteLine("----- WEEKLY PAYROLL REPORT -----");
        foreach (IPayable payable in payables)
        {
            // POLYMORPHISM: same calls, different results for each object
            Console.WriteLine(payable.PayeeName + ": "
                + payable.CalculateWeeklyPay().ToString("C"));
            Console.WriteLine("    " + payable.GetPayDetails());
        }
        Console.WriteLine(new string('-', 31));
        Console.WriteLine("Total weekly payroll: " + GetTotal().ToString("C"));
    }
}
