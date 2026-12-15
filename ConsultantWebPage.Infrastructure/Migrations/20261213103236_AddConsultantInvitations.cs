using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ConsultantWebPage.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddConsultantInvitations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ConsultantInvitations",
                columns: table => new
                {
                    InvitationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InvitedByUserId = table.Column<int>(type: "int", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    TokenHash = table.Column<string>(type: "varchar(64)", unicode: false, maxLength: 64, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpiresAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AcceptedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RevokedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AcceptedUserId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConsultantInvitations", x => x.InvitationId);
                    table.ForeignKey(
                        name: "FK_ConsultantInvitations_Users_AcceptedUserId",
                        column: x => x.AcceptedUserId,
                        principalTable: "Users",
                        principalColumn: "UserId");
                    table.ForeignKey(
                        name: "FK_ConsultantInvitations_Users_InvitedByUserId",
                        column: x => x.InvitedByUserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LeadAssignmentHistories",
                columns: table => new
                {
                    LeadAssignmentHistoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LeadId = table.Column<int>(type: "int", nullable: false),
                    PreviousConsultantId = table.Column<int>(type: "int", nullable: true),
                    NewConsultantId = table.Column<int>(type: "int", nullable: false),
                    AssignedByUserId = table.Column<int>(type: "int", nullable: false),
                    AssignedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LeadAssignmentHistories", x => x.LeadAssignmentHistoryId);
                    table.ForeignKey(
                        name: "FK_LeadAssignmentHistories_Leads_LeadId",
                        column: x => x.LeadId,
                        principalTable: "Leads",
                        principalColumn: "InquiryId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LeadAssignmentHistories_Users_AssignedByUserId",
                        column: x => x.AssignedByUserId,
                        principalTable: "Users",
                        principalColumn: "UserId");
                    table.ForeignKey(
                        name: "FK_LeadAssignmentHistories_Users_NewConsultantId",
                        column: x => x.NewConsultantId,
                        principalTable: "Users",
                        principalColumn: "UserId");
                    table.ForeignKey(
                        name: "FK_LeadAssignmentHistories_Users_PreviousConsultantId",
                        column: x => x.PreviousConsultantId,
                        principalTable: "Users",
                        principalColumn: "UserId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_ConsultantInvitations_AcceptedUserId",
                table: "ConsultantInvitations",
                column: "AcceptedUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsultantInvitations_Email_ExpiresAtUtc",
                table: "ConsultantInvitations",
                columns: new[] { "Email", "ExpiresAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_ConsultantInvitations_InvitedByUserId_CreatedAtUtc",
                table: "ConsultantInvitations",
                columns: new[] { "InvitedByUserId", "CreatedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_ConsultantInvitations_TokenHash",
                table: "ConsultantInvitations",
                column: "TokenHash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LeadAssignmentHistories_AssignedByUserId",
                table: "LeadAssignmentHistories",
                column: "AssignedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_LeadAssignmentHistories_LeadId_AssignedAtUtc",
                table: "LeadAssignmentHistories",
                columns: new[] { "LeadId", "AssignedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_LeadAssignmentHistories_NewConsultantId",
                table: "LeadAssignmentHistories",
                column: "NewConsultantId");

            migrationBuilder.CreateIndex(
                name: "IX_LeadAssignmentHistories_PreviousConsultantId",
                table: "LeadAssignmentHistories",
                column: "PreviousConsultantId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ConsultantInvitations");

            migrationBuilder.DropTable(
                name: "LeadAssignmentHistories");
        }
    }
}
