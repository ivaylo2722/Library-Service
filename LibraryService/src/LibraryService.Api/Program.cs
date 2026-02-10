using LibraryService.Application;
using LibraryService.Infrastructure;
using LibraryService.Infrastructure.Options;
using LibraryService.Infrastructure.Mongo;
using MongoDB.Driver;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<MongoSettings>(builder.Configuration.GetSection(MongoSettings.SectionName));
var mongoSettings = builder.Configuration.GetSection(MongoSettings.SectionName).Get<MongoSettings>()!;
builder.Services.AddSingleton<IMongoClient>(_ => new MongoClient(mongoSettings.ConnectionString));

// Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateLogger();

builder.Host.UseSerilog();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// N-tier registrations
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// HealthChecks (Mongo)
var mongoConnectionString = builder.Configuration.GetSection(MongoSettings.SectionName).GetValue<string>("ConnectionString");
builder.Services
    .AddHealthChecks()
    .AddMongoDb(mongoConnectionString!, name: "mongo");

var app = builder.Build();

// Initialize MongoDB database
using (var scope = app.Services.CreateScope())
{
    var dbInitializer = scope.ServiceProvider.GetRequiredService<DbInitializer>();
    await dbInitializer.InitializeAsync();
}

app.UseSerilogRequestLogging();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();
