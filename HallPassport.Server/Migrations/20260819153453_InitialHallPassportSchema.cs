using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace HallPassport.Server.Migrations
{
    /// <inheritdoc />
    public partial class InitialHallPassportSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AppUsers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    FullName = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    Email = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true),
                    Phone = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    Department = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppUsers", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Halls",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    RoomNumber = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    Name = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    Building = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    Floor = table.Column<int>(type: "int", nullable: false),
                    RoomType = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    FacultyOrDepartment = table.Column<string>(type: "longtext", nullable: true),
                    ResponsiblePerson = table.Column<string>(type: "longtext", nullable: true),
                    Description = table.Column<string>(type: "longtext", nullable: true),
                    MaxCapacity = table.Column<int>(type: "int", nullable: false),
                    RecommendedCapacity = table.Column<int>(type: "int", nullable: true),
                    SeatingPlaces = table.Column<int>(type: "int", nullable: true),
                    WorkStations = table.Column<int>(type: "int", nullable: true),
                    ComputerStations = table.Column<int>(type: "int", nullable: true),
                    Purpose = table.Column<string>(type: "longtext", nullable: true),
                    AllowedActivityTypes = table.Column<string>(type: "longtext", nullable: true),
                    SuitableForLectures = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    SuitableForExercises = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    SuitableForExams = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    SuitableForLabWork = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    SuitableForMeetingsAndEvents = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    HasInternet = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    HasWiredNetwork = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    HasWifi = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    WifiNetworkName = table.Column<string>(type: "longtext", nullable: true),
                    Status = table.Column<string>(type: "varchar(40)", maxLength: 40, nullable: false),
                    UnavailabilityReason = table.Column<string>(type: "longtext", nullable: true),
                    RestrictionStart = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    RestrictionEnd = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    ExpectedRestorationDate = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    StatusNote = table.Column<string>(type: "longtext", nullable: true),
                    OwnerUnit = table.Column<string>(type: "longtext", nullable: true),
                    MateriallyResponsiblePerson = table.Column<string>(type: "longtext", nullable: true),
                    InventoryNumbers = table.Column<string>(type: "longtext", nullable: true),
                    UsageRules = table.Column<string>(type: "longtext", nullable: true),
                    WorkingHours = table.Column<string>(type: "longtext", nullable: true),
                    AccessMode = table.Column<string>(type: "longtext", nullable: true),
                    RequiresKeyOrCard = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    AuthorizedPersons = table.Column<string>(type: "longtext", nullable: true),
                    ReservationPriority = table.Column<int>(type: "int", nullable: false),
                    AllowedUserGroups = table.Column<string>(type: "longtext", nullable: true),
                    InternalNotes = table.Column<string>(type: "longtext", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    LastModifiedBy = table.Column<string>(type: "longtext", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Halls", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "UserGroups",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserGroups", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "HallAccessRights",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    HallId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    AccessMode = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false),
                    ReservationPriority = table.Column<int>(type: "int", nullable: false),
                    CanReserve = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    Note = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HallAccessRights", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HallAccessRights_AppUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AppUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HallAccessRights_Halls_HallId",
                        column: x => x.HallId,
                        principalTable: "Halls",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "HallEquipment",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    HallId = table.Column<int>(type: "int", nullable: false),
                    EquipmentType = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    Brand = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    Model = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    Condition = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    Notes = table.Column<string>(type: "longtext", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HallEquipment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HallEquipment_Halls_HallId",
                        column: x => x.HallId,
                        principalTable: "Halls",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "HallFurniture",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    HallId = table.Column<int>(type: "int", nullable: false),
                    HasTeacherDesk = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    HasStudentDesks = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    HasCabinets = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    HasWardrobes = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    HasBookShelves = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    HasWhiteboard = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    HasChalkboard = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    FurnitureIsMovable = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    FurnitureCondition = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HallFurniture", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HallFurniture_Halls_HallId",
                        column: x => x.HallId,
                        principalTable: "Halls",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "HallHistoryEntries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    HallId = table.Column<int>(type: "int", nullable: false),
                    Action = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    Details = table.Column<string>(type: "longtext", nullable: true),
                    PerformedBy = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true),
                    PerformedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HallHistoryEntries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HallHistoryEntries_Halls_HallId",
                        column: x => x.HallId,
                        principalTable: "Halls",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "HallScheduleEntries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    HallId = table.Column<int>(type: "int", nullable: false),
                    StartTime = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    EndTime = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    IsRecurring = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    RecurrencePattern = table.Column<string>(type: "longtext", nullable: true),
                    Teacher = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true),
                    Subject = table.Column<string>(type: "varchar(300)", maxLength: 300, nullable: true),
                    StudentGroup = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    ActivityType = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    ReservationPurpose = table.Column<string>(type: "longtext", nullable: true),
                    ReservationStatus = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    CreatedBy = table.Column<string>(type: "longtext", nullable: true),
                    RequiresAdminApproval = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    ChangeOrCancelReason = table.Column<string>(type: "longtext", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HallScheduleEntries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HallScheduleEntries_Halls_HallId",
                        column: x => x.HallId,
                        principalTable: "Halls",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "HallStatusRestrictions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    HallId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "varchar(40)", maxLength: 40, nullable: false),
                    Reason = table.Column<string>(type: "longtext", nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    ExpectedRestoration = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    Note = table.Column<string>(type: "longtext", nullable: true),
                    CreatedBy = table.Column<string>(type: "longtext", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HallStatusRestrictions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HallStatusRestrictions_Halls_HallId",
                        column: x => x.HallId,
                        principalTable: "Halls",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "HallWeeklyScheduleSlots",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    HallId = table.Column<int>(type: "int", nullable: false),
                    DayOfWeek = table.Column<int>(type: "int", nullable: false),
                    StartTime = table.Column<TimeSpan>(type: "time(6)", nullable: false),
                    EndTime = table.Column<TimeSpan>(type: "time(6)", nullable: false),
                    IsAvailable = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    Note = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HallWeeklyScheduleSlots", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HallWeeklyScheduleSlots_Halls_HallId",
                        column: x => x.HallId,
                        principalTable: "Halls",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "HallAuthorizedUserGroups",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    HallId = table.Column<int>(type: "int", nullable: false),
                    UserGroupId = table.Column<int>(type: "int", nullable: false),
                    Priority = table.Column<int>(type: "int", nullable: false),
                    CanReserve = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true),
                    AppUserId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HallAuthorizedUserGroups", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HallAuthorizedUserGroups_AppUsers_AppUserId",
                        column: x => x.AppUserId,
                        principalTable: "AppUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_HallAuthorizedUserGroups_Halls_HallId",
                        column: x => x.HallId,
                        principalTable: "Halls",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HallAuthorizedUserGroups_UserGroups_UserGroupId",
                        column: x => x.UserGroupId,
                        principalTable: "UserGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_HallAccessRights_HallId",
                table: "HallAccessRights",
                column: "HallId");

            migrationBuilder.CreateIndex(
                name: "IX_HallAccessRights_UserId",
                table: "HallAccessRights",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_HallAuthorizedUserGroups_AppUserId",
                table: "HallAuthorizedUserGroups",
                column: "AppUserId");

            migrationBuilder.CreateIndex(
                name: "IX_HallAuthorizedUserGroups_HallId",
                table: "HallAuthorizedUserGroups",
                column: "HallId");

            migrationBuilder.CreateIndex(
                name: "IX_HallAuthorizedUserGroups_UserGroupId",
                table: "HallAuthorizedUserGroups",
                column: "UserGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_HallEquipment_HallId",
                table: "HallEquipment",
                column: "HallId");

            migrationBuilder.CreateIndex(
                name: "IX_HallFurniture_HallId",
                table: "HallFurniture",
                column: "HallId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_HallHistoryEntries_HallId",
                table: "HallHistoryEntries",
                column: "HallId");

            migrationBuilder.CreateIndex(
                name: "IX_HallScheduleEntries_HallId",
                table: "HallScheduleEntries",
                column: "HallId");

            migrationBuilder.CreateIndex(
                name: "IX_HallStatusRestrictions_HallId",
                table: "HallStatusRestrictions",
                column: "HallId");

            migrationBuilder.CreateIndex(
                name: "IX_HallWeeklyScheduleSlots_HallId",
                table: "HallWeeklyScheduleSlots",
                column: "HallId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HallAccessRights");

            migrationBuilder.DropTable(
                name: "HallAuthorizedUserGroups");

            migrationBuilder.DropTable(
                name: "HallEquipment");

            migrationBuilder.DropTable(
                name: "HallFurniture");

            migrationBuilder.DropTable(
                name: "HallHistoryEntries");

            migrationBuilder.DropTable(
                name: "HallScheduleEntries");

            migrationBuilder.DropTable(
                name: "HallStatusRestrictions");

            migrationBuilder.DropTable(
                name: "HallWeeklyScheduleSlots");

            migrationBuilder.DropTable(
                name: "AppUsers");

            migrationBuilder.DropTable(
                name: "UserGroups");

            migrationBuilder.DropTable(
                name: "Halls");
        }
    }
}
