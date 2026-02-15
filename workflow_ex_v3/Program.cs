using workflow_ex_v3.bl;
using workflow_ex_v3.services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddScoped<IOperastionsBL, OperationsBL>();
builder.Services.AddScoped<IInterestRateCalculator, InterestRateCalculator>();
builder.Services.AddScoped<ICreditStatusCalculator, CreditStatusCalculator>();
builder.Services.AddScoped<IAccountAgeCalculator, AccountAgeCalculator>();
builder.Services.AddScoped<IFinancialOperationsService, FinancialOperationsServices>();

// if you only test it with swagger so no need to handle CORS
// Swagger/OpenAPI configuration
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

try
{
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseHttpsRedirection();

    app.UseAuthorization();
    
    app.MapControllers(); 
    
    app.Run();
}
catch (Exception ex)
{
    Console.WriteLine($"CRITICAL ERROR: Application failed to start. {ex.Message}");
}