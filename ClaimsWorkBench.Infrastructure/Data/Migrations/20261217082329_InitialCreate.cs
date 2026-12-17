using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClaimsWorkBench.Infrastructure.Data.Migrations;

/// <inheritdoc />
public partial class _20261217082329_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Adjusters",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                EmployeeId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                FullName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                MarketCode = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Adjusters", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Claimants",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                PhoneNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                CountryCode = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Claimants", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Policies",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                PolicyNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                PolicyHolderName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                CoverageType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                CoverageLimit = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                Deductible = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                CurrencyCode = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                StartDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                EndDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Policies", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Repairers",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                ContactPerson = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                PhoneNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                MarketCode = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Repairers", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Claims",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ClaimNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                ClaimType = table.Column<int>(type: "int", nullable: false),
                Status = table.Column<int>(type: "int", nullable: false),
                ClaimantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                PolicyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                AdjusterId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                RepairerId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                IncidentDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                ReportedDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                IncidentDescription = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                IncidentLocation = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                EstimatedReserve = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                AmountPaid = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                CurrencyCode = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Claims", x => x.Id);
                table.ForeignKey(
                    name: "FK_Claims_Adjusters_AdjusterId",
                    column: x => x.AdjusterId,
                    principalTable: "Adjusters",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "FK_Claims_Claimants_ClaimantId",
                    column: x => x.ClaimantId,
                    principalTable: "Claimants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Claims_Policies_PolicyId",
                    column: x => x.PolicyId,
                    principalTable: "Policies",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Claims_Repairers_RepairerId",
                    column: x => x.RepairerId,
                    principalTable: "Repairers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
            });

        migrationBuilder.CreateTable(
            name: "ClaimDocuments",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ClaimId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                FileName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                StorageKey = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                ContentType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                FileSize = table.Column<long>(type: "bigint", nullable: false),
                DocumentType = table.Column<int>(type: "int", nullable: false),
                UploadedByAdjusterId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ClaimDocuments", x => x.Id);
                table.ForeignKey(
                    name: "FK_ClaimDocuments_Adjusters_UploadedByAdjusterId",
                    column: x => x.UploadedByAdjusterId,
                    principalTable: "Adjusters",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "FK_ClaimDocuments_Claims_ClaimId",
                    column: x => x.ClaimId,
                    principalTable: "Claims",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ClaimEvents",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ClaimId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                EventType = table.Column<int>(type: "int", nullable: false),
                PreviousStatus = table.Column<int>(type: "int", nullable: true),
                NewStatus = table.Column<int>(type: "int", nullable: true),
                Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                AdjusterId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ClaimEvents", x => x.Id);
                table.ForeignKey(
                    name: "FK_ClaimEvents_Adjusters_AdjusterId",
                    column: x => x.AdjusterId,
                    principalTable: "Adjusters",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "FK_ClaimEvents_Claims_ClaimId",
                    column: x => x.ClaimId,
                    principalTable: "Claims",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Adjusters_EmployeeId",
            table: "Adjusters",
            column: "EmployeeId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Claimants_Email",
            table: "Claimants",
            column: "Email");

        migrationBuilder.CreateIndex(
            name: "IX_ClaimDocuments_ClaimId",
            table: "ClaimDocuments",
            column: "ClaimId");

        migrationBuilder.CreateIndex(
            name: "IX_ClaimDocuments_UploadedByAdjusterId",
            table: "ClaimDocuments",
            column: "UploadedByAdjusterId");

        migrationBuilder.CreateIndex(
            name: "IX_ClaimEvents_AdjusterId",
            table: "ClaimEvents",
            column: "AdjusterId");

        migrationBuilder.CreateIndex(
            name: "IX_ClaimEvents_ClaimId",
            table: "ClaimEvents",
            column: "ClaimId");

        migrationBuilder.CreateIndex(
            name: "IX_ClaimEvents_CreatedAtUtc",
            table: "ClaimEvents",
            column: "CreatedAtUtc");

        migrationBuilder.CreateIndex(
            name: "IX_Claims_AdjusterId",
            table: "Claims",
            column: "AdjusterId");

        migrationBuilder.CreateIndex(
            name: "IX_Claims_ClaimantId",
            table: "Claims",
            column: "ClaimantId");

        migrationBuilder.CreateIndex(
            name: "IX_Claims_ClaimNumber",
            table: "Claims",
            column: "ClaimNumber",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Claims_PolicyId",
            table: "Claims",
            column: "PolicyId");

        migrationBuilder.CreateIndex(
            name: "IX_Claims_RepairerId",
            table: "Claims",
            column: "RepairerId");

        migrationBuilder.CreateIndex(
            name: "IX_Claims_ReportedDate",
            table: "Claims",
            column: "ReportedDate");

        migrationBuilder.CreateIndex(
            name: "IX_Claims_Status",
            table: "Claims",
            column: "Status");

        migrationBuilder.CreateIndex(
            name: "IX_Policies_PolicyNumber",
            table: "Policies",
            column: "PolicyNumber",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Repairers_Name",
            table: "Repairers",
            column: "Name");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "ClaimDocuments");

        migrationBuilder.DropTable(
            name: "ClaimEvents");

        migrationBuilder.DropTable(
            name: "Claims");

        migrationBuilder.DropTable(
            name: "Adjusters");

        migrationBuilder.DropTable(
            name: "Claimants");

        migrationBuilder.DropTable(
            name: "Policies");

        migrationBuilder.DropTable(
            name: "Repairers");
    }
}
