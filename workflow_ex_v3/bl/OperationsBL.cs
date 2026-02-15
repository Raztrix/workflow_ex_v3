using workflow_ex_v3.models;
using workflow_ex_v3.services;

namespace workflow_ex_v3.bl;

public class OperationsBL : IOperastionsBL
{
    private readonly IFinancialOperationsService _financialOperationsService;

    public OperationsBL(IFinancialOperationsService financialOperationsService)
    {
        _financialOperationsService = financialOperationsService;
    }
    public double CalculateFinalAmount(List<Operation> operations, Account account)
    {
        double finalAmount = account.InitialAmount;
        finalAmount = ProcessOperation(operations[0].Id, finalAmount, operations, account.AccountNumber);
        return finalAmount;
    }
    
    private double ProcessOperation(int currentOpId, double currentAmount, List<Operation> allOperations, int accountNumber)
    {
        var currOperation = allOperations.FirstOrDefault(op => op.Id == currentOpId);
        
        if (currOperation is null) return currentAmount;
        
        double finalAmount = CalculateFinalAmountSteps(currentAmount, accountNumber, currOperation.OperationName);
        
        if (finalAmount >= 2000 || 
            finalAmount <= 0 || 
            (currOperation.NextIdIfOutputIsGreaterThan == 0 && currOperation.NextIdIfOutputIsLessThan == 0))
        {
            return finalAmount;
        }
        
        int nextId = 0;
        
        if (finalAmount < 1000)
        {
            nextId = currOperation.NextIdIfOutputIsLessThan;
        }
        else if (finalAmount >= 10000)
        {
            nextId = currOperation.NextIdIfOutputIsGreaterThan;
        }
        
        return ProcessOperation(nextId, finalAmount, allOperations, accountNumber);
    }

    private double CalculateFinalAmountSteps(double amount, int accountNumber, string operationName)
    {
        switch (operationName)
        {
            case "holiday-discount":
                amount = _financialOperationsService.ApplyHolidayDiscount(amount);
                break;
            case "credit-status":
                amount = _financialOperationsService.ApplyCreditStatus(amount, accountNumber);
                break;
            case  "account-age":
                amount = _financialOperationsService.ApplyAccountAge(amount, accountNumber);
                break;
            case  "interest-rate":
                amount = _financialOperationsService.ApplyInterestRate(amount);
                break;
        }
        
        return Math.Round(amount, 2);
    }
}