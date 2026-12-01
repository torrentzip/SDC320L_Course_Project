// Torren Moore
// Date: 11/25/2026
// SDC320L Course Project - Week 2 Demo
// File: TattooArtist.cs
// Purpose: TattooArtist is a commission employee. It demonstrates inheritance
//          by deriving from Employee, and polymorphism by overriding the pay
//          methods that Employee requires through the IPayable interface.

using System;

/// <summary>
/// TattooArtist is a COMMISSION employee. It inherits from Employee.
/// </summary>
public class TattooArtist : Employee
{
    private decimal weeklySales;
    private decimal commissionRate; // for example 0.60 means the artist keeps 60%

    public TattooArtist(int id, string firstName, string lastName,
        ContactInfo contact, decimal weeklySales, decimal commissionRate)
        : base(id, firstName, lastName, contact)
    {
        this.weeklySales = weeklySales;
        this.commissionRate = commissionRate;
    }

    public decimal WeeklySales
    {
        get { return weeklySales; }
        set { weeklySales = value; }
    }

    public decimal CommissionRate
    {
        get { return commissionRate; }
        set { commissionRate = value; }
    }

    public override string EmployeeType
    {
        get { return "Commission"; }
    }

    // POLYMORPHISM: the commission version of CalculateWeeklyPay.
    // Pay is a percentage of the week's sales.
    public override decimal CalculateWeeklyPay()
    {
        return weeklySales * commissionRate;
    }

    // POLYMORPHISM: the commission version of GetPayDetails
    public override string GetPayDetails()
    {
        return "Commission: " + weeklySales.ToString("C") + " in sales x "
            + (commissionRate * 100).ToString("0.##") + "% commission";
    }

    public override string ToString()
    {
        return base.ToString() + Environment.NewLine
            + "    Weekly sales: " + weeklySales.ToString("C")
            + ", Commission rate: " + (commissionRate * 100).ToString("0.##") + "%";
    }
}
