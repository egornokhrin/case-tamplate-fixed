using Microsoft.EntityFrameworkCore;
using MSL.Models;

namespace MSL.Data;

public sealed class DatabaseContext : DbContext
{
    private readonly string? _connectionString;

    public DatabaseContext() { }

    public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options) { }

    public DatabaseContext(string connectionString)
    {
        _connectionString = connectionString;
    }

    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<ClassifiedDocument> ClassifiedDocuments => Set<ClassifiedDocument>();
    public DbSet<CitizenRequest> CitizenRequests => Set<CitizenRequest>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (optionsBuilder.IsConfigured) return;

        var connectionString = _connectionString ??
            $"Data Source={Path.Combine(AppContext.BaseDirectory, "ef_university.db")};Foreign Keys=True;";
        optionsBuilder.UseSqlite(connectionString);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Department>(entity =>
        {
            entity.ToTable("Departments");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).HasMaxLength(120).IsRequired();
            entity.HasIndex(x => x.Name).IsUnique();
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.ToTable("Employees", table => table.HasCheckConstraint(
                "CK_Employees_ClearanceLevel", "ClearanceLevel BETWEEN 1 AND 3"));
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Login).HasMaxLength(64).IsRequired();
            entity.Property(x => x.PasswordHash).HasMaxLength(128).IsRequired();
            entity.Property(x => x.PasswordSalt).HasMaxLength(64).IsRequired();
            entity.Property(x => x.FullName).HasMaxLength(160).IsRequired();
            entity.Property(x => x.ClearanceLevel).HasConversion<int>();
            entity.HasIndex(x => x.Login).IsUnique();
            entity.HasOne(x => x.Department).WithMany(x => x.Employees)
                .HasForeignKey(x => x.DepartmentId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ClassifiedDocument>(entity =>
        {
            entity.ToTable("ClassifiedDocuments", table => table.HasCheckConstraint(
                "CK_ClassifiedDocuments_SecretLevel", "SecretLevel BETWEEN 1 AND 3"));
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Title).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Content).IsRequired();
            entity.Property(x => x.SecretLevel).HasConversion<int>();
            entity.HasOne(x => x.Author).WithMany(x => x.AuthoredDocuments)
                .HasForeignKey(x => x.AuthorId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Department).WithMany(x => x.Documents)
                .HasForeignKey(x => x.DepartmentId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => new { x.DepartmentId, x.SecretLevel });
        });

        modelBuilder.Entity<CitizenRequest>(entity =>
        {
            entity.ToTable("CitizenRequests", table => table.HasCheckConstraint(
                "CK_CitizenRequests_Status", "Status IN ('New','InProgress','Completed','Rejected')"));
            entity.HasKey(x => x.Id);
            entity.Property(x => x.CitizenFio).HasMaxLength(160).IsRequired();
            entity.Property(x => x.RequestText).HasMaxLength(4000).IsRequired();
            entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(24).IsRequired();
            entity.HasOne(x => x.AssignedEmployee).WithMany(x => x.AssignedRequests)
                .HasForeignKey(x => x.AssignedEmployeeId).OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.ToTable("AuditLog");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.UserLogin).HasMaxLength(64).IsRequired();
            entity.Property(x => x.ActionDescription).HasMaxLength(500).IsRequired();
            entity.HasOne(x => x.Employee).WithMany(x => x.AuditEntries)
                .HasForeignKey(x => x.EmployeeId).OnDelete(DeleteBehavior.SetNull);
            entity.HasIndex(x => x.ActionTimeUtc);
        });
    }
}
