using Xunit;
using Moq;
using System.Collections.Generic;
using workflow_ex_v3.bl;
using workflow_ex_v3.models;
using workflow_ex_v3.services; // Adjust namespace to match your IService

public class OperationsBLTests
{
    private readonly Mock<IFinancialOperationsService> _mockFinService;
    private readonly OperationsBL _bl;

    public OperationsBLTests()
    {
        _mockFinService = new Mock<IFinancialOperationsService>();
        _bl = new OperationsBL(_mockFinService.Object);
    }

    [Fact]
    public void Calculate_ShouldStop_WhenAmountExceeds2000()
    {
        Account account = new Account()
        {
            AccountNumber = 1111,
            InitialAmount = 1000
        };
        
        _mockFinService.Setup(s => s.ApplyInterestRate(It.IsAny<int>()))
                       .Returns((int amount) => amount * (3));

        var ops = new List<Operation>
        {
            new Operation { 
                Id = 1, 
                OperationName = "interest-rate",
                NextIdIfOutputIsLessThan = 1, // DANGEROUS LOOP: Points back to itself!
                NextIdIfOutputIsGreaterThan = 0 
            }
        };

        // --- ACT ---
        // 1950 * 3 = 3000. This hits the >= 2000 stopping condition.
        // If the logic works, it should return 3000 immediately and NOT loop forever.
        double result = _bl.CalculateFinalAmount(ops, account);
        
        Assert.Equal(3000, result);
    }
    
    [Fact]
    public void Calculate_ShouldStop_WhenAmountBelowZero()
    {
        Account account = new Account()
        {
            AccountNumber = 1111,
            InitialAmount = -1
        };
        

        var ops = new List<Operation>
        {
            new Operation { 
                Id = 1, 
                OperationName = "interest-rate",
                NextIdIfOutputIsLessThan = 1, // DANGEROUS LOOP: Points back to itself!
                NextIdIfOutputIsGreaterThan = 0 
            }
        };
        double result = _bl.CalculateFinalAmount(ops, account);
        
        Assert.Equal(-1, result);
    }

    [Fact]
    public void Calculate_ShouldStop_WhenLeafNodeReached()
    {
        Account account = new Account()
        {
            AccountNumber = 1111,
            InitialAmount = 100
        };

        _mockFinService.Setup(s => s.ApplyHolidayDiscount(It.IsAny<int>()))
                       .Returns(100); // Does nothing

        var ops = new List<Operation>
        {
            new Operation { 
                Id = 1, 
                OperationName = "holiday-discount", 
                NextIdIfOutputIsLessThan = 0,    // STOP
                NextIdIfOutputIsGreaterThan = 0  // STOP
            }
        };

        // --- ACT ---
        double result = _bl.CalculateFinalAmount(ops, account);

        // --- ASSERT ---
        Assert.Equal(100, result);
    }
}