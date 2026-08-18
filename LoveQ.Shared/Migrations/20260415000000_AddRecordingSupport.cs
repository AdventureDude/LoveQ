using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LoveQ.Shared.Migrations
{
    /// <inheritdoc />
    public partial class AddRecordingSupport : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // ── DisplaySettings: local recordings folder ──────────────────────
            migrationBuilder.AddColumn<string>(
                name: "LocalRecordingsFolder",
                table: "DisplaySettings",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "");

            // ── PerformanceRecordings table ───────────────────────────────────
            migrationBuilder.CreateTable(
                name: "PerformanceRecordings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PerformanceId = table.Column<int>(type: "int", nullable: false),

                    // Source / transfer state
                    Source = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    TransferStatus = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    TransferFailureCount = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    TransferLastError = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TransferRetryAfter = table.Column<DateTime>(type: "datetime2", nullable: true),

                    // Priority
                    IsPriorityTransfer = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),

                    // Placeholder file
                    PlaceholderFilePath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),

                    // IP camera metadata
                    CameraName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CameraIp = table.Column<string>(type: "nvarchar(45)", maxLength: 45, nullable: true),
                    RemoteFileName = table.Column<string>(type: "nvarchar(260)", maxLength: 260, nullable: true),

                    // Local file
                    FilePath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FileName = table.Column<string>(type: "nvarchar(260)", maxLength: 260, nullable: true),

                    // OBS metadata
                    ObsSceneName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ObsCameraSource = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ObsOutputFileName = table.Column<string>(type: "nvarchar(260)", maxLength: 260, nullable: true),

                    // Timing
                    RecordingStartedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RecordingStoppedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DurationSeconds = table.Column<int>(type: "int", nullable: true),

                    // Publishing
                    IsPrimary = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    IsUploaded = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    ExternalUrl = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),

                    // Misc
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PerformanceRecordings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PerformanceRecordings_Performances_PerformanceId",
                        column: x => x.PerformanceId,
                        principalTable: "Performances",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PerformanceRecordings_PerformanceId",
                table: "PerformanceRecordings",
                column: "PerformanceId");

            // Composite index to efficiently pull the transfer queue
            // (priority DESC, CreatedAt ASC, status filter)
            migrationBuilder.CreateIndex(
                name: "IX_PerformanceRecordings_TransferQueue",
                table: "PerformanceRecordings",
                columns: new[] { "TransferStatus", "IsPriorityTransfer", "CreatedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "PerformanceRecordings");

            migrationBuilder.DropColumn(
                name: "LocalRecordingsFolder",
                table: "DisplaySettings");
        }
    }
}
