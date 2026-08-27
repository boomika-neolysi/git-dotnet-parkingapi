using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ParkingAPI.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "drivermasters",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PhoneNo1 = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PhoneNo2 = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Description = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    RefOrgId = table.Column<int>(type: "int", nullable: true),
                    RefHoldingId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    RefCreatedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    RefModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    IsDeleted = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    RowVersion = table.Column<DateTime>(type: "timestamp(6)", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_drivermasters", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "locations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Address1 = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Address2 = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Address3 = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Address4 = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    RefOrgId = table.Column<int>(type: "int", nullable: true),
                    RefHoldingId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    RefCreatedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    RefModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    IsDeleted = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    RowVersion = table.Column<DateTime>(type: "timestamp(6)", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_locations", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "references",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Description = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    RefOrgId = table.Column<int>(type: "int", nullable: true),
                    RefHoldingId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    RefCreatedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    RefModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    IsDeleted = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    RowVersion = table.Column<DateTime>(type: "timestamp(6)", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_references", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "roles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    RoleName = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Description = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    RefOrgId = table.Column<int>(type: "int", nullable: true),
                    RefHoldingId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    RefCreatedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    RefModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    IsDeleted = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    RowVersion = table.Column<DateTime>(type: "timestamp(6)", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_roles", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "holdings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    RefLocationId = table.Column<int>(type: "int", nullable: true),
                    Mobile = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Email = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Description = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    RefOrgId = table.Column<int>(type: "int", nullable: true),
                    RefHoldingId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    RefCreatedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    RefModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    IsDeleted = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    RowVersion = table.Column<DateTime>(type: "timestamp(6)", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_holdings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_holdings_locations_RefLocationId",
                        column: x => x.RefLocationId,
                        principalTable: "locations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "referencelists",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Description = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    RefReferenceId = table.Column<int>(type: "int", nullable: true),
                    ReferencelistId = table.Column<int>(type: "int", nullable: true),
                    RefOrgId = table.Column<int>(type: "int", nullable: true),
                    RefHoldingId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    RefCreatedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    RefModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    IsDeleted = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    RowVersion = table.Column<DateTime>(type: "timestamp(6)", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_referencelists", x => x.Id);
                    table.ForeignKey(
                        name: "FK_referencelists_referencelists_ReferencelistId",
                        column: x => x.ReferencelistId,
                        principalTable: "referencelists",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_referencelists_references_RefReferenceId",
                        column: x => x.RefReferenceId,
                        principalTable: "references",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "devices",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    DeviceNo = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    DeviceName = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Brand = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IpAddress = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PaperSize = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    RefRldeviceTypeId = table.Column<int>(type: "int", nullable: true),
                    Description = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    RefOrgId = table.Column<int>(type: "int", nullable: true),
                    RefHoldingId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    RefCreatedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    RefModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    IsDeleted = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    RowVersion = table.Column<DateTime>(type: "timestamp(6)", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_devices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_devices_referencelists_RefRldeviceTypeId",
                        column: x => x.RefRldeviceTypeId,
                        principalTable: "referencelists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "orgs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    RefLocationId = table.Column<int>(type: "int", nullable: true),
                    Mobile = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Email = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    RefRlPlanTypeId = table.Column<int>(type: "int", nullable: true),
                    Status = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Logo = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    RefOrgId = table.Column<int>(type: "int", nullable: true),
                    RefHoldingId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    RefCreatedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    RefModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    IsDeleted = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    RowVersion = table.Column<DateTime>(type: "timestamp(6)", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_orgs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_orgs_holdings_RefHoldingId",
                        column: x => x.RefHoldingId,
                        principalTable: "holdings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_orgs_locations_RefLocationId",
                        column: x => x.RefLocationId,
                        principalTable: "locations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_orgs_referencelists_RefRlPlanTypeId",
                        column: x => x.RefRlPlanTypeId,
                        principalTable: "referencelists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "vehiclemasters",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    VehicleNo = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    VehicleDesc = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    RefRlvehicleTypeId = table.Column<int>(type: "int", nullable: true),
                    RefOrgId = table.Column<int>(type: "int", nullable: true),
                    RefHoldingId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    RefCreatedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    RefModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    IsDeleted = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    RowVersion = table.Column<DateTime>(type: "timestamp(6)", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_vehiclemasters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_vehiclemasters_referencelists_RefRlvehicleTypeId",
                        column: x => x.RefRlvehicleTypeId,
                        principalTable: "referencelists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "parkingzonemasters",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Description = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    RefLocationId = table.Column<int>(type: "int", nullable: true),
                    RefRlPaymentTypeId = table.Column<int>(type: "int", nullable: true),
                    RefRlTariffTypeId = table.Column<int>(type: "int", nullable: true),
                    HoldingId = table.Column<int>(type: "int", nullable: true),
                    OrgId = table.Column<int>(type: "int", nullable: true),
                    RefOrgId = table.Column<int>(type: "int", nullable: true),
                    RefHoldingId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    RefCreatedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    RefModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    IsDeleted = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    RowVersion = table.Column<DateTime>(type: "timestamp(6)", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_parkingzonemasters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_parkingzonemasters_holdings_HoldingId",
                        column: x => x.HoldingId,
                        principalTable: "holdings",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_parkingzonemasters_locations_RefLocationId",
                        column: x => x.RefLocationId,
                        principalTable: "locations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_parkingzonemasters_orgs_OrgId",
                        column: x => x.OrgId,
                        principalTable: "orgs",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_parkingzonemasters_referencelists_RefRlPaymentTypeId",
                        column: x => x.RefRlPaymentTypeId,
                        principalTable: "referencelists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_parkingzonemasters_referencelists_RefRlTariffTypeId",
                        column: x => x.RefRlTariffTypeId,
                        principalTable: "referencelists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    UserName = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PasswordHash = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PasswordSalt = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Email = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    MobileNo = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Comments = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    LastLoginDate = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    RefreshToken = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    RefreshTokenExpiry = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    NotificationId = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    RefOrgId = table.Column<int>(type: "int", nullable: true),
                    RefHoldingId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    RefCreatedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    RefModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    IsDeleted = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    RowVersion = table.Column<DateTime>(type: "timestamp(6)", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_users", x => x.Id);
                    table.ForeignKey(
                        name: "FK_users_holdings_RefHoldingId",
                        column: x => x.RefHoldingId,
                        principalTable: "holdings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_users_orgs_RefOrgId",
                        column: x => x.RefOrgId,
                        principalTable: "orgs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_users_users_RefCreatedBy",
                        column: x => x.RefCreatedBy,
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_users_users_RefModifiedBy",
                        column: x => x.RefModifiedBy,
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "parkingzonecapacities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    RefParkingZoneMasterId = table.Column<int>(type: "int", nullable: false),
                    RefRlvehicleTypeId = table.Column<int>(type: "int", nullable: true),
                    MaxCapacity = table.Column<int>(type: "int", nullable: true),
                    Description = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    RefOrgId = table.Column<int>(type: "int", nullable: true),
                    RefHoldingId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    RefCreatedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    RefModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    IsDeleted = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    RowVersion = table.Column<DateTime>(type: "timestamp(6)", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_parkingzonecapacities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_parkingzonecapacities_parkingzonemasters_RefParkingZoneMaste~",
                        column: x => x.RefParkingZoneMasterId,
                        principalTable: "parkingzonemasters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_parkingzonecapacities_referencelists_RefRlvehicleTypeId",
                        column: x => x.RefRlvehicleTypeId,
                        principalTable: "referencelists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "tariffs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    RefRlvehicleTypeId = table.Column<int>(type: "int", nullable: true),
                    FromHour = table.Column<int>(type: "int", nullable: false),
                    ToHour = table.Column<int>(type: "int", nullable: false),
                    Rate = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    IsPeakHours = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    DayOfWeek = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    RefParkingZoneMasterId = table.Column<int>(type: "int", nullable: true),
                    HoldingId = table.Column<int>(type: "int", nullable: true),
                    OrgId = table.Column<int>(type: "int", nullable: true),
                    RefOrgId = table.Column<int>(type: "int", nullable: true),
                    RefHoldingId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    RefCreatedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    RefModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    IsDeleted = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    RowVersion = table.Column<DateTime>(type: "timestamp(6)", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tariffs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tariffs_holdings_HoldingId",
                        column: x => x.HoldingId,
                        principalTable: "holdings",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_tariffs_orgs_OrgId",
                        column: x => x.OrgId,
                        principalTable: "orgs",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_tariffs_parkingzonemasters_RefParkingZoneMasterId",
                        column: x => x.RefParkingZoneMasterId,
                        principalTable: "parkingzonemasters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tariffs_referencelists_RefRlvehicleTypeId",
                        column: x => x.RefRlvehicleTypeId,
                        principalTable: "referencelists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AuditLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    EntityType = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    EntityId = table.Column<int>(type: "int", nullable: false),
                    EntityName = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Action = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    OldValues = table.Column<string>(type: "json", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    NewValues = table.Column<string>(type: "json", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ChangedFields = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PerformedByUserId = table.Column<int>(type: "int", nullable: true),
                    PerformedByUserName = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IpAddress = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    UserAgent = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Timestamp = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AuditLogs_users_PerformedByUserId",
                        column: x => x.PerformedByUserId,
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "deviceusermappings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    RefDeviceId = table.Column<int>(type: "int", nullable: true),
                    RefUserId = table.Column<int>(type: "int", nullable: true),
                    RefOrgId = table.Column<int>(type: "int", nullable: true),
                    RefHoldingId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    RefCreatedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    RefModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    IsDeleted = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    RowVersion = table.Column<DateTime>(type: "timestamp(6)", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_deviceusermappings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_deviceusermappings_devices_RefDeviceId",
                        column: x => x.RefDeviceId,
                        principalTable: "devices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_deviceusermappings_users_RefUserId",
                        column: x => x.RefUserId,
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "roleusermappings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    RefRoleId = table.Column<int>(type: "int", nullable: true),
                    RefUserId = table.Column<int>(type: "int", nullable: true),
                    RefOrgId = table.Column<int>(type: "int", nullable: true),
                    RefHoldingId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    RefCreatedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    RefModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    IsDeleted = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    RowVersion = table.Column<DateTime>(type: "timestamp(6)", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_roleusermappings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_roleusermappings_roles_RefRoleId",
                        column: x => x.RefRoleId,
                        principalTable: "roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_roleusermappings_users_RefUserId",
                        column: x => x.RefUserId,
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "userparkingzonemappings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    RefParkingZoneMasterId = table.Column<int>(type: "int", nullable: true),
                    RefUserId = table.Column<int>(type: "int", nullable: true),
                    RefOrgId = table.Column<int>(type: "int", nullable: true),
                    RefHoldingId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    RefCreatedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    RefModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    IsDeleted = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    RowVersion = table.Column<DateTime>(type: "timestamp(6)", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_userparkingzonemappings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_userparkingzonemappings_parkingzonemasters_RefParkingZoneMas~",
                        column: x => x.RefParkingZoneMasterId,
                        principalTable: "parkingzonemasters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_userparkingzonemappings_users_RefUserId",
                        column: x => x.RefUserId,
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "tickets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    InTime = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    OutTime = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    IsAdjusted = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    FeeAmount = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    IsExempted = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    RefRlmodeOfBillId = table.Column<int>(type: "int", nullable: true),
                    RefRlexemptedTypeId = table.Column<int>(type: "int", nullable: true),
                    Description = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    TicketNo = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PrintCount = table.Column<int>(type: "int", nullable: true, defaultValue: 0),
                    RefVehicleMasterId = table.Column<int>(type: "int", nullable: false),
                    RefParkingZoneMasterId = table.Column<int>(type: "int", nullable: true),
                    Status = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    RefTariffId = table.Column<int>(type: "int", nullable: true),
                    RefDriverMasterId = table.Column<int>(type: "int", nullable: true),
                    RefOrgId = table.Column<int>(type: "int", nullable: true),
                    RefHoldingId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    RefCreatedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    RefModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    IsDeleted = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    RowVersion = table.Column<DateTime>(type: "timestamp(6)", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tickets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tickets_drivermasters_RefDriverMasterId",
                        column: x => x.RefDriverMasterId,
                        principalTable: "drivermasters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_tickets_holdings_RefHoldingId",
                        column: x => x.RefHoldingId,
                        principalTable: "holdings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tickets_orgs_RefOrgId",
                        column: x => x.RefOrgId,
                        principalTable: "orgs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tickets_parkingzonemasters_RefParkingZoneMasterId",
                        column: x => x.RefParkingZoneMasterId,
                        principalTable: "parkingzonemasters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_tickets_referencelists_RefRlexemptedTypeId",
                        column: x => x.RefRlexemptedTypeId,
                        principalTable: "referencelists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tickets_referencelists_RefRlmodeOfBillId",
                        column: x => x.RefRlmodeOfBillId,
                        principalTable: "referencelists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tickets_tariffs_RefTariffId",
                        column: x => x.RefTariffId,
                        principalTable: "tariffs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tickets_vehiclemasters_RefVehicleMasterId",
                        column: x => x.RefVehicleMasterId,
                        principalTable: "vehiclemasters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "paymentadjustments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    RefTicketId = table.Column<int>(type: "int", nullable: true),
                    AdjustedAmount = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    PurchasedAmount = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    PurchaseRefNo = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    RefRlmodeOfPaymentId = table.Column<int>(type: "int", nullable: true),
                    Description = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    RefOrgId = table.Column<int>(type: "int", nullable: true),
                    RefHoldingId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    RefCreatedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    RefModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    IsDeleted = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    RowVersion = table.Column<DateTime>(type: "timestamp(6)", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_paymentadjustments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_paymentadjustments_referencelists_RefRlmodeOfPaymentId",
                        column: x => x.RefRlmodeOfPaymentId,
                        principalTable: "referencelists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_paymentadjustments_tickets_RefTicketId",
                        column: x => x.RefTicketId,
                        principalTable: "tickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "payments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    RefTicketId = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    RefRlmodeId = table.Column<int>(type: "int", nullable: true),
                    TransactionRef = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Status = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    RefOrgId = table.Column<int>(type: "int", nullable: true),
                    RefHoldingId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    RefCreatedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    RefModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    IsDeleted = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    RowVersion = table.Column<DateTime>(type: "timestamp(6)", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_payments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_payments_referencelists_RefRlmodeId",
                        column: x => x.RefRlmodeId,
                        principalTable: "referencelists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_payments_tickets_RefTicketId",
                        column: x => x.RefTicketId,
                        principalTable: "tickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "refunds",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    AmountPaid = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    Time = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    Purpose = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Mode = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Description = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    RefTicketId = table.Column<int>(type: "int", nullable: true),
                    RefOrgId = table.Column<int>(type: "int", nullable: true),
                    RefHoldingId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    RefCreatedBy = table.Column<int>(type: "int", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    RefModifiedBy = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    IsDeleted = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    RowVersion = table.Column<DateTime>(type: "timestamp(6)", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_refunds", x => x.Id);
                    table.ForeignKey(
                        name: "FK_refunds_tickets_RefTicketId",
                        column: x => x.RefTicketId,
                        principalTable: "tickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_Action",
                table: "AuditLogs",
                column: "Action");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_EntityId",
                table: "AuditLogs",
                column: "EntityId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_EntityType",
                table: "AuditLogs",
                column: "EntityType");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_PerformedByUserId",
                table: "AuditLogs",
                column: "PerformedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_Timestamp",
                table: "AuditLogs",
                column: "Timestamp");

            migrationBuilder.CreateIndex(
                name: "IX_devices_DeviceNo",
                table: "devices",
                column: "DeviceNo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_devices_IpAddress",
                table: "devices",
                column: "IpAddress");

            migrationBuilder.CreateIndex(
                name: "IX_devices_RefRldeviceTypeId",
                table: "devices",
                column: "RefRldeviceTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_deviceusermappings_RefDeviceId_RefUserId",
                table: "deviceusermappings",
                columns: new[] { "RefDeviceId", "RefUserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_deviceusermappings_RefUserId",
                table: "deviceusermappings",
                column: "RefUserId");

            migrationBuilder.CreateIndex(
                name: "IX_drivermasters_Name",
                table: "drivermasters",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_drivermasters_PhoneNo1",
                table: "drivermasters",
                column: "PhoneNo1");

            migrationBuilder.CreateIndex(
                name: "IX_holdings_Name",
                table: "holdings",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_holdings_RefLocationId",
                table: "holdings",
                column: "RefLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_locations_Address1",
                table: "locations",
                column: "Address1");

            migrationBuilder.CreateIndex(
                name: "IX_orgs_Name",
                table: "orgs",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_orgs_RefHoldingId",
                table: "orgs",
                column: "RefHoldingId");

            migrationBuilder.CreateIndex(
                name: "IX_orgs_RefLocationId",
                table: "orgs",
                column: "RefLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_orgs_RefRlPlanTypeId",
                table: "orgs",
                column: "RefRlPlanTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_parkingzonecapacities_RefParkingZoneMasterId_RefRlvehicleTyp~",
                table: "parkingzonecapacities",
                columns: new[] { "RefParkingZoneMasterId", "RefRlvehicleTypeId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_parkingzonecapacities_RefRlvehicleTypeId",
                table: "parkingzonecapacities",
                column: "RefRlvehicleTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_parkingzonemasters_HoldingId",
                table: "parkingzonemasters",
                column: "HoldingId");

            migrationBuilder.CreateIndex(
                name: "IX_parkingzonemasters_Name",
                table: "parkingzonemasters",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_parkingzonemasters_OrgId",
                table: "parkingzonemasters",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_parkingzonemasters_RefLocationId",
                table: "parkingzonemasters",
                column: "RefLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_parkingzonemasters_RefRlPaymentTypeId",
                table: "parkingzonemasters",
                column: "RefRlPaymentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_parkingzonemasters_RefRlTariffTypeId",
                table: "parkingzonemasters",
                column: "RefRlTariffTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_paymentadjustments_PurchaseRefNo",
                table: "paymentadjustments",
                column: "PurchaseRefNo");

            migrationBuilder.CreateIndex(
                name: "IX_paymentadjustments_RefRlmodeOfPaymentId",
                table: "paymentadjustments",
                column: "RefRlmodeOfPaymentId");

            migrationBuilder.CreateIndex(
                name: "IX_paymentadjustments_RefTicketId",
                table: "paymentadjustments",
                column: "RefTicketId");

            migrationBuilder.CreateIndex(
                name: "IX_payments_RefRlmodeId",
                table: "payments",
                column: "RefRlmodeId");

            migrationBuilder.CreateIndex(
                name: "IX_payments_RefTicketId",
                table: "payments",
                column: "RefTicketId");

            migrationBuilder.CreateIndex(
                name: "IX_payments_TransactionRef",
                table: "payments",
                column: "TransactionRef");

            migrationBuilder.CreateIndex(
                name: "IX_referencelists_Name_RefReferenceId",
                table: "referencelists",
                columns: new[] { "Name", "RefReferenceId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_referencelists_ReferencelistId",
                table: "referencelists",
                column: "ReferencelistId");

            migrationBuilder.CreateIndex(
                name: "IX_referencelists_RefReferenceId",
                table: "referencelists",
                column: "RefReferenceId");

            migrationBuilder.CreateIndex(
                name: "IX_references_Name",
                table: "references",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_refunds_RefTicketId",
                table: "refunds",
                column: "RefTicketId");

            migrationBuilder.CreateIndex(
                name: "IX_roles_RoleName",
                table: "roles",
                column: "RoleName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_roleusermappings_RefRoleId_RefUserId",
                table: "roleusermappings",
                columns: new[] { "RefRoleId", "RefUserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_roleusermappings_RefUserId",
                table: "roleusermappings",
                column: "RefUserId");

            migrationBuilder.CreateIndex(
                name: "IX_tariffs_HoldingId",
                table: "tariffs",
                column: "HoldingId");

            migrationBuilder.CreateIndex(
                name: "IX_tariffs_OrgId",
                table: "tariffs",
                column: "OrgId");

            migrationBuilder.CreateIndex(
                name: "IX_tariffs_RefParkingZoneMasterId_RefRlvehicleTypeId_FromHour_T~",
                table: "tariffs",
                columns: new[] { "RefParkingZoneMasterId", "RefRlvehicleTypeId", "FromHour", "ToHour" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tariffs_RefRlvehicleTypeId",
                table: "tariffs",
                column: "RefRlvehicleTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_tickets_InTime",
                table: "tickets",
                column: "InTime");

            migrationBuilder.CreateIndex(
                name: "IX_tickets_RefDriverMasterId",
                table: "tickets",
                column: "RefDriverMasterId");

            migrationBuilder.CreateIndex(
                name: "IX_tickets_RefHoldingId",
                table: "tickets",
                column: "RefHoldingId");

            migrationBuilder.CreateIndex(
                name: "IX_tickets_RefOrgId",
                table: "tickets",
                column: "RefOrgId");

            migrationBuilder.CreateIndex(
                name: "IX_tickets_RefParkingZoneMasterId",
                table: "tickets",
                column: "RefParkingZoneMasterId");

            migrationBuilder.CreateIndex(
                name: "IX_tickets_RefRlexemptedTypeId",
                table: "tickets",
                column: "RefRlexemptedTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_tickets_RefRlmodeOfBillId",
                table: "tickets",
                column: "RefRlmodeOfBillId");

            migrationBuilder.CreateIndex(
                name: "IX_tickets_RefTariffId",
                table: "tickets",
                column: "RefTariffId");

            migrationBuilder.CreateIndex(
                name: "IX_tickets_RefVehicleMasterId",
                table: "tickets",
                column: "RefVehicleMasterId");

            migrationBuilder.CreateIndex(
                name: "IX_tickets_Status",
                table: "tickets",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_tickets_TicketNo",
                table: "tickets",
                column: "TicketNo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_userparkingzonemappings_RefParkingZoneMasterId_RefUserId",
                table: "userparkingzonemappings",
                columns: new[] { "RefParkingZoneMasterId", "RefUserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_userparkingzonemappings_RefUserId",
                table: "userparkingzonemappings",
                column: "RefUserId");

            migrationBuilder.CreateIndex(
                name: "IX_users_Email",
                table: "users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_users_LastLoginDate",
                table: "users",
                column: "LastLoginDate");

            migrationBuilder.CreateIndex(
                name: "IX_users_MobileNo",
                table: "users",
                column: "MobileNo");

            migrationBuilder.CreateIndex(
                name: "IX_users_RefCreatedBy",
                table: "users",
                column: "RefCreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_users_RefHoldingId",
                table: "users",
                column: "RefHoldingId");

            migrationBuilder.CreateIndex(
                name: "IX_users_RefModifiedBy",
                table: "users",
                column: "RefModifiedBy");

            migrationBuilder.CreateIndex(
                name: "IX_users_RefOrgId",
                table: "users",
                column: "RefOrgId");

            migrationBuilder.CreateIndex(
                name: "IX_users_UserName",
                table: "users",
                column: "UserName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_vehiclemasters_RefRlvehicleTypeId",
                table: "vehiclemasters",
                column: "RefRlvehicleTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_vehiclemasters_VehicleNo",
                table: "vehiclemasters",
                column: "VehicleNo",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AuditLogs");

            migrationBuilder.DropTable(
                name: "deviceusermappings");

            migrationBuilder.DropTable(
                name: "parkingzonecapacities");

            migrationBuilder.DropTable(
                name: "paymentadjustments");

            migrationBuilder.DropTable(
                name: "payments");

            migrationBuilder.DropTable(
                name: "refunds");

            migrationBuilder.DropTable(
                name: "roleusermappings");

            migrationBuilder.DropTable(
                name: "userparkingzonemappings");

            migrationBuilder.DropTable(
                name: "devices");

            migrationBuilder.DropTable(
                name: "tickets");

            migrationBuilder.DropTable(
                name: "roles");

            migrationBuilder.DropTable(
                name: "users");

            migrationBuilder.DropTable(
                name: "drivermasters");

            migrationBuilder.DropTable(
                name: "tariffs");

            migrationBuilder.DropTable(
                name: "vehiclemasters");

            migrationBuilder.DropTable(
                name: "parkingzonemasters");

            migrationBuilder.DropTable(
                name: "orgs");

            migrationBuilder.DropTable(
                name: "holdings");

            migrationBuilder.DropTable(
                name: "referencelists");

            migrationBuilder.DropTable(
                name: "locations");

            migrationBuilder.DropTable(
                name: "references");
        }
    }
}
