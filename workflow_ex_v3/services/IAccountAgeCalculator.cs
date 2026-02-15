namespace workflow_ex_v3.services;

public interface IAccountAgeCalculator
{
    TimeSpan Calculate(long accountNumber);
}