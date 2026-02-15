using Microsoft.AspNetCore.Mvc;
using workflow_ex_v3.bl;
using workflow_ex_v3.DTOs.Request;
using workflow_ex_v3.dtos.response;

namespace workflow_ex_v3.Controllers;
[Route("api/[controller]")] 
[ApiController]
public class CalculationsController : ControllerBase
{
    private readonly IOperastionsBL _operastionsBL;
    public CalculationsController( IOperastionsBL operationsBL)
    {
        _operastionsBL = operationsBL;
    }

    [HttpPost]

    public async Task<IActionResult> CalcAmount([FromBody] CalcAmountDTOReq request)
    {
        CalcAmountDTORes res = new CalcAmountDTORes();
        
        if (request.Steps.Count == 0)
        {
            return BadRequest("No steps");
        }
        if (request.Account.AccountNumber == 0)
        {
            return  BadRequest("No account");
        }
        if (request.Account.InitialAmount == 0)
        {
            return BadRequest("No initial amount");
        }
        
        res.NewAmount = _operastionsBL.CalculateFinalAmount(request.Steps, request.Account);
        return Ok(res);
    }
}