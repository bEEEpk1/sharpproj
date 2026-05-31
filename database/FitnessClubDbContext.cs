using Microsoft.EntityFrameworkCore;
using rut_fitness_club.net.model;

namespace rut_fitness_club.net.database;

/// <summary>
/// Контекст базы данных фитнес-клуба.
/// DbSet-поля соответствуют таблицам PostgreSQL.
/// </summary>
public class FitnessClubDbContext(DbContextOptions<FitnessClubDbContext> options) : DbContext(options)
{
    public DbSet<Client> Clients { get; set; }
    public DbSet<Coach> Coaches { get; set; }
    public DbSet<Band> Bands { get; set; }
    public DbSet<SubscriptionPlan> SubscriptionPlans { get; set; }
    public DbSet<AccessContract> AccessContracts { get; set; }
    public DbSet<PaymentTransaction> PaymentTransactions { get; set; }
    public DbSet<TrainingSession> TrainingSessions { get; set; }
    public DbSet<TrainingBooking> TrainingBookings { get; set; }
    public DbSet<VisitSession> VisitSessions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.LastName).HasMaxLength(120).IsRequired();
            entity.Property(x => x.FirstName).HasMaxLength(120).IsRequired();
            entity.Property(x => x.Gender).HasMaxLength(40).IsRequired();
            entity.Property(x => x.Phone).HasMaxLength(80).IsRequired();
            entity.Property(x => x.Email).HasMaxLength(300).IsRequired();
            entity.Property(x => x.Status).HasMaxLength(40).IsRequired();
            entity.HasIndex(x => x.Email).IsUnique();
            entity.HasIndex(x => x.Phone).IsUnique();
        });

        modelBuilder.Entity<Coach>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.LastName).HasMaxLength(120).IsRequired();
            entity.Property(x => x.FirstName).HasMaxLength(120).IsRequired();
            entity.Property(x => x.Specialization).HasMaxLength(160).IsRequired();
            entity.Property(x => x.Phone).HasMaxLength(80).IsRequired();
            entity.Property(x => x.Email).HasMaxLength(300).IsRequired();
            entity.Property(x => x.Status).HasMaxLength(40).IsRequired();
            entity.HasIndex(x => x.Email).IsUnique();
            entity.HasIndex(x => x.Phone).IsUnique();
        });

        modelBuilder.Entity<Band>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.RfidUid).HasMaxLength(120).IsRequired();
            entity.Property(x => x.Status).HasMaxLength(40).IsRequired();
            entity.Property(x => x.HolderType).HasMaxLength(40);
            entity.Property(x => x.HolderName).HasMaxLength(260);
            entity.HasIndex(x => x.RfidUid).IsUnique();
        });

        modelBuilder.Entity<SubscriptionPlan>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).HasMaxLength(160).IsRequired();
            entity.Property(x => x.PlanType).HasMaxLength(40).IsRequired();
            entity.Property(x => x.Price).HasPrecision(18, 2);
            entity.Property(x => x.Description).HasMaxLength(500).IsRequired();
        });

        modelBuilder.Entity<AccessContract>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.HolderType).HasMaxLength(40).IsRequired();
            entity.Property(x => x.HolderName).HasMaxLength(260).IsRequired();
            entity.Property(x => x.PlanName).HasMaxLength(160).IsRequired();
            entity.Property(x => x.Status).HasMaxLength(40).IsRequired();
            entity.Property(x => x.PriceSnapshot).HasPrecision(18, 2);
        });

        modelBuilder.Entity<PaymentTransaction>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.ClientName).HasMaxLength(260).IsRequired();
            entity.Property(x => x.Type).HasMaxLength(80).IsRequired();
            entity.Property(x => x.Amount).HasPrecision(18, 2);
            entity.Property(x => x.Status).HasMaxLength(40).IsRequired();
        });

        modelBuilder.Entity<TrainingSession>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.CoachName).HasMaxLength(260).IsRequired();
            entity.Property(x => x.Name).HasMaxLength(180).IsRequired();
            entity.Property(x => x.TrainingType).HasMaxLength(120).IsRequired();
            entity.Property(x => x.Status).HasMaxLength(40).IsRequired();
        });

        modelBuilder.Entity<TrainingBooking>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.ClientName).HasMaxLength(260).IsRequired();
            entity.Property(x => x.TrainingSessionName).HasMaxLength(180).IsRequired();
            entity.Property(x => x.Status).HasMaxLength(40).IsRequired();
        });

        modelBuilder.Entity<VisitSession>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.HolderType).HasMaxLength(40).IsRequired();
            entity.Property(x => x.HolderName).HasMaxLength(260).IsRequired();
            entity.Property(x => x.RfidUid).HasMaxLength(120).IsRequired();
            entity.Property(x => x.Status).HasMaxLength(40).IsRequired();
        });
    }
}
