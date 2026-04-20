using EMS.AttendanceService.Application.Commands;
using EMS.AttendanceService.Application.Consumers;
using EMS.AttendanceService.Domain.Repositories;
using EMS.AttendanceService.Infrastructure.Data;
using EMS.AttendanceService.Infrastructure.Repositories;
using EMS.EventBus;
using MassTransit;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 1. DbContext Setup
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AttendanceDbContext>(options =>
    options.UseSqlServer(connectionString));

// 2. DI Setup
builder.Services.AddScoped<IAttendanceRepository, AttendanceRepository>();

// 3. MediatR Setup
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CheckInCommand).Assembly));

// 4. MassTransit RabbitMQ Setup (Commented out due to licensing - uncomment when you have a license)
/*
var rabbitSection = builder.Configuration.GetSection("RabbitMQ");
builder.Services.Configure<RabbitMqSettings>(rabbitSection);
var rabbitSettings = rabbitSection.Get<RabbitMqSettings>() ?? new RabbitMqSettings();

builder.Services.AddMassTransit(x =>
{
    // Add Event Consumers
    x.AddConsumer<EmployeeCreatedConsumer>();
    x.AddConsumer<LeaveApprovedConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(rabbitSettings.Host, h =>
        {
            h.Username(rabbitSettings.Username);
            h.Password(rabbitSettings.Password);
        });
        
        // Configure endpoint for the Consumer
        cfg.ReceiveEndpoint("attendance-employee-created-queue", e =>
        {
            e.ConfigureConsumer<EmployeeCreatedConsumer>(context);
        });

        cfg.ReceiveEndpoint("attendance-leave-approved-queue", e =>
        {
            e.ConfigureConsumer<LeaveApprovedConsumer>(context);
        });

        cfg.ConfigureEndpoints(context);
    });
});
*/

var app = builder.Build();

// Automatically apply EF Core migrations at startup
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AttendanceDbContext>();
    dbContext.Database.Migrate();
}

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
