using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Department> Departments => Set<Department>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Assignment> Assignments => Set<Assignment>();
    public DbSet<StatusLog> StatusLogs => Set<StatusLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 1. Справочник подразделений (departments) — все типы varchar(n) согласованы с db/schema.sql
        modelBuilder.Entity<Department>(entity =>
        {
            entity.ToTable("departments");
            entity.HasKey(d => d.Id);

            entity.Property(d => d.Id)
                .HasColumnName("id")
                .UseIdentityByDefaultColumn();

            entity.Property(d => d.Code)
                .HasColumnName("code")
                .HasColumnType("varchar(32)")
                .HasMaxLength(32)
                .IsRequired();

            entity.Property(d => d.Name)
                .HasColumnName("name")
                .HasColumnType("varchar(120)")
                .HasMaxLength(120)
                .IsRequired();

            entity.HasIndex(d => d.Code).IsUnique();
            entity.HasIndex(d => d.Name).IsUnique();
        });

        // 2. Пользователи (users) — роли строго по ТЗ ('manager', 'executor', 'viewer')
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users", t =>
            {
                t.HasCheckConstraint(
                    "users_role_check",
                    "role IN ('manager', 'executor', 'viewer')");
            });

            entity.HasKey(u => u.Id);

            entity.Property(u => u.Id)
                .HasColumnName("id")
                .UseIdentityByDefaultColumn();

            entity.Property(u => u.FullName)
                .HasColumnName("full_name")
                .HasColumnType("varchar(120)")
                .HasMaxLength(120)
                .IsRequired();

            entity.Property(u => u.Login)
                .HasColumnName("login")
                .HasColumnType("varchar(60)")
                .HasMaxLength(60)
                .IsRequired();

            entity.Property(u => u.Email)
                .HasColumnName("email")
                .HasColumnType("varchar(120)")
                .HasMaxLength(120)
                .IsRequired();

            entity.Property(u => u.Role)
                .HasColumnName("role")
                .HasColumnType("varchar(20)")
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(u => u.DepartmentId)
                .HasColumnName("department_id")
                .IsRequired(false);

            entity.HasIndex(u => u.Login).IsUnique();
            entity.HasIndex(u => u.Email).IsUnique();

            entity.HasOne(u => u.Department)
                .WithMany(d => d.Users)
                .HasForeignKey(u => u.DepartmentId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // 3. Главный объект — Поручения (assignments)
        modelBuilder.Entity<Assignment>(entity =>
        {
            entity.ToTable("assignments", t =>
            {
                t.HasCheckConstraint(
                    "assignments_status_check",
                    "status IN ('New', 'InProgress', 'Closed', 'Cancelled')");
                t.HasCheckConstraint(
                    "assignments_title_len_check",
                    "char_length(btrim(title)) BETWEEN 5 AND 80");
                t.HasCheckConstraint(
                    "assignments_description_len_check",
                    "char_length(btrim(description)) BETWEEN 10 AND 500");
            });

            entity.HasKey(a => a.Id);

            entity.Property(a => a.Id)
                .HasColumnName("id")
                .UseIdentityByDefaultColumn();

            entity.Property(a => a.Number)
                .HasColumnName("number")
                .HasColumnType("varchar(20)")
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(a => a.Title)
                .HasColumnName("title")
                .HasColumnType("varchar(80)")
                .HasMaxLength(80)
                .IsRequired();

            entity.Property(a => a.Description)
                .HasColumnName("description")
                .HasColumnType("varchar(500)")
                .HasMaxLength(500)
                .IsRequired();

            entity.Property(a => a.DepartmentId)
                .HasColumnName("department_id")
                .IsRequired();

            entity.Property(a => a.Status)
                .HasColumnName("status")
                .HasColumnType("varchar(20)")
                .HasMaxLength(20)
                .HasDefaultValue("New")
                .IsRequired();

            entity.Property(a => a.Urgent)
                .HasColumnName("urgent")
                .HasDefaultValue(false)
                .IsRequired();

            entity.Property(a => a.Deadline)
                .HasColumnName("deadline")
                .HasDefaultValueSql("now() + interval '2 days'")
                .IsRequired();

            entity.Property(a => a.CreatedAt)
                .HasColumnName("created_at")
                .HasDefaultValueSql("now()")
                .IsRequired();

            entity.Property(a => a.StartedAt)
                .HasColumnName("started_at")
                .IsRequired(false);

            entity.Property(a => a.ClosedAt)
                .HasColumnName("closed_at")
                .IsRequired(false);

            entity.Property(a => a.CreatedByUserId)
                .HasColumnName("created_by_user_id")
                .IsRequired();

            entity.Property(a => a.AssigneeUserId)
                .HasColumnName("assignee_user_id")
                .IsRequired(false);

            entity.HasIndex(a => a.Number).IsUnique();

            // Индексы, полностью синхронизированные с db/schema.sql (включая индекс на created_at DESC)
            entity.HasIndex(a => a.Status)
                .HasDatabaseName("assignments_status_idx");

            entity.HasIndex(a => a.DepartmentId)
                .HasDatabaseName("assignments_department_id_idx");

            entity.HasIndex(a => a.CreatedAt)
                .IsDescending()
                .HasDatabaseName("assignments_created_at_idx");

            entity.HasIndex(a => a.AssigneeUserId)
                .HasDatabaseName("assignments_assignee_user_id_idx");

            entity.HasOne(a => a.Department)
                .WithMany(d => d.Assignments)
                .HasForeignKey(a => a.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(a => a.CreatedByUser)
                .WithMany(u => u.CreatedAssignments)
                .HasForeignKey(a => a.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(a => a.AssigneeUser)
                .WithMany(u => u.AssignedAssignments)
                .HasForeignKey(a => a.AssigneeUserId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // 4. Журнал смены статусов (status_log)
        modelBuilder.Entity<StatusLog>(entity =>
        {
            entity.ToTable("status_log", t =>
            {
                t.HasCheckConstraint(
                    "status_log_new_status_check",
                    "new_status IN ('New', 'InProgress', 'Closed', 'Cancelled')");
            });

            entity.HasKey(l => l.Id);

            entity.Property(l => l.Id)
                .HasColumnName("id")
                .UseIdentityByDefaultColumn();

            entity.Property(l => l.AssignmentId)
                .HasColumnName("assignment_id")
                .IsRequired();

            entity.Property(l => l.UserId)
                .HasColumnName("user_id")
                .IsRequired();

            entity.Property(l => l.OldStatus)
                .HasColumnName("old_status")
                .HasColumnType("varchar(20)")
                .HasMaxLength(20)
                .IsRequired(false);

            entity.Property(l => l.NewStatus)
                .HasColumnName("new_status")
                .HasColumnType("varchar(20)")
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(l => l.ChangedAt)
                .HasColumnName("changed_at")
                .HasDefaultValueSql("now()")
                .IsRequired();

            entity.HasIndex(l => l.AssignmentId)
                .HasDatabaseName("status_log_assignment_id_idx");

            entity.HasOne(l => l.Assignment)
                .WithMany(a => a.StatusLogs)
                .HasForeignKey(l => l.AssignmentId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(l => l.User)
                .WithMany(u => u.StatusChanges)
                .HasForeignKey(l => l.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
