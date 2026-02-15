namespace workflow_ex_v3.models;

public class Operation
{
    public int Id { get; set; }
    public string? OperationName { get; set; }
    public int NextIdIfOutputIsLessThan { get; set; }
    public int NextIdIfOutputIsGreaterThan { get; set; }
}