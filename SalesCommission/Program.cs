
using System;



//EMPLOYEE DATA 

string employeeName = "Mona Adel";
decimal basicSalary = 8000m;
decimal grossSales = 210000m;
decimal returnedProducts = 6000m;
decimal monthlyTarget = 120000m;






// VALIDATION 

bool isValid = true;
string errorMessage = "";

//  CALCULATIONS 

if (isValid)
{
    decimal netSales = grossSales - returnedProducts;

    Console.WriteLine(employeeName);
    Console.WriteLine(netSales);
}
else
{
    // Print error message
}

if (basicSalary < 0)
{
    isValid = false;
    errorMessage = "Error: Basic salary cannot be negative.";
}
else if (grossSales < 0)
{
    isValid = false;
    errorMessage = "Error: Gross sales cannot be negative.";
}
else if (returnedProducts < 0)
{
    isValid = false;
    errorMessage = "Error: Returned products value cannot be negative.";
}
else if (returnedProducts > grossSales)
{
    isValid = false;
    errorMessage = "Error: Returned products value cannot exceed gross sales.";
}
else if (monthlyTarget <= 0)
{
    isValid = false;
    errorMessage = "Error: Monthly target must be greater than zero.";
}

decimal performanceBonus;

if (targetAchievement >= 150 && returnRate <= 5)
{
    performanceBonus = 2000m;
}
else
{
    performanceBonus = 0m;
}

string performanceStatus;

if (targetAchievement >= 150)
{
    performanceStatus = "Outstanding";
}
else if (targetAchievement >= 100)
{
    performanceStatus = "Target Achieved";
}
else if (targetAchievement >= 50)
{
    performanceStatus = "Below Target";
}
else
{
    performanceStatus = "Needs Improvement";
}




// ========== REPORT ==========
Console.WriteLine("SALES REPORT");

Console.WriteLine($"Employee Name: {employeeName}");
Console.WriteLine($"Basic Salary: {basicSalary:N2} EGP");

Console.WriteLine($"Gross Sales         : {grossSales:N2} EGP");
Console.WriteLine($"Returned Products   : {returnedProducts:N2} EGP");
Console.WriteLine($"Net Sales           : {netSales:N2} EGP");
Console.WriteLine($"Monthly Target      : {monthlyTarget:N2} EGP");
Console.WriteLine($"Target Achievement  : {targetAchievement:N2}%");

Console.WriteLine($"Performance Bonus : {performanceBonus:N2} EGP");

Console.WriteLine("MONTHLY SALES COMPENSATION REPORT");
Console.WriteLine($"Performance Status : {performanceStatus}");

if (isValid)
{
   

    decimal netSales = grossSales - returnedProducts;




    decimal targetAchievement = (netSales / monthlyTarget) * 100;




    decimal commissionRate;

    if (targetAchievement < 50)
    {
        commissionRate = 0m;
    }
    else if (targetAchievement < 100)
    {
        commissionRate = 0.02m;
    }
    else if (targetAchievement < 150)
    {
        commissionRate = 0.05m;
    }
    else
    {
        commissionRate = 0.08m;
    }

    decimal originalCommission = netSales * commissionRate;




    decimal returnRate;

    if (grossSales == 0)
    {
        returnRate = 0m;
    }
    else
    {
        returnRate = (returnedProducts / grossSales) * 100;
    }



    decimal commissionDeduction;

    decimal returnRate =
        (returnedProducts / grossSales) * 100;

    decimal commissionDeduction;

    if (returnRate > 10)
    {
        commissionDeduction = originalCommission * 0.50m;
    }
    else
    {
        commissionDeduction = 0m;
    }

    decimal finalCompensation = basicSalary + finalCommission + performanceBonus;


    Console.WriteLine($"Final Compensation : {finalCompensation:N2} EGP");

    decimal performanceBonus;

    if (targetAchievement >= 150 && returnRate <= 5)
    {
        performanceBonus = 2000m;
    }
    else
    {
        performanceBonus = 0m;
    }


    

    decimal finalCompensation =
        basicSalary + finalCommission + performanceBonus;


    

    string performanceStatus;

    if (targetAchievement >= 150)
    {
        performanceStatus = "Outstanding";
    }
    else if (targetAchievement >= 100)
    {
        performanceStatus = "Target Achieved";
    }
    else if (targetAchievement >= 50)
    {
        performanceStatus = "Below Target";
    }
    else
    {
        performanceStatus = "Needs Improvement";
    }

   

    Console.WriteLine("");
    Console.WriteLine("       MONTHLY SALES COMPENSATION REPORT");
    Console.WriteLine("");

    Console.WriteLine($"Employee Name                 : {employeeName}");
    Console.WriteLine($"Basic Salary                  : {basicSalary:N2} EGP");

    Console.WriteLine("");

    Console.WriteLine($"Gross Sales                   : {grossSales:N2} EGP");
    Console.WriteLine($"Returned Products             : {returnedProducts:N2} EGP");
    Console.WriteLine($"Net Sales                     : {netSales:N2} EGP");
    Console.WriteLine($"Monthly Target                : {monthlyTarget:N2} EGP");
    Console.WriteLine($"Target Achievement            : {targetAchievement:N2}%");
    Console.WriteLine($"Return Rate                   : {returnRate:N2}%");

    Console.WriteLine("");

    Console.WriteLine($"Commission Rate               : {commissionRate:P0}");
    Console.WriteLine($"Original Commission           : {originalCommission:N2} EGP");
    Console.WriteLine($"Commission Deduction          : {commissionDeduction:N2} EGP");
    Console.WriteLine($"Final Commission              : {finalCommission:N2} EGP");
    Console.WriteLine($"Performance Bonus             : {performanceBonus:N2} EGP");

    Console.WriteLine("");

    Console.WriteLine($"Final Compensation            : {finalCompensation:N2} EGP");
    Console.WriteLine($"Performance Status             : {performanceStatus}");
    Console.WriteLine("SALES COMMISSION REPORT");

    Console.WriteLine(" ");
}
else
{
   

    Console.WriteLine(errorMessage);
}
