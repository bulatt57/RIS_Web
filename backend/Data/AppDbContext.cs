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

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 1. Справочник подразделений (departments) — 100% идентично db/schema.sql (Issue 2.2)
        modelBuilder.Entity<Department>(entity =>
        {
            entity.ToTable("departments");
            entity.HasKey(d => d.Id);

            entity.Property(d => d.Id)
                .HasColumnName("id")
                .UseIdentityByDefaultColumn();

            entity.Property(d => d.Code)
                .HasColumnName("code")
                .HasColumnType("varchar(50)")
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(d => d.Name)
                .HasColumnName("name")
                .HasColumnType("varchar(100)")
                .HasMaxLength(100)
                .IsRequired();

            entity.HasIndex(d => d.Code).IsUnique();
            entity.HasIndex(d => d.Name).IsUnique();
        });

        // 2. Пользователи (users) — роли Manager / Executor / Viewer и password_hash (Issue 1.2, 1.3, 2.2)
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users", t =>
            {
                t.HasCheckConstraint(
                    "users_role_check",
                    "role IN ('Manager', 'Executor', 'Viewer')");
            });

            entity.HasKey(u => u.Id);

            entity.Property(u => u.Id)
                .HasColumnName("id")
                .UseIdentityByDefaultColumn();

            entity.Property(u => u.FullName)
                .HasColumnName("full_name")
                .HasColumnType("varchar(150)")
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(u => u.Email)
                .HasColumnName("email")
                .HasColumnType("varchar(254)")
                .HasMaxLength(254)
                .IsRequired();

            entity.Property(u => u.Role)
                .HasColumnName("role")
                .HasColumnType("varchar(20)")
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(u => u.PasswordHash)
                .HasColumnName("password_hash")
                .HasColumnType("text")
                .IsRequired();

            entity.HasIndex(u => u.Email).IsUnique();
        });

        // 3. Главный объект — Поручения (assignments) — поля ТЗ + varchar(N) + индексы (Issue 1.3, 2.2, 2.3)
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
                t.HasCheckConstraint(
                    "assignments_cancel_reason_len_check",
                    "char_length(btrim(cancel_reason)) BETWEEN 0 AND 500");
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

            entity.Property(a => a.CreatedAt)
                .HasColumnName("created_at")
                .HasDefaultValueSql("now()")
                .IsRequired();

            entity.Property(a => a.DueDate)
                .HasColumnName("due_date")
                .IsRequired(false);

            entity.Property(a => a.StartedAt)
                .HasColumnName("started_at")
                .IsRequired(false);

            entity.Property(a => a.ClosedAt)
                .HasColumnName("closed_at")
                .IsRequired(false);

            entity.Property(a => a.CancelReason)
                .HasColumnName("cancel_reason")
                .HasColumnType("varchar(500)")
                .HasMaxLength(500)
                .IsRequired(false);

            entity.Property(a => a.CreatedByUserId)
                .HasColumnName("created_by_user_id")
                .IsRequired();

            entity.Property(a => a.AssigneeUserId)
                .HasColumnName("assignee_user_id")
                .IsRequired(false);

            entity.HasIndex(a => a.Number).IsUnique();

            // Индексы из db/schema.sql (Issue 2.3)
            entity.HasIndex(a => a.Status)
                .HasDatabaseName("assignments_status_idx");

            entity.HasIndex(a => a.DepartmentId)
                .HasDatabaseName("assignments_department_id_idx");

            entity.HasIndex(a => a.CreatedAt)
                .IsDescending()
                .HasDatabaseName("assignments_created_at_idx");

            entity.HasIndex(a => new { a.Status, a.CreatedAt })
                .IsDescending(false, true)
                .HasDatabaseName("assignments_status_created_at_idx");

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
    }
}
