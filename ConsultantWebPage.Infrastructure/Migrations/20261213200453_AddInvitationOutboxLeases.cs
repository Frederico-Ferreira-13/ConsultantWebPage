using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ConsultantWebPage.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddInvitationOutboxLeases : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "LeaseId",
                table: "InvitationOutboxMessages",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LeaseUntilUtc",
                table: "InvitationOutboxMessages",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_InvitationOutboxMessages_SentAtUtc_NextAttemptAtUtc_LeaseUntilUtc",
                table: "InvitationOutboxMessages",
                columns: new[] { "SentAtUtc", "NextAttemptAtUtc", "LeaseUntilUtc" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_InvitationOutboxMessages_SentAtUtc_NextAttemptAtUtc_LeaseUntilUtc",
                table: "InvitationOutboxMessages");

            migrationBuilder.DropColumn(
                name: "LeaseId",
                table: "InvitationOutboxMessages");

            migrationBuilder.DropColumn(
                name: "LeaseUntilUtc",
                table: "InvitationOutboxMessages");
        }
    }
}
