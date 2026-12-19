// ========== EMPLOYEE DATA ==========

string employeeName = "Mona Adel";
decimal basicSalary = 8000m;
decimal grossSales = 210000m;
decimal returnedProducts = 6000m;
decimal monthlyTarget = 120000m;

// ========== VALIDATION ==========

bool isValid = true;
string errorMessage = "";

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

if (isValid)
{
    // ========== CALCULATIONS ==========

    decimal netSales = grossSales - returnedProducts;
    decimal achievement = netSales / monthlyTarget * 100m;

    decimal commissionRate;

    if (achievement >= 150m)
    {
        commissionRate = 0.08m;
    }
    else if (achievement >= 100m)
    {
        commissionRate = 0.05m;
    }
    else if (achievement >= 50m)
    {
        commissionRate = 0.02m;
    }
    else
    {
        commissionRate = 0m;
    }

    decimal originalCommission = netSales * commissionRate;
    decimal returnRate = ( grossSales == 0m ) ? 0m : returnedProducts / grossSales * 100m ;
    decimal commissionDeduction = 0m;

    if (returnRate > 10m)
    {
        commissionDeduction = originalCommission * 0.50m;
    }

    decimal finalCommission = originalCommission - commissionDeduction;
    decimal performanceBonus = 0m;

    if (achievement >= 150m && returnRate <= 5m)
    {
        performanceBonus = 2000m;
    }
    
    decimal finalCompensation = basicSalary + finalCommission + performanceBonus;
    
    // ========== REPORT ==========

    Console.WriteLine("==================================================");
    Console.WriteLine("        MONTHLY SALES COMPENSATION REPORT         ");
    Console.WriteLine("==================================================");

    Console.WriteLine($"{"Employee Name",-30}: {employeeName}");
    Console.WriteLine($"{"Basic Salary",-30}: {basicSalary:N2} EGP");
    
    Console.WriteLine("--------------------------------------------------");

    Console.WriteLine($"{"Gross Sales",-30}: {grossSales:N2} EGP");
    Console.WriteLine($"{"Returned Products",-30}: {returnedProducts:N2} EGP");
    Console.WriteLine($"{"Net Sales",-30}: {netSales:N2} EGP");
    Console.WriteLine($"{"Monthly Target",-30}: {monthlyTarget:N2} EGP");
    Console.WriteLine($"{"Target Achievement",-30}: {achievement:N2}%");
    Console.WriteLine($"{"Return Rate",-30}: {returnRate:N2}%");

    Console.WriteLine("--------------------------------------------------");

    Console.WriteLine($"{"Commission Rate",-30}: {commissionRate * 100m:0}%");
    Console.WriteLine($"{"Original Commission",-30}: {originalCommission:N2} EGP");
    Console.WriteLine($"{"Commission Deduction",-30}: {commissionDeduction:N2} EGP");
    Console.WriteLine($"{"Final Commission",-30}: {finalCommission:N2} EGP");
    Console.WriteLine($"{"Performance Bonus",-30}: {performanceBonus:N2} EGP");
    
    Console.WriteLine("--------------------------------------------------");

    Console.WriteLine($"{"Final Compensation",-30}: {finalCompensation:N2} EGP");
    
    string performanceStatus;

    if (achievement >= 150m)
    {
        performanceStatus = "Outstanding";
    }
    else if (achievement >= 100m)
    {
        performanceStatus = "Target Achieved";
    }
    else if (achievement >= 50m)
    {
        performanceStatus = "Below Target";
    }
    else
    {
        performanceStatus = "Needs Improvement";
    }

    Console.WriteLine($"{"Performance Status",-30}: {performanceStatus}");

    Console.WriteLine("==================================================");
    
}
else
{
    Console.WriteLine(errorMessage);
}