using workflow_ex_v3.enums;

namespace workflow_ex_v3.services;
/// <summary> calculate credit status of account (used by operation: credit-status) </summary>
public interface ICreditStatusCalculator
{
    CreditStatus Calculate(long accountNumber);
}