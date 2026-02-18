using DenTracking.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DenTracking.Data.Context;

public class DenTrackingDbContext : DbContext
{
    public DenTrackingDbContext(DbContextOptions<DenTrackingDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Goal> Goals => Set<Goal>();
    public DbSet<GoalEntry> GoalEntries => Set<GoalEntry>();
    public DbSet<Note> Notes => Set<Note>();
    public DbSet<Recommendation> Recommendations => Set<Recommendation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(x => x.Email).IsUnique();
            entity.Property(x => x.Email).HasMaxLength(256).IsRequired();
            entity.Property(x => x.PasswordHash).HasMaxLength(512).IsRequired();
            entity.Property(x => x.PasswordEncrypted).HasMaxLength(2048).IsRequired();
            entity.Property(x => x.FullName).HasMaxLength(200).IsRequired();
            entity.Property(x => x.BirthDate).HasColumnType("date");
        });

        modelBuilder.Entity<Goal>(entity =>
        {
            entity.Property(x => x.Title).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Period).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Description).HasMaxLength(1000);
            entity.HasOne(x => x.User)
                .WithMany(x => x.Goals)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<GoalEntry>(entity =>
        {
            entity.Property(x => x.EntryDate).HasColumnType("date");
            entity.Property(x => x.EntryTime).HasColumnType("time");
            entity.HasOne(x => x.Goal)
                .WithMany(x => x.GoalEntries)
                .HasForeignKey(x => x.GoalId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.User)
                .WithMany(x => x.GoalEntries)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Note>(entity =>
        {
            entity.Property(x => x.Text).HasColumnType("nvarchar(max)").IsRequired();
            entity.Property(x => x.ImagePath).HasMaxLength(512);
            entity.HasOne(x => x.User)
                .WithMany(x => x.Notes)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Recommendation>(entity =>
        {
            entity.Property(x => x.Title).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Text).HasColumnType("nvarchar(max)").IsRequired();
        });

        SeedRecommendations(modelBuilder);
    }

    private static void SeedRecommendations(ModelBuilder modelBuilder)
    {
        var createdAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        var recommendations = new List<Recommendation>
        {
            new() { Id = 1, Title = "Gunde Iki Kez Fircalama", Text = "Dislerinizi sabah kahvaltidan sonra ve gece yatmadan once en az iki dakika fircalayin.", IsActive = true, CreatedAt = createdAt },
            new() { Id = 2, Title = "Dis Ipi Kullanimi", Text = "Gunluk dis ipi kullanimi ara yuzlerde biriken plaklari azaltir.", IsActive = true, CreatedAt = createdAt },
            new() { Id = 3, Title = "Dil Temizligi", Text = "Dil temizligi agiz kokusunu azaltir ve bakteri yukunu dusurur.", IsActive = true, CreatedAt = createdAt },
            new() { Id = 4, Title = "Sekeri Sinirla", Text = "Ara ogunlerde sekerli atistirmalari azaltarak curuk riskini dusurebilirsiniz.", IsActive = true, CreatedAt = createdAt },
            new() { Id = 5, Title = "Asitli Icecek Dikkati", Text = "Asitli iceceklerden sonra hemen fircalamak yerine 30 dakika bekleyin.", IsActive = true, CreatedAt = createdAt },
            new() { Id = 6, Title = "Su Tuketimi", Text = "Yeterli su icmek tukuruk dengesini korur ve agiz kurulusunu azaltir.", IsActive = true, CreatedAt = createdAt },
            new() { Id = 7, Title = "Yumusak Firca", Text = "Dis etine zarar vermemek icin yumusak kil yapisinda firca tercih edin.", IsActive = true, CreatedAt = createdAt },
            new() { Id = 8, Title = "Florurlu Macun", Text = "Florurlu dis macunu mineyi guclendirir ve curuk olusumunu azaltir.", IsActive = true, CreatedAt = createdAt },
            new() { Id = 9, Title = "Rutin Kontrol", Text = "Alti ayda bir dis hekimi kontrolu yaptirarak erken teshis saglayin.", IsActive = true, CreatedAt = createdAt },
            new() { Id = 10, Title = "Gece Atistirmasi", Text = "Gece yatmadan once atistirma yaptiysaniz mutlaka dislerinizi temizleyin.", IsActive = true, CreatedAt = createdAt },
            new() { Id = 11, Title = "Sakiz Secimi", Text = "Sekersiz sakiz tukuruk akisina destek olarak asit etkisini azaltabilir.", IsActive = true, CreatedAt = createdAt },
            new() { Id = 12, Title = "Dis Sikma Takibi", Text = "Dis sikma sorununuz varsa gece plagi icin hekiminize danisin.", IsActive = true, CreatedAt = createdAt },
            new() { Id = 13, Title = "Firca Degisimi", Text = "Dis fircanizi ortalama uc ayda bir degistirin.", IsActive = true, CreatedAt = createdAt },
            new() { Id = 14, Title = "Vitamin Duzeyi", Text = "Dengeli beslenme ve yeterli vitamin alimi dis eti sagligini destekler.", IsActive = true, CreatedAt = createdAt },
            new() { Id = 15, Title = "Agiz Calkalama", Text = "Alkolsuz agiz gargarasi ile gunluk bakimi destekleyebilirsiniz.", IsActive = true, CreatedAt = createdAt }
        };

        modelBuilder.Entity<Recommendation>().HasData(recommendations);
    }
}

