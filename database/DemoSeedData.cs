using Microsoft.EntityFrameworkCore;
using rut_fitness_club.net.model;

namespace rut_fitness_club.net.database;

/// <summary>
/// Демонстрационные данные для локальной проверки проекта.
/// Используются только в Development-режиме.
/// </summary>
public static class DemoSeedData
{
    public static readonly Guid BasicClientId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb1");
    public static readonly Guid PlusClientId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb2");
    public static readonly Guid CoachId = Guid.Parse("cccccccc-cccc-cccc-cccc-ccccccccccc1");

    public static readonly Guid BasicBandId = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddd01");
    public static readonly Guid PlusBandId = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddd02");
    public static readonly Guid CoachBandId = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddd03");

    public static readonly Guid BasicPlanId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa1");
    public static readonly Guid UnlimitedGymPlanId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa2");
    public static readonly Guid UnlimitedPlusPlanId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa3");
    public static readonly Guid StaffPlanId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa4");

    public static readonly Guid BasicContractId = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeee1");
    public static readonly Guid PlusContractId = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeee2");
    public static readonly Guid CoachContractId = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeee3");

    public static readonly Guid TrainingSessionId = Guid.Parse("ffffffff-ffff-ffff-ffff-fffffffffff1");

    public static readonly Guid BasicPaymentId = Guid.Parse("88888888-8888-8888-8888-888888888881");
    public static readonly Guid PlusPaymentId = Guid.Parse("88888888-8888-8888-8888-888888888882");

    /// <summary>
    /// Добавляет демонстрационные данные, если база еще пустая.
    /// </summary>
    public static async Task SeedAsync(FitnessClubDbContext db)
    {
        if (await HasAnyDemoDataAsync(db))
        {
            return;
        }

        await AddDemoDataAsync(db);
    }

    /// <summary>
    /// Полностью очищает учебные таблицы и заново добавляет демонстрационные данные.
    /// Удобно для повторного прогона .http-файла без пересоздания Docker-контейнера.
    /// </summary>
    public static async Task ResetAsync(FitnessClubDbContext db)
    {
        db.VisitSessions.RemoveRange(db.VisitSessions);
        db.TrainingBookings.RemoveRange(db.TrainingBookings);
        db.TrainingSessions.RemoveRange(db.TrainingSessions);
        db.PaymentTransactions.RemoveRange(db.PaymentTransactions);
        db.AccessContracts.RemoveRange(db.AccessContracts);
        db.SubscriptionPlans.RemoveRange(db.SubscriptionPlans);
        db.Bands.RemoveRange(db.Bands);
        db.Coaches.RemoveRange(db.Coaches);
        db.Clients.RemoveRange(db.Clients);

        await db.SaveChangesAsync();
        await AddDemoDataAsync(db);
    }

    private static async Task<bool> HasAnyDemoDataAsync(FitnessClubDbContext db)
    {
        return await db.Clients.AnyAsync()
            || await db.Coaches.AnyAsync()
            || await db.Bands.AnyAsync()
            || await db.SubscriptionPlans.AnyAsync()
            || await db.AccessContracts.AnyAsync();
    }

