namespace workflow_ex_v3.services;
/// <summary> calculate interest rate (used by operation: interest-rate) </summary>
public interface IInterestRateCalculator
{
    double Calculate(DateOnly effectiveDate);
}