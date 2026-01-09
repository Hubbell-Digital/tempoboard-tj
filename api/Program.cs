using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SAP.Middleware.Connector;
using Serilog;
using System.Runtime.InteropServices;


var builder = WebApplication.CreateBuilder(args);

//Ilogger
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .CreateLogger();

builder.Host.UseSerilog();

// Add services to the container.
var sapConfig = builder.Configuration.GetSection("Sap");



var rfcParams = new RfcConfigParameters
{
    { RfcConfigParameters.Name, sapConfig["Name"] },
    { RfcConfigParameters.AppServerHost, sapConfig["AppServerHost"] },
    { RfcConfigParameters.SystemNumber, sapConfig["SystemNumber"] },
    { RfcConfigParameters.Client, sapConfig["Client"] },
    { RfcConfigParameters.User, sapConfig["User"] },
    { RfcConfigParameters.Password, sapConfig["Password"] },
    { RfcConfigParameters.Language, sapConfig["Language"] },
    { RfcConfigParameters.PoolSize, sapConfig["PoolSize"] }
};

//Register the SAP destinity has Singleton
builder.Services.AddSingleton(RfcDestinationManager.GetDestination(rfcParams));
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

//Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

try
{
    app.Run();
}

finally
{
    Log.CloseAndFlush();
}




