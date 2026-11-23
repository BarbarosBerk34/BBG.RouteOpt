using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BBG.RouteOpt.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Role",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Role", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "User",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_User", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WarehouseTemplates",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    RowCount = table.Column<int>(type: "int", nullable: false),
                    ColumnCount = table.Column<int>(type: "int", nullable: false),
                    AisleWidth = table.Column<double>(type: "float", nullable: false),
                    CellWidth = table.Column<double>(type: "float", nullable: false),
                    CellLength = table.Column<double>(type: "float", nullable: false),
                    LayoutConfigJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WarehouseTemplates", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RoleClaim",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoleClaim", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RoleClaim_Role_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Role",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserClaim",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserClaim", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserClaim_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserLogin",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserLogin", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_UserLogin_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserRole",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRole", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_UserRole_Role_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Role",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserRole_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserToken",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserToken", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_UserToken_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Warehouses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WarehouseTemplateId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    RowCount = table.Column<int>(type: "int", nullable: false),
                    ColumnCount = table.Column<int>(type: "int", nullable: false),
                    Width = table.Column<double>(type: "float", nullable: false),
                    Length = table.Column<double>(type: "float", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Warehouses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Warehouses_WarehouseTemplates_WarehouseTemplateId",
                        column: x => x.WarehouseTemplateId,
                        principalTable: "WarehouseTemplates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "ExperimentScenarios",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    WarehouseId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    WarehouseTemplateId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    OrderCount = table.Column<int>(type: "int", nullable: false),
                    ItemsPerOrder = table.Column<int>(type: "int", nullable: false),
                    Seed = table.Column<int>(type: "int", nullable: true),
                    ParametersJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExperimentScenarios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExperimentScenarios_WarehouseTemplates_WarehouseTemplateId",
                        column: x => x.WarehouseTemplateId,
                        principalTable: "WarehouseTemplates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_ExperimentScenarios_Warehouses_WarehouseId",
                        column: x => x.WarehouseId,
                        principalTable: "Warehouses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WarehouseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrderNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Priority = table.Column<int>(type: "int", nullable: false),
                    OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PickingStartedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PickingCompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CompletedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Orders_Warehouses_WarehouseId",
                        column: x => x.WarehouseId,
                        principalTable: "Warehouses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WarehouseCells",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WarehouseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Row = table.Column<int>(type: "int", nullable: false),
                    Column = table.Column<int>(type: "int", nullable: false),
                    CellType = table.Column<int>(type: "int", nullable: false),
                    XCoordinate = table.Column<double>(type: "float", nullable: false),
                    YCoordinate = table.Column<double>(type: "float", nullable: false),
                    IsAccessible = table.Column<bool>(type: "bit", nullable: false),
                    AisleNumber = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WarehouseCells", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WarehouseCells_Warehouses_WarehouseId",
                        column: x => x.WarehouseId,
                        principalTable: "Warehouses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ExperimentRuns",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ExperimentScenarioId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RunNumber = table.Column<int>(type: "int", nullable: false),
                    ExecutedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ExecutionDurationMs = table.Column<double>(type: "float", nullable: false),
                    AlgorithmVersion = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    InputSnapshotJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ErrorMessage = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ExecutedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExperimentRuns", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExperimentRuns_ExperimentScenarios_ExperimentScenarioId",
                        column: x => x.ExperimentScenarioId,
                        principalTable: "ExperimentScenarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OptimizationRuns",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    WarehouseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RunNumber = table.Column<int>(type: "int", nullable: false),
                    ExecutedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    AlgorithmVersion = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    InputSnapshotJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ParametersJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ErrorMessage = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ExecutedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OptimizationRuns", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OptimizationRuns_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OptimizationRuns_Warehouses_WarehouseId",
                        column: x => x.WarehouseId,
                        principalTable: "Warehouses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PickingLocations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WarehouseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WarehouseCellId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LocationCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Aisle = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Rack = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Shelf = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Position = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Side = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PickingLocations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PickingLocations_WarehouseCells_WarehouseCellId",
                        column: x => x.WarehouseCellId,
                        principalTable: "WarehouseCells",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PickingLocations_Warehouses_WarehouseId",
                        column: x => x.WarehouseId,
                        principalTable: "Warehouses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ExperimentResults",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ExperimentRunId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AlgorithmType = table.Column<int>(type: "int", nullable: false),
                    TotalDistance = table.Column<double>(type: "float", nullable: false),
                    ExecutionTimeMs = table.Column<double>(type: "float", nullable: false),
                    ImprovementPercentage = table.Column<double>(type: "float", nullable: true),
                    VisitSequenceJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RoutePathJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MetricsJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExperimentResults", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExperimentResults_ExperimentRuns_ExperimentRunId",
                        column: x => x.ExperimentRunId,
                        principalTable: "ExperimentRuns",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OptimizationResults",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OptimizationRunId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AlgorithmType = table.Column<int>(type: "int", nullable: false),
                    TotalDistance = table.Column<double>(type: "float", nullable: false),
                    ExecutionTimeMs = table.Column<double>(type: "float", nullable: false),
                    VisitSequenceJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RoutePathJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsFeasible = table.Column<bool>(type: "bit", nullable: false),
                    IsBestResult = table.Column<bool>(type: "bit", nullable: false),
                    ImprovementOverInitialPercentage = table.Column<double>(type: "float", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OptimizationResults", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OptimizationResults_OptimizationRuns_OptimizationRunId",
                        column: x => x.OptimizationRunId,
                        principalTable: "OptimizationRuns",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WarehouseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PickingLocationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Sku = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Barcode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Category = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Weight = table.Column<double>(type: "float", nullable: false),
                    Volume = table.Column<double>(type: "float", nullable: false),
                    Width = table.Column<double>(type: "float", nullable: false),
                    Height = table.Column<double>(type: "float", nullable: false),
                    Depth = table.Column<double>(type: "float", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Products_PickingLocations_PickingLocationId",
                        column: x => x.PickingLocationId,
                        principalTable: "PickingLocations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Products_Warehouses_WarehouseId",
                        column: x => x.WarehouseId,
                        principalTable: "Warehouses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrderLines",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProductId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PickingLocationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    InitialSequence = table.Column<int>(type: "int", nullable: false),
                    IsPicked = table.Column<bool>(type: "bit", nullable: false),
                    PickedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderLines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderLines_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderLines_PickingLocations_PickingLocationId",
                        column: x => x.PickingLocationId,
                        principalTable: "PickingLocations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrderLines_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Role",
                columns: new[] { "Id", "ConcurrencyStamp", "CreatedAt", "Description", "DisplayName", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), "30000000-0000-0000-0000-000000000001", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Kullanıcıları, rolleri, yetkileri ve tüm sistem modüllerini yönetir.", "Sistem Yöneticisi", "Admin", "ADMIN" },
                    { new Guid("22222222-2222-2222-2222-222222222222"), "30000000-0000-0000-0000-000000000002", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Depoları, ürünleri, toplama noktalarını ve siparişleri yönetir.", "Depo Yöneticisi", "WarehouseManager", "WAREHOUSEMANAGER" },
                    { new Guid("33333333-3333-3333-3333-333333333333"), "30000000-0000-0000-0000-000000000003", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Rota optimizasyonlarını ve akademik deneyleri yürütür, sonuçları analiz eder.", "Araştırmacı", "Researcher", "RESEARCHER" },
                    { new Guid("44444444-4444-4444-4444-444444444444"), "30000000-0000-0000-0000-000000000004", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Yetkili olduğu toplama rotalarını görüntüler ve sipariş toplama işlemlerini gerçekleştirir.", "Toplama Personeli", "Picker", "PICKER" }
                });

            migrationBuilder.InsertData(
                table: "User",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "CreatedAt", "Email", "EmailConfirmed", "FullName", "IsActive", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UpdatedAt", "UserName" },
                values: new object[,]
                {
                    { new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), 0, "20000000-0000-0000-0000-000000000001", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "Sistem Yöneticisi", true, true, null, null, "ADMIN", "AQAAAAIAAYagAAAAENig/FW4y6NnDSOuhEY7a+PWWaRJmQqr5Ny1Bu/JDHxFY8KezTrCawyKsa5Nj1P/JA==", null, false, "10000000-0000-0000-0000-000000000001", false, null, "admin" },
                    { new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), 0, "20000000-0000-0000-0000-000000000002", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "Depo Yöneticisi", true, true, null, null, "WAREHOUSEMANAGER", "AQAAAAIAAYagAAAAEFItkRWL5FclpDWvtD7ozAYbcVaFdJZ8ZwQAZF7OXvQx4zsBQABIXP8WuRJvwHaU0w==", null, false, "10000000-0000-0000-0000-000000000002", false, null, "warehousemanager" },
                    { new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"), 0, "20000000-0000-0000-0000-000000000003", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "Araştırmacı", true, true, null, null, "RESEARCHER", "AQAAAAIAAYagAAAAEMeMlMO48hzQ5SyBx1c9ObbPCv0w+UDVMEy079qpq5TsspA9L+49EATvp0NefT0a5A==", null, false, "10000000-0000-0000-0000-000000000003", false, null, "researcher" },
                    { new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"), 0, "20000000-0000-0000-0000-000000000004", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, false, "Depo Toplama Personeli", true, true, null, null, "PICKER", "AQAAAAIAAYagAAAAEG2iHyaNpryhOtspkCUkS9brtvpZAiDMdEpRXPkAqwTsRzv4wCVxmR1woSmdDeUAkg==", null, false, "10000000-0000-0000-0000-000000000004", false, null, "picker" }
                });

            migrationBuilder.InsertData(
                table: "RoleClaim",
                columns: new[] { "Id", "ClaimType", "ClaimValue", "RoleId" },
                values: new object[,]
                {
                    { 1, "permission", "dashboard.view", new Guid("11111111-1111-1111-1111-111111111111") },
                    { 2, "permission", "warehouses.view", new Guid("11111111-1111-1111-1111-111111111111") },
                    { 3, "permission", "warehouses.create", new Guid("11111111-1111-1111-1111-111111111111") },
                    { 4, "permission", "warehouses.edit", new Guid("11111111-1111-1111-1111-111111111111") },
                    { 5, "permission", "warehouses.delete", new Guid("11111111-1111-1111-1111-111111111111") },
                    { 6, "permission", "warehouseLayouts.view", new Guid("11111111-1111-1111-1111-111111111111") },
                    { 7, "permission", "warehouseLayouts.manage", new Guid("11111111-1111-1111-1111-111111111111") },
                    { 8, "permission", "products.view", new Guid("11111111-1111-1111-1111-111111111111") },
                    { 9, "permission", "products.create", new Guid("11111111-1111-1111-1111-111111111111") },
                    { 10, "permission", "products.edit", new Guid("11111111-1111-1111-1111-111111111111") },
                    { 11, "permission", "products.delete", new Guid("11111111-1111-1111-1111-111111111111") },
                    { 12, "permission", "pickingLocations.view", new Guid("11111111-1111-1111-1111-111111111111") },
                    { 13, "permission", "pickingLocations.manage", new Guid("11111111-1111-1111-1111-111111111111") },
                    { 14, "permission", "orders.view", new Guid("11111111-1111-1111-1111-111111111111") },
                    { 15, "permission", "orders.create", new Guid("11111111-1111-1111-1111-111111111111") },
                    { 16, "permission", "orders.edit", new Guid("11111111-1111-1111-1111-111111111111") },
                    { 17, "permission", "orders.cancel", new Guid("11111111-1111-1111-1111-111111111111") },
                    { 18, "permission", "optimizations.view", new Guid("11111111-1111-1111-1111-111111111111") },
                    { 19, "permission", "optimizations.execute", new Guid("11111111-1111-1111-1111-111111111111") },
                    { 20, "permission", "experiments.view", new Guid("11111111-1111-1111-1111-111111111111") },
                    { 21, "permission", "experiments.manage", new Guid("11111111-1111-1111-1111-111111111111") },
                    { 22, "permission", "experiments.execute", new Guid("11111111-1111-1111-1111-111111111111") },
                    { 23, "permission", "picking.view", new Guid("11111111-1111-1111-1111-111111111111") },
                    { 24, "permission", "picking.start", new Guid("11111111-1111-1111-1111-111111111111") },
                    { 25, "permission", "picking.complete", new Guid("11111111-1111-1111-1111-111111111111") },
                    { 26, "permission", "users.view", new Guid("11111111-1111-1111-1111-111111111111") },
                    { 27, "permission", "users.create", new Guid("11111111-1111-1111-1111-111111111111") },
                    { 28, "permission", "users.edit", new Guid("11111111-1111-1111-1111-111111111111") },
                    { 29, "permission", "users.deactivate", new Guid("11111111-1111-1111-1111-111111111111") },
                    { 30, "permission", "roles.view", new Guid("11111111-1111-1111-1111-111111111111") },
                    { 31, "permission", "roles.manage", new Guid("11111111-1111-1111-1111-111111111111") },
                    { 32, "permission", "roles.permissions.manage", new Guid("11111111-1111-1111-1111-111111111111") },
                    { 33, "permission", "dashboard.view", new Guid("22222222-2222-2222-2222-222222222222") },
                    { 34, "permission", "warehouses.view", new Guid("22222222-2222-2222-2222-222222222222") },
                    { 35, "permission", "warehouses.create", new Guid("22222222-2222-2222-2222-222222222222") },
                    { 36, "permission", "warehouses.edit", new Guid("22222222-2222-2222-2222-222222222222") },
                    { 37, "permission", "warehouses.delete", new Guid("22222222-2222-2222-2222-222222222222") },
                    { 38, "permission", "warehouseLayouts.view", new Guid("22222222-2222-2222-2222-222222222222") },
                    { 39, "permission", "warehouseLayouts.manage", new Guid("22222222-2222-2222-2222-222222222222") },
                    { 40, "permission", "products.view", new Guid("22222222-2222-2222-2222-222222222222") },
                    { 41, "permission", "products.create", new Guid("22222222-2222-2222-2222-222222222222") },
                    { 42, "permission", "products.edit", new Guid("22222222-2222-2222-2222-222222222222") },
                    { 43, "permission", "products.delete", new Guid("22222222-2222-2222-2222-222222222222") },
                    { 44, "permission", "pickingLocations.view", new Guid("22222222-2222-2222-2222-222222222222") },
                    { 45, "permission", "pickingLocations.manage", new Guid("22222222-2222-2222-2222-222222222222") },
                    { 46, "permission", "orders.view", new Guid("22222222-2222-2222-2222-222222222222") },
                    { 47, "permission", "orders.create", new Guid("22222222-2222-2222-2222-222222222222") },
                    { 48, "permission", "orders.edit", new Guid("22222222-2222-2222-2222-222222222222") },
                    { 49, "permission", "orders.cancel", new Guid("22222222-2222-2222-2222-222222222222") },
                    { 50, "permission", "optimizations.view", new Guid("22222222-2222-2222-2222-222222222222") },
                    { 51, "permission", "optimizations.execute", new Guid("22222222-2222-2222-2222-222222222222") },
                    { 52, "permission", "dashboard.view", new Guid("33333333-3333-3333-3333-333333333333") },
                    { 53, "permission", "warehouses.view", new Guid("33333333-3333-3333-3333-333333333333") },
                    { 54, "permission", "warehouseLayouts.view", new Guid("33333333-3333-3333-3333-333333333333") },
                    { 55, "permission", "products.view", new Guid("33333333-3333-3333-3333-333333333333") },
                    { 56, "permission", "pickingLocations.view", new Guid("33333333-3333-3333-3333-333333333333") },
                    { 57, "permission", "orders.view", new Guid("33333333-3333-3333-3333-333333333333") },
                    { 58, "permission", "optimizations.view", new Guid("33333333-3333-3333-3333-333333333333") },
                    { 59, "permission", "optimizations.execute", new Guid("33333333-3333-3333-3333-333333333333") },
                    { 60, "permission", "experiments.view", new Guid("33333333-3333-3333-3333-333333333333") },
                    { 61, "permission", "experiments.manage", new Guid("33333333-3333-3333-3333-333333333333") },
                    { 62, "permission", "experiments.execute", new Guid("33333333-3333-3333-3333-333333333333") },
                    { 63, "permission", "dashboard.view", new Guid("44444444-4444-4444-4444-444444444444") },
                    { 64, "permission", "picking.view", new Guid("44444444-4444-4444-4444-444444444444") },
                    { 65, "permission", "picking.start", new Guid("44444444-4444-4444-4444-444444444444") },
                    { 66, "permission", "picking.complete", new Guid("44444444-4444-4444-4444-444444444444") }
                });

            migrationBuilder.InsertData(
                table: "UserRole",
                columns: new[] { "RoleId", "UserId" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa") },
                    { new Guid("22222222-2222-2222-2222-222222222222"), new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb") },
                    { new Guid("33333333-3333-3333-3333-333333333333"), new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc") },
                    { new Guid("44444444-4444-4444-4444-444444444444"), new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd") }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ExperimentResults_ExperimentRunId_AlgorithmType",
                table: "ExperimentResults",
                columns: new[] { "ExperimentRunId", "AlgorithmType" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ExperimentRuns_ExecutedAt",
                table: "ExperimentRuns",
                column: "ExecutedAt");

            migrationBuilder.CreateIndex(
                name: "IX_ExperimentRuns_ExperimentScenarioId_RunNumber",
                table: "ExperimentRuns",
                columns: new[] { "ExperimentScenarioId", "RunNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ExperimentRuns_Status",
                table: "ExperimentRuns",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_ExperimentScenarios_Name",
                table: "ExperimentScenarios",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_ExperimentScenarios_WarehouseId",
                table: "ExperimentScenarios",
                column: "WarehouseId");

            migrationBuilder.CreateIndex(
                name: "IX_ExperimentScenarios_WarehouseTemplateId",
                table: "ExperimentScenarios",
                column: "WarehouseTemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_OptimizationResults_OptimizationRunId_AlgorithmType",
                table: "OptimizationResults",
                columns: new[] { "OptimizationRunId", "AlgorithmType" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OptimizationRuns_ExecutedAt",
                table: "OptimizationRuns",
                column: "ExecutedAt");

            migrationBuilder.CreateIndex(
                name: "IX_OptimizationRuns_OrderId",
                table: "OptimizationRuns",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OptimizationRuns_Status",
                table: "OptimizationRuns",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_OptimizationRuns_WarehouseId",
                table: "OptimizationRuns",
                column: "WarehouseId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderLines_OrderId_InitialSequence",
                table: "OrderLines",
                columns: new[] { "OrderId", "InitialSequence" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderLines_OrderId_ProductId_PickingLocationId",
                table: "OrderLines",
                columns: new[] { "OrderId", "ProductId", "PickingLocationId" });

            migrationBuilder.CreateIndex(
                name: "IX_OrderLines_PickingLocationId",
                table: "OrderLines",
                column: "PickingLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderLines_ProductId",
                table: "OrderLines",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CompletedByUserId",
                table: "Orders",
                column: "CompletedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_OrderNumber",
                table: "Orders",
                column: "OrderNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Orders_Status",
                table: "Orders",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_WarehouseId",
                table: "Orders",
                column: "WarehouseId");

            migrationBuilder.CreateIndex(
                name: "IX_PickingLocations_WarehouseCellId",
                table: "PickingLocations",
                column: "WarehouseCellId");

            migrationBuilder.CreateIndex(
                name: "IX_PickingLocations_WarehouseId_LocationCode",
                table: "PickingLocations",
                columns: new[] { "WarehouseId", "LocationCode" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_PickingLocationId",
                table: "Products",
                column: "PickingLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_WarehouseId_Sku",
                table: "Products",
                columns: new[] { "WarehouseId", "Sku" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "Role",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_RoleClaim_RoleId",
                table: "RoleClaim",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "User",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "User",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_UserClaim_UserId",
                table: "UserClaim",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserLogin_UserId",
                table: "UserLogin",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRole_RoleId",
                table: "UserRole",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_WarehouseCells_WarehouseId_Row_Column",
                table: "WarehouseCells",
                columns: new[] { "WarehouseId", "Row", "Column" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Warehouses_Code",
                table: "Warehouses",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Warehouses_WarehouseTemplateId",
                table: "Warehouses",
                column: "WarehouseTemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_WarehouseTemplates_Code",
                table: "WarehouseTemplates",
                column: "Code",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ExperimentResults");

            migrationBuilder.DropTable(
                name: "OptimizationResults");

            migrationBuilder.DropTable(
                name: "OrderLines");

            migrationBuilder.DropTable(
                name: "RoleClaim");

            migrationBuilder.DropTable(
                name: "UserClaim");

            migrationBuilder.DropTable(
                name: "UserLogin");

            migrationBuilder.DropTable(
                name: "UserRole");

            migrationBuilder.DropTable(
                name: "UserToken");

            migrationBuilder.DropTable(
                name: "ExperimentRuns");

            migrationBuilder.DropTable(
                name: "OptimizationRuns");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Role");

            migrationBuilder.DropTable(
                name: "User");

            migrationBuilder.DropTable(
                name: "ExperimentScenarios");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "PickingLocations");

            migrationBuilder.DropTable(
                name: "WarehouseCells");

            migrationBuilder.DropTable(
                name: "Warehouses");

            migrationBuilder.DropTable(
                name: "WarehouseTemplates");
        }
    }
}
