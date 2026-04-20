using EMS.PayrollService.Application.Commands;
using EMS.PayrollService.Application.Consumers;
using EMS.PayrollService.Domain.Repositories;
using EMS.PayrollService.Infrastructure.Data;
using EMS.PayrollService.Infrastructure.Repositories;
using EMS.EventBus;
using MassTransit;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 1. DbContext Setup
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<PayrollDbContext>(options =>
    options.UseSqlServer(connectionString));

// 2. DI Setup
builder.Services.AddScoped<IPayrollRepository, PayrollRepository>();

// 3. MediatR Setup
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CalculateSalaryCommand).Assembly));

// 4. MassTransit RabbitMQ Setup (Commented out due to licensing - uncomment when you have a license)
/*
var rabbitSection = builder.Configuration.GetSection("RabbitMQ");
builder.Services.Configure<RabbitMqSettings>(rabbitSection);
var rabbitSettings = rabbitSection.Get<RabbitMqSettings>() ?? new RabbitMqSettings();

builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<EmployeeCreatedConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(rabbitSettings.Host, h =>
        {
            h.Username(rabbitSettings.Username);
            h.Password(rabbitSettings.Password);
        });
        
        cfg.ReceiveEndpoint("payroll-employee-created-queue", e =>
        {
            e.ConfigureConsumer<EmployeeCreatedConsumer>(context);
        });

        cfg.ConfigureEndpoints(context);
    });
});
*/

var app = builder.Build();

// Automatically apply EF Core migrations at startup
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<PayrollDbContext>();
    dbContext.Database.Migrate();
}

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
