using workflow_ex_v3.models;

namespace workflow_ex_v3.bl;

public interface IOperastionsBL
{
    double CalculateFinalAmount(List<Operation> operations, Account account);
}