using Microsoft.EntityFrameworkCore;
using rut_fitness_club.net.api;
using rut_fitness_club.net.database;
using rut_fitness_club.net.dto;
using rut_fitness_club.net.interfaces;
using rut_fitness_club.net.services;

/*
 * =============================================================================
 * RUT FITNESS CLUB — учебный ASP.NET Core Minimal API проект
 * =============================================================================
 *
 * Предметная область:
 * - клиенты фитнес-клуба;
 * - тренеры;
 * - физические RFID-браслеты;
 * - клиентские и служебные тарифы;
 * - договоры доступа;
 * - посещения через турникет: check-in / checkout;
 * - групповые тренировки и записи на них;
 * - бесплатная заморозка клиентского абонемента до 7 дней.
 *
 * Архитектура проекта соответствует учебному примеру rut-shop.net:
 * - model      : доменные сущности;
 * - dto        : request/response контракты API;
 * - database   : EF Core DbContext + PostgreSQL;
 * - services   : бизнес-логика;
 * - interfaces : контракты сервисов;
 * - api        : endpoint-модули Minimal API.
 */
var builder = WebApplication.CreateBuilder(args);

// -----------------------------------------------------------------------------
// SWAGGER / OPENAPI
// -----------------------------------------------------------------------------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "RUT Fitness Club API",
        Version = "v1",
        Description = "Учебный API фитнес-клуба: клиенты, тренеры, браслеты, абонементы, турникет, тренировки."
    });
});

// -----------------------------------------------------------------------------
// DATABASE (EF Core + PostgreSQL)
// -----------------------------------------------------------------------------
var connectionString = builder.Configuration.GetConnectionString("Postgres")
    ?? throw new InvalidOperationException("Не найдена строка подключения ConnectionStrings:Postgres.");

builder.Services.AddDbContext<FitnessClubDbContext>(options =>
{
    options.UseNpgsql(connectionString);
});

// -----------------------------------------------------------------------------
// APPLICATION SERVICES
// -----------------------------------------------------------------------------
builder.Services.AddScoped<IClientService, ClientService>();
builder.Services.AddScoped<ICoachService, CoachService>();
builder.Services.AddScoped<IBandService, BandService>();
builder.Services.AddScoped<ISubscriptionPlanService, SubscriptionPlanService>();
builder.Services.AddScoped<IAccessContractService, AccessContractService>();
builder.Services.AddScoped<IPaymentTransactionService, PaymentTransactionService>();
builder.Services.AddScoped<ITrainingSessionService, TrainingSessionService>();
builder.Services.AddScoped<ITrainingBookingService, TrainingBookingService>();
builder.Services.AddScoped<IVisitService, VisitService>();
builder.Services.AddScoped<IReceiptService, ReceiptService>();
builder.Services.AddScoped<IMapper, Mapper>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<FitnessClubDbContext>();
        await db.Database.EnsureCreatedAsync();
        await DemoSeedData.SeedAsync(db);
    }

    app.MapPost("/api/dev/reset-demo-data", async (FitnessClubDbContext db) =>
    {
        await DemoSeedData.ResetAsync(db);
        return Results.Ok(new
        {
            message = "Демонстрационные данные сброшены и заново добавлены.",
            nextStep = "Теперь можно запускать проверки из app/rut-fitness-club-seeded.http."
        });
    })
    .WithTags("Development")
    .WithSummary("Сбросить и заново добавить демонстрационные данные");

    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "RUT Fitness Club API v1");
        options.RoutePrefix = "swagger";
    });
}

var api = app.MapGroup("/api");
api.MapClientsEndpoints();
api.MapCoachesEndpoints();
api.MapBandsEndpoints();
api.MapSubscriptionPlansEndpoints();
api.MapContractsEndpoints();
api.MapTrainingSessionsEndpoints();
api.MapTrainingBookingsEndpoints();
api.MapVisitsEndpoints();
api.MapTransactionsEndpoints();

app.MapGet("/", () => Results.Ok(new
{
    message = "RUT Fitness Club API работает. Откройте /api/clients, /api/coaches, /api/bands, /api/subscription-plans, /api/contracts, /api/training-sessions, /api/training-bookings, /api/visits, /api/transactions."
}));

await app.RunAsync();