    private static async Task AddDemoDataAsync(FitnessClubDbContext db)
    {
        var now = DateTime.UtcNow;
        var joinedAt = now.Date.AddDays(-10);
        var contractStart = now.Date.AddDays(-1);
        var trainingStart = now.Date.AddDays(7).AddHours(10);

        db.Clients.AddRange(
            new Client
            {
                Id = BasicClientId,
                LastName = "Иванов",
                FirstName = "Иван",
                BirthDate = new DateTime(2002, 3, 15, 0, 0, 0, DateTimeKind.Utc),
                Gender = "Male",
                Phone = "+79990000001",
                Email = "ivan@example.com",
                JoinedAtUtc = joinedAt,
                Status = "Active"
            },
            new Client
            {
                Id = PlusClientId,
                LastName = "Петрова",
                FirstName = "Анна",
                BirthDate = new DateTime(2001, 8, 20, 0, 0, 0, DateTimeKind.Utc),
                Gender = "Female",
                Phone = "+79990000002",
                Email = "anna@example.com",
                JoinedAtUtc = joinedAt,
                Status = "Active"
            });

        db.Coaches.Add(new Coach
        {
            Id = CoachId,
            LastName = "Смирнов",
            FirstName = "Олег",
            Specialization = "Functional Training",
            Phone = "+79990000003",
            Email = "coach@example.com",
            JoinedAtUtc = joinedAt,
            Status = "Active"
        });

        db.Bands.AddRange(
            new Band
            {
                Id = BasicBandId,
                RfidUid = "DDX-CLIENT-001",
                Status = "Active",
                HolderType = "Client",
                ClientId = BasicClientId,
                CoachId = null,
                HolderName = "Иванов Иван",
                CreatedAtUtc = joinedAt,
                IssuedAtUtc = joinedAt.AddDays(1)
            },
            new Band
            {
                Id = PlusBandId,
                RfidUid = "DDX-CLIENT-002",
                Status = "Active",
                HolderType = "Client",
                ClientId = PlusClientId,
                CoachId = null,
                HolderName = "Петрова Анна",
                CreatedAtUtc = joinedAt,
                IssuedAtUtc = joinedAt.AddDays(1)
            },
            new Band
            {
                Id = CoachBandId,
                RfidUid = "DDX-COACH-001",
                Status = "Active",
                HolderType = "Coach",
                ClientId = null,
                CoachId = CoachId,
                HolderName = "Смирнов Олег",
                CreatedAtUtc = joinedAt,
                IssuedAtUtc = joinedAt.AddDays(1)
            });

        db.SubscriptionPlans.AddRange(
            new SubscriptionPlan
            {
                Id = BasicPlanId,
                Name = "Basic 12 / 30 days",
                PlanType = "Client",
                Price = 2500m,
                DurationDays = 30,
                VisitLimit = 12,
                AllowsGroupTraining = false,
                Description = "12 посещений клуба на 30 дней без групповых тренировок."
            },
            new SubscriptionPlan
            {
                Id = UnlimitedGymPlanId,
                Name = "Unlimited Gym / 30 days",
                PlanType = "Client",
                Price = 4500m,
                DurationDays = 30,
                VisitLimit = null,
                AllowsGroupTraining = false,
                Description = "Безлимитное посещение тренажерного зала на 30 дней."
            },
            new SubscriptionPlan
            {
                Id = UnlimitedPlusPlanId,
                Name = "Unlimited Plus / 30 days",
                PlanType = "Client",
                Price = 6500m,
                DurationDays = 30,
                VisitLimit = null,
                AllowsGroupTraining = true,
                Description = "Безлимитный зал и групповые тренировки на 30 дней."
            },
            new SubscriptionPlan
            {
                Id = StaffPlanId,
                Name = "Staff Unlimited",
                PlanType = "Staff",
                Price = 0m,
                DurationDays = null,
                VisitLimit = null,
                AllowsGroupTraining = false,
                Description = "Бессрочный служебный доступ тренера."
            });

        db.AccessContracts.AddRange(
            new AccessContract
            {
                Id = BasicContractId,
                HolderType = "Client",
                ClientId = BasicClientId,
                CoachId = null,
                HolderName = "Иванов Иван",
                PlanId = BasicPlanId,
                PlanName = "Basic 12 / 30 days",
                StartDateUtc = contractStart,
                EndDateUtc = contractStart.AddDays(30),
                Status = "Active",
                RemainingVisits = 12,
                PriceSnapshot = 2500m,
                CreatedAtUtc = now,
                FreeFreezeUsed = false,
                FrozenFromUtc = null,
                FrozenUntilUtc = null,
                FrozenDaysTotal = 0
            },
            new AccessContract
            {
                Id = PlusContractId,
                HolderType = "Client",
                ClientId = PlusClientId,
                CoachId = null,
                HolderName = "Петрова Анна",
                PlanId = UnlimitedPlusPlanId,
                PlanName = "Unlimited Plus / 30 days",
                StartDateUtc = contractStart,
                EndDateUtc = contractStart.AddDays(30),
                Status = "Active",
                RemainingVisits = null,
                PriceSnapshot = 6500m,
                CreatedAtUtc = now,
                FreeFreezeUsed = false,
                FrozenFromUtc = null,
                FrozenUntilUtc = null,
                FrozenDaysTotal = 0
            },
            new AccessContract
            {
                Id = CoachContractId,
                HolderType = "Coach",
                ClientId = null,
                CoachId = CoachId,
                HolderName = "Смирнов Олег",
                PlanId = StaffPlanId,
                PlanName = "Staff Unlimited",
                StartDateUtc = contractStart,
                EndDateUtc = null,
                Status = "Active",
                RemainingVisits = null,
                PriceSnapshot = 0m,
                CreatedAtUtc = now,
                FreeFreezeUsed = false,
                FrozenFromUtc = null,
                FrozenUntilUtc = null,
                FrozenDaysTotal = 0
            });

        db.PaymentTransactions.AddRange(
            new PaymentTransaction
            {
                Id = BasicPaymentId,
                ContractId = BasicContractId,
                ClientId = BasicClientId,
                ClientName = "Иванов Иван",
                CreatedAtUtc = now,
                Type = "MembershipPurchase",
                Amount = 2500m,
                Status = "Paid"
            },
            new PaymentTransaction
            {
                Id = PlusPaymentId,
                ContractId = PlusContractId,
                ClientId = PlusClientId,
                ClientName = "Петрова Анна",
                CreatedAtUtc = now,
                Type = "MembershipPurchase",
                Amount = 6500m,
                Status = "Paid"
            });

        db.TrainingSessions.Add(new TrainingSession
        {
            Id = TrainingSessionId,
            CoachId = CoachId,
            CoachName = "Смирнов Олег",
            Name = "Functional Morning",
            TrainingType = "Functional",
            StartsAtUtc = trainingStart,
            DurationMinutes = 60,
            Capacity = 2,
            AvailableSlots = 2,
            Status = "Scheduled"
        });

        await db.SaveChangesAsync();
    }
}
