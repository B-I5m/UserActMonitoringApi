using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Quartz;
using Serilog;
using UserActMonitoringApi.AutoMapper;
using UserActMonitoringApi.Data;
using UserActMonitoringApi.Middleware;
using UserActMonitoringApi.Services;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File("logs/app-.log", rollingInterval: RollingInterval.Day)
    .CreateLogger();

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog();
builder.WebHost.UseUrls("http://localhost:5000");

builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);

builder.Services.AddAutoMapper(typeof(UserActivityProfile));


builder.Services.AddSwaggerGen();


builder.Services.AddMemoryCache();


builder.Services.AddQuartz();
builder.Services.AddQuartzHostedService(opt => opt.WaitForJobsToComplete = true);


var connection = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(conf => conf.UseNpgsql(connection));


builder.Services.AddScoped<IUserActivityService, UserActivityService>();
builder.Services.AddScoped<IActivityTypeService, ActivityTypeService>();


var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<UserActivityMiddleware>();

app.MapControllers();


using var scope = app.Services.CreateScope();
await using var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
await dbContext.Database.MigrateAsync(); 


var schedulerFactory = app.Services.GetRequiredService<ISchedulerFactory>();
var scheduler = await schedulerFactory.GetScheduler();

var job = JobBuilder.Create<ActivityAnalysisJob>()
    .WithIdentity("UserActivityAnalysisJob")
    .Build();

var trigger = TriggerBuilder.Create()
    .WithIdentity("UserActivityAnalysisTrigger")
    .WithSimpleSchedule(s => s.WithIntervalInMinutes(1).RepeatForever()) // каждая минута для теста
    .ForJob(job)
    .Build();

await scheduler.ScheduleJob(job, trigger);


app.Run();

