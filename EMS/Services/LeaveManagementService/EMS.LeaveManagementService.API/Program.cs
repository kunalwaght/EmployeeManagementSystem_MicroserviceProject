using EMS.LeaveManagementService.Application.Commands;
using EMS.LeaveManagementService.Domain.Repositories;
using EMS.LeaveManagementService.Infrastructure.Data;
using EMS.LeaveManagementService.Infrastructure.Repositories;
using EMS.EventBus;
using MassTransit;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 1. DbContext Setup
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<LeaveManagementDbContext>(options =>
    options.UseSqlServer(connectionString));

// 2. DI Setup
builder.Services.AddScoped<ILeaveRequestRepository, LeaveRequestRepository>();

// 3. MediatR Setup
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(SubmitLeaveRequestCommand).Assembly));

// 4. MassTransit RabbitMQ Setup (Commented out due to licensing - uncomment when you have a license)
/*
var rabbitSection = builder.Configuration.GetSection("RabbitMQ");
builder.Services.Configure<RabbitMqSettings>(rabbitSection);
var rabbitSettings = rabbitSection.Get<RabbitMqSettings>() ?? new RabbitMqSettings();

builder.Services.AddMassTransit(x =>
{
    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(rabbitSettings.Host, h =>
        {
            h.Username(rabbitSettings.Username);
            h.Password(rabbitSettings.Password);
        });
        
        cfg.ConfigureEndpoints(context);
    });
});
*/

var app = builder.Build();

// Automatically apply EF Core migrations at startup
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<LeaveManagementDbContext>();
    dbContext.Database.Migrate();
}

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
