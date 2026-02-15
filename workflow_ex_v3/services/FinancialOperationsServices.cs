using workflow_ex_v3.enums;

namespace workflow_ex_v3.services;

public class FinancialOperationsServices : IFinancialOperationsService
{
    private readonly IInterestRateCalculator _interestRateCalculator;
    private readonly ICreditStatusCalculator _creditStatusCalculator;
    private readonly IAccountAgeCalculator _accountAgeCalculator;

    public FinancialOperationsServices(
        IInterestRateCalculator interestRateCalculator,
        ICreditStatusCalculator creditStatusCalculator,
        IAccountAgeCalculator accountAgeCalculator)
    {
        _interestRateCalculator = interestRateCalculator;
        _creditStatusCalculator = creditStatusCalculator;
        _accountAgeCalculator = accountAgeCalculator;
    }
    
    public double ApplyHolidayDiscount(double amount)
    {
        // Rule: If current month is September (9), give 5% discount.
        if (DateTime.Now.Month == 9)
        {
            // Multiplier 0.95 reduces value by 5%
            return amount * 0.95; 
        }
        return amount;
    }

    public double ApplyInterestRate(double amount)
    {
        // Rule: Get rate (0 to 1) and add it as percentage.
        var today = DateOnly.FromDateTime(DateTime.Now);
        double rate = _interestRateCalculator.Calculate(today);

        // Example: If rate is 0.05, we multiply by 1.05
        return amount * (1 + rate);
    }

    public double ApplyCreditStatus(double amount, int accountNumber)
    {
        // Rule: Good = -2%, Bad = +2%, None = No Change
        var status = _creditStatusCalculator.Calculate(accountNumber);

        return status switch
        {
            CreditStatus.Good => amount * 0.98, // Discount 2%
            CreditStatus.Bad  => amount * 1.02, // Add 2%
            _                 => amount         // Do nothing
        };
    }

    public double ApplyAccountAge(double amount, int accountNumber)
    {
        // Rule: If older than 3 years, give 10% discount.
        TimeSpan age = _accountAgeCalculator.Calculate(accountNumber);
            
        // 365 days * 3 years = 1095 days
        if (age.TotalDays > (365 * 3))
        {
            return amount * 0.90; // Discount 10%
        }
        return amount;
    }
}