using backend.Models;

namespace backend.Data;

public static class DbSeeder
{
    public static void SeedIfEmpty(AppDbContext db)
    {
        if (!db.Departments.Any())
        {
            db.Departments.AddRange(
                new Department { Code = "ACCESS", Name = "Сеть доступа" },
                new Department { Code = "TRANSPORT", Name = "Транспортная сеть" },
                new Department { Code = "MONITORING", Name = "Мониторинг" },
                new Department { Code = "OPERATIONS", Name = "Эксплуатация" }
            );
            db.SaveChanges();
        }

        var departmentsByCode = db.Departments.ToDictionary(d => d.Code, d => d.Id);

        if (!db.Users.Any())
        {
            db.Users.AddRange(
                new User
                {
                    FullName = "Салихов Рустам Ильдарович",
                    Login = "manager",
                    Email = "r.salikhov@tattelecom.local",
                    Role = UserRoles.Manager,
                    DepartmentId = null
                },
                new User
                {
                    FullName = "Тухбатуллин Булат Айдарович",
                    Login = "exec1",
                    Email = "b.tukhbatullin@tattelecom.local",
                    Role = UserRoles.Executor,
                    DepartmentId = departmentsByCode["MONITORING"]
                },
                new User
                {
                    FullName = "Каримов Айрат Маратович",
                    Login = "exec2",
                    Email = "a.karimov@tattelecom.local",
                    Role = UserRoles.Executor,
                    DepartmentId = departmentsByCode["TRANSPORT"]
                },
                new User
                {
                    FullName = "Зарипова Алия Фаритовна",
                    Login = "viewer",
                    Email = "a.zaripova@tattelecom.local",
                    Role = UserRoles.Viewer,
                    DepartmentId = null
                },
                new User
                {
                    FullName = "Ибрагимов Тимур Рафаэлевич",
                    Login = "exec3",
                    Email = "t.ibragimov@tattelecom.local",
                    Role = UserRoles.Executor,
                    DepartmentId = departmentsByCode["ACCESS"]
                },
                new User
                {
                    FullName = "Валиев Рамиль Наилевич",
                    Login = "exec4",
                    Email = "r.valiev@tattelecom.local",
                    Role = UserRoles.Executor,
                    DepartmentId = departmentsByCode["OPERATIONS"]
                }
            );
            db.SaveChanges();
        }

        if (!db.Assignments.Any())
        {
            var manager = db.Users.First(u => u.Role == UserRoles.Manager);
            var execMonitoring = db.Users.First(u => u.Login == "exec1");
            var execTransport = db.Users.First(u => u.Login == "exec2");

            var a1 = new Assignment
            {
                Number = "ПОР-2026-0001",
                Title = "Проверить оптическую линию на узле доступа",
                Description = "Выполнить диагностику затухания сигнала после плановых работ и приложить сводку",
                DepartmentId = departmentsByCode["ACCESS"],
                Status = "New",
                Urgent = true,
                Deadline = new DateTimeOffset(2026, 11, 3, 17, 0, 0, TimeSpan.FromHours(3)).ToUniversalTime(),
                CreatedAt = new DateTimeOffset(2026, 11, 1, 9, 15, 0, TimeSpan.FromHours(3)).ToUniversalTime(),
                CreatedByUserId = manager.Id,
                AssigneeUserId = null
            };

            var a2 = new Assignment
            {
                Number = "ПОР-2026-0002",
                Title = "Подготовить сводку по ночным инцидентам",
                Description = "Собрать данные из системы мониторинга за смену и передать руководителю ЕЦУиМС",
                DepartmentId = departmentsByCode["MONITORING"],
                Status = "InProgress",
                Urgent = false,
                Deadline = new DateTimeOffset(2026, 11, 4, 17, 0, 0, TimeSpan.FromHours(3)).ToUniversalTime(),
                CreatedAt = new DateTimeOffset(2026, 11, 2, 10, 30, 0, TimeSpan.FromHours(3)).ToUniversalTime(),
                StartedAt = new DateTimeOffset(2026, 11, 2, 11, 10, 0, TimeSpan.FromHours(3)).ToUniversalTime(),
                CreatedByUserId = manager.Id,
                AssigneeUserId = execMonitoring.Id
            };

            var a3 = new Assignment
            {
                Number = "ПОР-2026-0003",
                Title = "Согласовать окно плановых работ на магистрали",
                Description = "Подготовить график переключения каналов транспортной сети без прерывания сервиса",
                DepartmentId = departmentsByCode["TRANSPORT"],
                Status = "Closed",
                Urgent = false,
                Deadline = new DateTimeOffset(2026, 11, 6, 17, 0, 0, TimeSpan.FromHours(3)).ToUniversalTime(),
                CreatedAt = new DateTimeOffset(2026, 11, 3, 14, 20, 0, TimeSpan.FromHours(3)).ToUniversalTime(),
                StartedAt = new DateTimeOffset(2026, 11, 3, 15, 0, 0, TimeSpan.FromHours(3)).ToUniversalTime(),
                ClosedAt = new DateTimeOffset(2026, 11, 4, 12, 40, 0, TimeSpan.FromHours(3)).ToUniversalTime(),
                CreatedByUserId = manager.Id,
                AssigneeUserId = execTransport.Id
            };

            var a4 = new Assignment
            {
                Number = "ПОР-2026-0004",
                Title = "Выездная проверка резервного питания базового узла",
                Description = "Проверить ёмкость аккумуляторных батарей и работу дизель-генератора на узле связи",
                DepartmentId = departmentsByCode["OPERATIONS"],
                Status = "Cancelled",
                Urgent = false,
                Deadline = new DateTimeOffset(2026, 11, 7, 17, 0, 0, TimeSpan.FromHours(3)).ToUniversalTime(),
                CreatedAt = new DateTimeOffset(2026, 11, 4, 16, 45, 0, TimeSpan.FromHours(3)).ToUniversalTime(),
                CreatedByUserId = manager.Id,
                AssigneeUserId = null
            };

            var a5 = new Assignment
            {
                Number = "ПОР-2026-0005",
                Title = "Проверить резервный канал связи на узле Б",
                Description = "После грозы наблюдается затухание сигнала на резервной линии транспортной сети",
                DepartmentId = departmentsByCode["TRANSPORT"],
                Status = "New",
                Urgent = true,
                Deadline = new DateTimeOffset(2026, 11, 7, 12, 0, 0, TimeSpan.FromHours(3)).ToUniversalTime(),
                CreatedAt = new DateTimeOffset(2026, 11, 5, 11, 0, 0, TimeSpan.FromHours(3)).ToUniversalTime(),
                CreatedByUserId = manager.Id,
                AssigneeUserId = null
            };

            db.Assignments.AddRange(a1, a2, a3, a4, a5);
            db.SaveChanges();

            db.StatusLogs.AddRange(
                new StatusLog { AssignmentId = a1.Id, UserId = manager.Id, OldStatus = null, NewStatus = "New", ChangedAt = a1.CreatedAt },
                new StatusLog { AssignmentId = a2.Id, UserId = manager.Id, OldStatus = null, NewStatus = "New", ChangedAt = a2.CreatedAt },
                new StatusLog { AssignmentId = a2.Id, UserId = execMonitoring.Id, OldStatus = "New", NewStatus = "InProgress", ChangedAt = a2.StartedAt!.Value },
                new StatusLog { AssignmentId = a3.Id, UserId = manager.Id, OldStatus = null, NewStatus = "New", ChangedAt = a3.CreatedAt },
                new StatusLog { AssignmentId = a3.Id, UserId = execTransport.Id, OldStatus = "New", NewStatus = "InProgress", ChangedAt = a3.StartedAt!.Value },
                new StatusLog { AssignmentId = a3.Id, UserId = execTransport.Id, OldStatus = "InProgress", NewStatus = "Closed", ChangedAt = a3.ClosedAt!.Value },
                new StatusLog { AssignmentId = a4.Id, UserId = manager.Id, OldStatus = null, NewStatus = "New", ChangedAt = a4.CreatedAt },
                new StatusLog { AssignmentId = a4.Id, UserId = manager.Id, OldStatus = "New", NewStatus = "Cancelled", ChangedAt = a4.CreatedAt.AddMinutes(35) },
                new StatusLog { AssignmentId = a5.Id, UserId = manager.Id, OldStatus = null, NewStatus = "New", ChangedAt = a5.CreatedAt }
            );
            db.SaveChanges();
        }
    }
}
