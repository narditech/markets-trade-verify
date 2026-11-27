using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NardiTech.TradeVerify.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Confirmations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ConfirmationReference = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    TradeReference = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    ProductType = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    Direction = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                    CounterpartyName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Underlying = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Notional = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Currency = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,8)", precision: 18, scale: 8, nullable: false),
                    TradeDate = table.Column<DateOnly>(type: "date", nullable: false),
                    ValueDate = table.Column<DateOnly>(type: "date", nullable: false),
                    MaturityDate = table.Column<DateOnly>(type: "date", nullable: true),
                    ReceivedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Confirmations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Trades",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TradeReference = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    ProductType = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    Direction = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                    CounterpartyName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Underlying = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Notional = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Currency = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,8)", precision: 18, scale: 8, nullable: false),
                    TradeDate = table.Column<DateOnly>(type: "date", nullable: false),
                    ValueDate = table.Column<DateOnly>(type: "date", nullable: false),
                    MaturityDate = table.Column<DateOnly>(type: "date", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    BookedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Trades", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MatchResults",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TradeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ConfirmationId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Outcome = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    PriceAbsoluteTolerance = table.Column<decimal>(type: "decimal(18,8)", precision: 18, scale: 8, nullable: false),
                    NotionalAbsoluteTolerance = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    NotionalRelativeTolerance = table.Column<decimal>(type: "decimal(9,8)", precision: 9, scale: 8, nullable: false),
                    TradeDateToleranceDays = table.Column<int>(type: "int", nullable: false),
                    ValueDateToleranceDays = table.Column<int>(type: "int", nullable: false),
                    MaturityDateToleranceDays = table.Column<int>(type: "int", nullable: false),
                    ComparedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MatchResults", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MatchResults_Confirmations_ConfirmationId",
                        column: x => x.ConfirmationId,
                        principalTable: "Confirmations",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MatchResults_Trades_TradeId",
                        column: x => x.TradeId,
                        principalTable: "Trades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Breaks",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TradeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MatchResultId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ConfirmationId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Field = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    BookedValue = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ConfirmedValue = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    DetectedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ResolvedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Breaks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Breaks_Confirmations_ConfirmationId",
                        column: x => x.ConfirmationId,
                        principalTable: "Confirmations",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Breaks_MatchResults_MatchResultId",
                        column: x => x.MatchResultId,
                        principalTable: "MatchResults",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Breaks_Trades_TradeId",
                        column: x => x.TradeId,
                        principalTable: "Trades",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Breaks_ConfirmationId",
                table: "Breaks",
                column: "ConfirmationId");

            migrationBuilder.CreateIndex(
                name: "IX_Breaks_MatchResultId",
                table: "Breaks",
                column: "MatchResultId");

            migrationBuilder.CreateIndex(
                name: "IX_Breaks_TradeId_Status",
                table: "Breaks",
                columns: new[] { "TradeId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_Confirmations_ConfirmationReference",
                table: "Confirmations",
                column: "ConfirmationReference",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Confirmations_TradeReference",
                table: "Confirmations",
                column: "TradeReference");

            migrationBuilder.CreateIndex(
                name: "IX_MatchResults_ConfirmationId",
                table: "MatchResults",
                column: "ConfirmationId");

            migrationBuilder.CreateIndex(
                name: "IX_MatchResults_TradeId",
                table: "MatchResults",
                column: "TradeId");

            migrationBuilder.CreateIndex(
                name: "IX_Trades_TradeReference",
                table: "Trades",
                column: "TradeReference",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Breaks");

            migrationBuilder.DropTable(
                name: "MatchResults");

            migrationBuilder.DropTable(
                name: "Confirmations");

            migrationBuilder.DropTable(
                name: "Trades");
        }
    }
}
