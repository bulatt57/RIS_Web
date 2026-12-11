using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class SyncSchemaAndLifecycleFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Issue 1.2: синхронизация ролей с ТЗ (Engineer -> Executor, Dispatcher -> Viewer)
            migrationBuilder.DropCheckConstraint(
                name: "users_role_check",
                table: "users");

            migrationBuilder.Sql(@"
                UPDATE users SET role = 'Executor' WHERE role = 'Engineer';
                UPDATE users SET role = 'Viewer'   WHERE role = 'Dispatcher';
            ");

            // Issue 2.2: приведение типов строковых столбцов к varchar(N) в соответствии с db/schema.sql
            migrationBuilder.AlterColumn<string>(
                name: "code",
                table: "departments",
                type: "varchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "departments",
                type: "varchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "full_name",
                table: "users",
                type: "varchar(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "email",
                table: "users",
                type: "varchar(254)",
                maxLength: 254,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "role",
                table: "users",
                type: "varchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            // Issue 1.3: добавление password_hash в таблицу users
            migrationBuilder.AddColumn<string>(
                name: "password_hash",
                table: "users",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddCheckConstraint(
                name: "users_role_check",
                table: "users",
                sql: "role IN ('Manager', 'Executor', 'Viewer')");

            // Issue 2.2: приведение number, title, description, status в assignments к varchar(N)
            migrationBuilder.AlterColumn<string>(
                name: "number",
                table: "assignments",
                type: "varchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "title",
                table: "assignments",
                type: "varchar(80)",
                maxLength: 80,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(80)",
                oldMaxLength: 80);

            migrationBuilder.AlterColumn<string>(
                name: "description",
                table: "assignments",
                type: "varchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "status",
                table: "assignments",
                type: "varchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "New",
                oldClrType: typeof(string),
                oldType: "text",
                oldDefaultValue: "New");

            // Issue 1.3: добавление полей жизненного цикла поручения (due_date, started_at, closed_at, cancel_reason)
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "due_date",
                table: "assignments",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "started_at",
                table: "assignments",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "closed_at",
                table: "assignments",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "cancel_reason",
                table: "assignments",
                type: "varchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddCheckConstraint(
                name: "assignments_cancel_reason_len_check",
                table: "assignments",
                sql: "char_length(btrim(cancel_reason)) BETWEEN 0 AND 500");

            // Issue 2.3: индексы на created_at DESC и (status, created_at DESC)
            migrationBuilder.CreateIndex(
                name: "assignments_created_at_idx",
                table: "assignments",
                column: "created_at",
                descending: new bool[0]);

            migrationBuilder.CreateIndex(
                name: "assignments_status_created_at_idx",
                table: "assignments",
                columns: new[] { "status", "created_at" },
                descending: new[] { false, true });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "assignments_status_created_at_idx",
                table: "assignments");

            migrationBuilder.DropIndex(
                name: "assignments_created_at_idx",
                table: "assignments");

            migrationBuilder.DropCheckConstraint(
                name: "assignments_cancel_reason_len_check",
                table: "assignments");

            migrationBuilder.DropColumn(
                name: "cancel_reason",
                table: "assignments");

            migrationBuilder.DropColumn(
                name: "closed_at",
                table: "assignments");

            migrationBuilder.DropColumn(
                name: "started_at",
                table: "assignments");

            migrationBuilder.DropColumn(
                name: "due_date",
                table: "assignments");

            migrationBuilder.DropCheckConstraint(
                name: "users_role_check",
                table: "users");

            migrationBuilder.DropColumn(
                name: "password_hash",
                table: "users");

            migrationBuilder.AddCheckConstraint(
                name: "users_role_check",
                table: "users",
                sql: "role IN ('Manager', 'Engineer', 'Dispatcher')");
        }
    }
}
