using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace infrastructure.src.persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddChurchBranchesAndMembershipTransfers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ParentChurchId",
                table: "Churches",
                type: "TEXT",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "MembershipTransfers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    UserId = table.Column<Guid>(type: "TEXT", nullable: false),
                    FromChurchId = table.Column<Guid>(type: "TEXT", nullable: false),
                    ToChurchId = table.Column<Guid>(type: "TEXT", nullable: false),
                    RequestedBy = table.Column<Guid>(type: "TEXT", nullable: false),
                    ApprovedBy = table.Column<Guid>(type: "TEXT", nullable: true),
                    RequestedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                    ApprovedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                    CompletedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                    Status = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    Reason = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    Notes = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true),
                    CreatedBy = table.Column<Guid>(type: "TEXT", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                    LastModifiedBy = table.Column<Guid>(type: "TEXT", nullable: true),
                    LastModifiedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MembershipTransfers", x => x.Id);
                    table.CheckConstraint("CK_MembershipTransfers_DifferentBranches", "\"FromChurchId\" <> \"ToChurchId\"");
                    table.ForeignKey(
                        name: "FK_MembershipTransfers_Churches_FromChurchId",
                        column: x => x.FromChurchId,
                        principalTable: "Churches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MembershipTransfers_Churches_ToChurchId",
                        column: x => x.ToChurchId,
                        principalTable: "Churches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MembershipTransfers_Users_ApprovedBy",
                        column: x => x.ApprovedBy,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MembershipTransfers_Users_RequestedBy",
                        column: x => x.RequestedBy,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MembershipTransfers_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Churches_ParentChurchId",
                table: "Churches",
                column: "ParentChurchId");

            migrationBuilder.CreateIndex(
                name: "IX_MembershipTransfers_ApprovedBy",
                table: "MembershipTransfers",
                column: "ApprovedBy");

            migrationBuilder.CreateIndex(
                name: "IX_MembershipTransfers_FromChurchId",
                table: "MembershipTransfers",
                column: "FromChurchId");

            migrationBuilder.CreateIndex(
                name: "IX_MembershipTransfers_RequestedAt",
                table: "MembershipTransfers",
                column: "RequestedAt");

            migrationBuilder.CreateIndex(
                name: "IX_MembershipTransfers_RequestedBy",
                table: "MembershipTransfers",
                column: "RequestedBy");

            migrationBuilder.CreateIndex(
                name: "IX_MembershipTransfers_Status",
                table: "MembershipTransfers",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_MembershipTransfers_ToChurchId",
                table: "MembershipTransfers",
                column: "ToChurchId");

            migrationBuilder.CreateIndex(
                name: "IX_MembershipTransfers_UserId",
                table: "MembershipTransfers",
                column: "UserId",
                unique: true,
                filter: "\"Status\" = 'Pending'");

            migrationBuilder.AddForeignKey(
                name: "FK_Churches_Churches_ParentChurchId",
                table: "Churches",
                column: "ParentChurchId",
                principalTable: "Churches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Churches_Churches_ParentChurchId",
                table: "Churches");

            migrationBuilder.DropTable(
                name: "MembershipTransfers");

            migrationBuilder.DropIndex(
                name: "IX_Churches_ParentChurchId",
                table: "Churches");

            migrationBuilder.DropColumn(
                name: "ParentChurchId",
                table: "Churches");
        }
    }
}
