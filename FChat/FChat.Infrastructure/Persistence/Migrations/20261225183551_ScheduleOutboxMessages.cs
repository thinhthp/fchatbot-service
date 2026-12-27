using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FChat.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ScheduleOutboxMessages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "next_attempt_on_utc",
                table: "outbox_messages",
                newName: "available_on_utc");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "available_on_utc",
                table: "outbox_messages",
                newName: "next_attempt_on_utc");
        }
    }
}
