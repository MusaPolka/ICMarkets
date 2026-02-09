using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ICMarkets.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BlockchainSnapshots",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Network = table.Column<int>(type: "INTEGER", nullable: false),
                    Height = table.Column<long>(type: "INTEGER", nullable: false),
                    Hash = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                    Time = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ReceivedTime = table.Column<DateTime>(type: "TEXT", nullable: true),
                    PreviousHash = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                    PreviousUrl = table.Column<string>(type: "TEXT", nullable: false),
                    LatestUrl = table.Column<string>(type: "TEXT", nullable: false),
                    PeerCount = table.Column<int>(type: "INTEGER", nullable: false),
                    UnconfirmedCount = table.Column<int>(type: "INTEGER", nullable: false),
                    PercentMined = table.Column<double>(type: "REAL", nullable: true),
                    HighFeePerKb = table.Column<long>(type: "INTEGER", nullable: true),
                    MediumFeePerKb = table.Column<long>(type: "INTEGER", nullable: true),
                    LowFeePerKb = table.Column<long>(type: "INTEGER", nullable: true),
                    HighGasPrice = table.Column<long>(type: "INTEGER", nullable: true),
                    MediumGasPrice = table.Column<long>(type: "INTEGER", nullable: true),
                    LowGasPrice = table.Column<long>(type: "INTEGER", nullable: true),
                    LastForkHeight = table.Column<long>(type: "INTEGER", nullable: true),
                    LastForkHash = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    RawJsonData = table.Column<string>(type: "TEXT", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BlockchainSnapshots", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BlockchainSnapshots_Height",
                table: "BlockchainSnapshots",
                column: "Height");

            migrationBuilder.CreateIndex(
                name: "IX_BlockchainSnapshots_Network_CreatedAt",
                table: "BlockchainSnapshots",
                columns: new[] { "Network", "CreatedAt" },
                descending: new[] { false, true });

            migrationBuilder.CreateIndex(
                name: "IX_BlockchainSnapshots_Time",
                table: "BlockchainSnapshots",
                column: "Time");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BlockchainSnapshots");
        }
    }
}
