using backend.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace backend.Data;

public static class DbSeeder
{
    // Учебные учётные записи для демонстрации ролей Manager, Executor, Viewer (только учебный контур)
    private static readonly (string FullName, string Email, string Role, string DemoPassword)[] SeedUsers =
    [
        ("Салихов Рустам Ильдарович", "r.salikhov@tattelecom.local", UserRoles.Manager, "Manager123!"),
        ("Тухбатуллин Булат Айдарович", "b.tukhbatullin@tattelecom.local", UserRoles.Executor, "Executor123!"),
        ("Каримов Айрат Маратович", "a.karimov@tattelecom.local", UserRoles.Executor, "Executor123!"),
        ("Зарипова Алия Фаритовна", "a.zaripova@tattelecom.local", UserRoles.Viewer, "Viewer123!"),
        ("Ибрагимов Тимур Рафаэлевич", "t.ibragimov@tattelecom.local", UserRoles.Executor, "Executor123!")
    ];

    public static async Task SeedIfEmptyAsync(
        AppDbContext db,
        IPasswordHasher<User> passwordHasher,
        CancellationToken ct = default)
    {
        if (!await db.Departments.AnyAsync(ct))
        {
            db.Departments.AddRange(
                new Department { Code = "ACCESS", Name = "Сеть доступа" },
                new Department { Code = "TRANSPORT", Name = "Транспортная сеть" },
                new Department { Code = "MONITORING", Name = "Мониторинг" },
                new Department { Code = "OPERATIONS", Name = "Эксплуатация" }
            );
            await db.SaveChangesAsync(ct);
        }

        if (!await db.Users.AnyAsync(ct))
        {
            foreach (var (fullName, email, role, demoPassword) in SeedUsers)
            {
                var user = new User
                {
                    FullName = fullName,
                    Email = email,
                    Role = role
                };
                user.PasswordHash = passwordHasher.HashPassword(user, demoPassword);
                db.Users.Add(user);
            }

            await db.SaveChangesAsync(ct);
        }
        else
        {
            // Если в базе остались учебные записи со старым или пустым форматом хеша, переводим их на ASP.NET Identity hash
            var existingUsers = await db.Users.ToListAsync(ct);
            var changed = false;
            foreach (var (_, email, _, demoPassword) in SeedUsers)
            {
                var existing = existingUsers.FirstOrDefault(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
                if (existing is not null && !existing.PasswordHash.StartsWith("AQAAAA", StringComparison.Ordinal))
                {
                    existing.PasswordHash = passwordHasher.HashPassword(existing, demoPassword);
                    changed = true;
                }
            }

            if (changed)
            {
                await db.SaveChangesAsync(ct);
            }
        }

        if (!await db.Assignments.AnyAsync(ct))
        {
            var deps = await db.Departments.ToDictionaryAsync(d => d.Code, d => d.Id, ct);
            var manager = await db.Users.FirstAsync(u => u.Role == UserRoles.Manager, ct);
            var executors = await db.Users
                .Where(u => u.Role == UserRoles.Executor)
                .OrderBy(u => u.Id)
                .ToListAsync(ct);

            var exec1 = executors[0];
            var exec2 = executors.Count > 1 ? executors[1] : executors[0];

            db.Assignments.AddRange(
                new Assignment
                {
                    Number = "ПОР-2026-0001",
                    Title = "Проверить оптическую линию на узле доступа",
                    Description = "Выполнить диагностику затухания сигнала после плановых работ и приложить сводку",
                    DepartmentId = deps["ACCESS"],
                    Status = "New",
                    CreatedAt = new DateTimeOffset(2026, 11, 1, 9, 15, 0, TimeSpan.FromHours(3)).ToUniversalTime(),
                    DueDate = new DateTimeOffset(2026, 11, 3, 17, 0, 0, TimeSpan.FromHours(3)).ToUniversalTime(),
                    CreatedByUserId = manager.Id,
                    AssigneeUserId = null
                },
                new Assignment
                {
                    Number = "ПОР-2026-0002",
                    Title = "Подготовить сводку по ночным инцидентам",
                    Description = "Собрать данные из системы мониторинга за смену и передать руководителю ЕЦУиМС",
                    DepartmentId = deps["MONITORING"],
                    Status = "InProgress",
                    CreatedAt = new DateTimeOffset(2026, 11, 2, 10, 30, 0, TimeSpan.FromHours(3)).ToUniversalTime(),
                    DueDate = new DateTimeOffset(2026, 11, 4, 17, 0, 0, TimeSpan.FromHours(3)).ToUniversalTime(),
                    StartedAt = new DateTimeOffset(2026, 11, 2, 11, 10, 0, TimeSpan.FromHours(3)).ToUniversalTime(),
                    CreatedByUserId = manager.Id,
                    AssigneeUserId = exec1.Id
                },
                new Assignment
                {
                    Number = "ПОР-2026-0003",
                    Title = "Согласовать окно плановых работ на магистрали",
                    Description = "Подготовить график переключения каналов транспортной сети без прерывания сервиса",
                    DepartmentId = deps["TRANSPORT"],
                    Status = "Closed",
                    CreatedAt = new DateTimeOffset(2026, 11, 3, 14, 20, 0, TimeSpan.FromHours(3)).ToUniversalTime(),
                    DueDate = new DateTimeOffset(2026, 11, 6, 17, 0, 0, TimeSpan.FromHours(3)).ToUniversalTime(),
                    StartedAt = new DateTimeOffset(2026, 11, 3, 15, 0, 0, TimeSpan.FromHours(3)).ToUniversalTime(),
                    ClosedAt = new DateTimeOffset(2026, 11, 4, 12, 40, 0, TimeSpan.FromHours(3)).ToUniversalTime(),
                    CreatedByUserId = manager.Id,
                    AssigneeUserId = exec2.Id
                },
                new Assignment
                {
                    Number = "ПОР-2026-0004",
                    Title = "Выездная проверка резервного питания базового узла",
                    Description = "Проверить ёмкость аккумуляторных батарей и работу дизель-генератора на узле связи",
                    DepartmentId = deps["OPERATIONS"],
                    Status = "Cancelled",
                    CreatedAt = new DateTimeOffset(2026, 11, 4, 16, 45, 0, TimeSpan.FromHours(3)).ToUniversalTime(),
                    DueDate = new DateTimeOffset(2026, 11, 7, 17, 0, 0, TimeSpan.FromHours(3)).ToUniversalTime(),
                    CancelReason = "Работы перенесены в плановый график капитального ремонта на следующий квартал",
                    CreatedByUserId = manager.Id,
                    AssigneeUserId = null
                },
                new Assignment
                {
                    Number = "ПОР-2026-0005",
                    Title = "Проверить резервный канал связи на узле Б",
                    Description = "После грозы наблюдается затухание сигнала на резервной линии транспортной сети",
                    DepartmentId = deps["TRANSPORT"],
                    Status = "New",
                    CreatedAt = new DateTimeOffset(2026, 11, 5, 11, 0, 0, TimeSpan.FromHours(3)).ToUniversalTime(),
                    DueDate = new DateTimeOffset(2026, 11, 7, 12, 0, 0, TimeSpan.FromHours(3)).ToUniversalTime(),
                    CreatedByUserId = manager.Id,
                    AssigneeUserId = null
                }
            );
            await db.SaveChangesAsync(ct);
        }
    }
}
