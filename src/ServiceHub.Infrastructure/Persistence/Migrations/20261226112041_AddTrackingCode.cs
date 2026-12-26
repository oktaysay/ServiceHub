using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceHub.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddTrackingCode : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TrackingCode",
                table: "ServiceTickets",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.Sql(
                """
                UPDATE "ServiceTickets"
                SET "TrackingCode" = upper(substr(md5(random()::text || "Id"::text), 1, 10));
                """);

            migrationBuilder.CreateIndex(
                name: "IX_ServiceTickets_TrackingCode",
                table: "ServiceTickets",
                column: "TrackingCode",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ServiceTickets_TrackingCode",
                table: "ServiceTickets");

            migrationBuilder.DropColumn(
                name: "TrackingCode",
                table: "ServiceTickets");
        }
    }
}
