namespace workflow_ex_v3.services;

public interface IFinancialOperationsService
{
    double ApplyHolidayDiscount(double amount);
    double ApplyInterestRate(double amount);
    double ApplyCreditStatus(double amount, int accountNumber);
    double ApplyAccountAge(double amount, int accountNumber);
}