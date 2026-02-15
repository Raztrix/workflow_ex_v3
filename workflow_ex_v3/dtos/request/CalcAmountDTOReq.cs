using workflow_ex_v3.models;

namespace workflow_ex_v3.DTOs.Request;

public class CalcAmountDTOReq
{
    public Account Account { get; set; }
    public List<Operation> Steps { get; set; }
}