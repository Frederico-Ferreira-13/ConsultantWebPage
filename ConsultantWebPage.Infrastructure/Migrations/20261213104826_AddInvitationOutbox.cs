using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ConsultantWebPage.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddInvitationOutbox : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddUniqueConstraint(
                name: "AK_ConsultantInvitations_TokenHash",
                table: "ConsultantInvitations",
                column: "TokenHash");

            migrationBuilder.CreateTable(
                name: "InvitationOutboxMessages",
                columns: table => new
                {
                    OutboxMessageId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InvitationTokenHash = table.Column<string>(type: "varchar(64)", unicode: false, maxLength: 64, nullable: false),
                    RecipientEmail = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    RecipientName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ProtectedToken = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SentAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NextAttemptAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AttemptCount = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    LastError = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InvitationOutboxMessages", x => x.OutboxMessageId);
                    table.ForeignKey(
                        name: "FK_InvitationOutboxMessages_ConsultantInvitations_InvitationTokenHash",
                        column: x => x.InvitationTokenHash,
                        principalTable: "ConsultantInvitations",
                        principalColumn: "TokenHash",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_InvitationOutboxMessages_InvitationTokenHash",
                table: "InvitationOutboxMessages",
                column: "InvitationTokenHash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_InvitationOutboxMessages_SentAtUtc_NextAttemptAtUtc_CreatedAtUtc",
                table: "InvitationOutboxMessages",
                columns: new[] { "SentAtUtc", "NextAttemptAtUtc", "CreatedAtUtc" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InvitationOutboxMessages");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_ConsultantInvitations_TokenHash",
                table: "ConsultantInvitations");
        }
    }
}
