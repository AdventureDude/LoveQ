using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RockQ.Shared.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Username = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Birthday = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Role = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    LastLoginAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Permissions = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Venues",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    City = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    State = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ZipCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Latitude = table.Column<double>(type: "float", nullable: true),
                    Longitude = table.Column<double>(type: "float", nullable: true),
                    VenmoHandle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PayPalLink = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CashAppHandle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Socials_Facebook = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Socials_Instagram = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Socials_Twitter = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Socials_Website = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Socials_TikTok = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Venues", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Artists",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<int>(type: "int", nullable: true),
                    AddedByUserID = table.Column<int>(type: "int", nullable: true),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    StageName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    InvitationEmail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InvitationSentAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ClaimedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastPerformanceDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    GuestPerformances = table.Column<int>(type: "int", nullable: false),
                    StarPerformances = table.Column<int>(type: "int", nullable: false),
                    HasPhotoUpgrade = table.Column<bool>(type: "bit", nullable: false),
                    PhotoRetentionDays = table.Column<int>(type: "int", nullable: false),
                    Pictures = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Artists", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Artists_Users_AddedByUserID",
                        column: x => x.AddedByUserID,
                        principalTable: "Users",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Artists_Users_UserID",
                        column: x => x.UserID,
                        principalTable: "Users",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Hosts",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<int>(type: "int", nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Bio = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    VenmoHandle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PayPalLink = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CashAppHandle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PhotoFeatureEnabled = table.Column<bool>(type: "bit", nullable: false),
                    PhotoRetentionDays = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hosts", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Hosts_Users_UserID",
                        column: x => x.UserID,
                        principalTable: "Users",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UserFriends",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<int>(type: "int", nullable: false),
                    FriendID = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    AllowManage = table.Column<bool>(type: "bit", nullable: false),
                    ManageDuration = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AcceptedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserFriends", x => x.ID);
                    table.ForeignKey(
                        name: "FK_UserFriends_Users_FriendID",
                        column: x => x.FriendID,
                        principalTable: "Users",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserFriends_Users_UserID",
                        column: x => x.UserID,
                        principalTable: "Users",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "VenueAgeRestrictions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StartTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    EndTime = table.Column<TimeOnly>(type: "time", nullable: true),
                    MinimumAge = table.Column<int>(type: "int", nullable: false),
                    DayOfWeek = table.Column<int>(type: "int", nullable: true),
                    VenueID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VenueAgeRestrictions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VenueAgeRestrictions_Venues_VenueID",
                        column: x => x.VenueID,
                        principalTable: "Venues",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VenueKitchenHours",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DayOfWeek = table.Column<int>(type: "int", nullable: false),
                    OpenTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    CloseTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    IsClosed = table.Column<bool>(type: "bit", nullable: false),
                    VenueID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VenueKitchenHours", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VenueKitchenHours_Venues_VenueID",
                        column: x => x.VenueID,
                        principalTable: "Venues",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VenueManagers",
                columns: table => new
                {
                    ManagersID = table.Column<int>(type: "int", nullable: false),
                    VenueID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VenueManagers", x => new { x.ManagersID, x.VenueID });
                    table.ForeignKey(
                        name: "FK_VenueManagers_Users_ManagersID",
                        column: x => x.ManagersID,
                        principalTable: "Users",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VenueManagers_Venues_VenueID",
                        column: x => x.VenueID,
                        principalTable: "Venues",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VenueRegularHours",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DayOfWeek = table.Column<int>(type: "int", nullable: false),
                    OpenTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    CloseTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    IsClosed = table.Column<bool>(type: "bit", nullable: false),
                    VenueID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VenueRegularHours", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VenueRegularHours_Venues_VenueID",
                        column: x => x.VenueID,
                        principalTable: "Venues",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ArtistInvitations",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ArtistID = table.Column<int>(type: "int", nullable: false),
                    InvitedByUserID = table.Column<int>(type: "int", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InvitationToken = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SentAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ViewedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ClaimedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArtistInvitations", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ArtistInvitations_Artists_ArtistID",
                        column: x => x.ArtistID,
                        principalTable: "Artists",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ArtistInvitations_Users_InvitedByUserID",
                        column: x => x.InvitedByUserID,
                        principalTable: "Users",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UserFans",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<int>(type: "int", nullable: false),
                    ArtistID = table.Column<int>(type: "int", nullable: false),
                    NotificationsEnabled = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserFans", x => x.ID);
                    table.ForeignKey(
                        name: "FK_UserFans_Artists_ArtistID",
                        column: x => x.ArtistID,
                        principalTable: "Artists",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserFans_Users_UserID",
                        column: x => x.UserID,
                        principalTable: "Users",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HostUserNotes",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HostID = table.Column<int>(type: "int", nullable: false),
                    UserID = table.Column<int>(type: "int", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsImportant = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HostUserNotes", x => x.ID);
                    table.ForeignKey(
                        name: "FK_HostUserNotes_Hosts_HostID",
                        column: x => x.HostID,
                        principalTable: "Hosts",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HostUserNotes_Users_UserID",
                        column: x => x.UserID,
                        principalTable: "Users",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "VenueEvents",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    VenueID = table.Column<int>(type: "int", nullable: false),
                    HostID = table.Column<int>(type: "int", nullable: false),
                    EventDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StartTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    EndTime = table.Column<TimeOnly>(type: "time", nullable: true),
                    SignupUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    SuggestedTipPerSong = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    SuggestedTipPerEvent = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TippingEnabled = table.Column<bool>(type: "bit", nullable: false),
                    TipRecipient = table.Column<int>(type: "int", nullable: false),
                    KudosEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AutoApproveKudos = table.Column<bool>(type: "bit", nullable: false),
                    MaxKudosLength = table.Column<int>(type: "int", nullable: false),
                    KudosPerUserLimit = table.Column<int>(type: "int", nullable: false),
                    PhotosEnabled = table.Column<bool>(type: "bit", nullable: false),
                    PhotoRetentionDays = table.Column<int>(type: "int", nullable: false),
                    MaxPhotosPerPerformance = table.Column<int>(type: "int", nullable: false),
                    TransitionTimeSeconds = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VenueEvents", x => x.ID);
                    table.ForeignKey(
                        name: "FK_VenueEvents_Hosts_HostID",
                        column: x => x.HostID,
                        principalTable: "Hosts",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VenueEvents_Venues_VenueID",
                        column: x => x.VenueID,
                        principalTable: "Venues",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DisplayMessages",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VenueEventID = table.Column<int>(type: "int", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Priority = table.Column<int>(type: "int", nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DisplayMessages", x => x.ID);
                    table.ForeignKey(
                        name: "FK_DisplayMessages_VenueEvents_VenueEventID",
                        column: x => x.VenueEventID,
                        principalTable: "VenueEvents",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DisplaySettings",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VenueEventID = table.Column<int>(type: "int", nullable: false),
                    TopNotificationScrollSpeed = table.Column<int>(type: "int", nullable: false),
                    QueueScrollSpeed = table.Column<int>(type: "int", nullable: false),
                    ShowNextEventInfo = table.Column<bool>(type: "bit", nullable: false),
                    ShowSocialMedia = table.Column<bool>(type: "bit", nullable: false),
                    CustomHeader = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CustomFooter = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TopPerformersCount = table.Column<int>(type: "int", nullable: false),
                    ShowQRCode = table.Column<bool>(type: "bit", nullable: false),
                    QRCodePosition = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DisplaySettings", x => x.ID);
                    table.ForeignKey(
                        name: "FK_DisplaySettings_VenueEvents_VenueEventID",
                        column: x => x.VenueEventID,
                        principalTable: "VenueEvents",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EventManagers",
                columns: table => new
                {
                    ManagersID = table.Column<int>(type: "int", nullable: false),
                    VenueEventID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventManagers", x => new { x.ManagersID, x.VenueEventID });
                    table.ForeignKey(
                        name: "FK_EventManagers_Users_ManagersID",
                        column: x => x.ManagersID,
                        principalTable: "Users",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EventManagers_VenueEvents_VenueEventID",
                        column: x => x.VenueEventID,
                        principalTable: "VenueEvents",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Performances",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StarID = table.Column<int>(type: "int", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    OriginalArtist = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    KeyModifier = table.Column<int>(type: "int", nullable: false),
                    TempoModifier = table.Column<int>(type: "int", nullable: false),
                    EstimatedDurationSeconds = table.Column<int>(type: "int", nullable: false),
                    VenueEventID = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Performances", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Performances_Artists_StarID",
                        column: x => x.StarID,
                        principalTable: "Artists",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Performances_VenueEvents_VenueEventID",
                        column: x => x.VenueEventID,
                        principalTable: "VenueEvents",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PreselectedKudos",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VenueEventID = table.Column<int>(type: "int", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Emoji = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PreselectedKudos", x => x.ID);
                    table.ForeignKey(
                        name: "FK_PreselectedKudos_VenueEvents_VenueEventID",
                        column: x => x.VenueEventID,
                        principalTable: "VenueEvents",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StarQueues",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VenueEventID = table.Column<int>(type: "int", nullable: false),
                    ArtistID = table.Column<int>(type: "int", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    TimesPerformed = table.Column<int>(type: "int", nullable: false),
                    LastPerformedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StarQueues", x => x.ID);
                    table.ForeignKey(
                        name: "FK_StarQueues_Artists_ArtistID",
                        column: x => x.ArtistID,
                        principalTable: "Artists",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StarQueues_VenueEvents_VenueEventID",
                        column: x => x.VenueEventID,
                        principalTable: "VenueEvents",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Tips",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VenueEventID = table.Column<int>(type: "int", nullable: false),
                    ArtistID = table.Column<int>(type: "int", nullable: false),
                    SuggestedAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CustomAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    SongsPerformed = table.Column<int>(type: "int", nullable: false),
                    PaymentMethod = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    SuggestedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PaidAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    HostNotified = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tips", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Tips_Artists_ArtistID",
                        column: x => x.ArtistID,
                        principalTable: "Artists",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Tips_VenueEvents_VenueEventID",
                        column: x => x.VenueEventID,
                        principalTable: "VenueEvents",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Kudos",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PerformanceID = table.Column<int>(type: "int", nullable: false),
                    ToArtistID = table.Column<int>(type: "int", nullable: false),
                    FromUserID = table.Column<int>(type: "int", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VenueEventID = table.Column<int>(type: "int", nullable: false),
                    IsPreselected = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    IsApprovedForFutureUse = table.Column<bool>(type: "bit", nullable: false),
                    ReviewedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReviewedByHostID = table.Column<int>(type: "int", nullable: true),
                    ShowOnDisplay = table.Column<bool>(type: "bit", nullable: false),
                    DisplayedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kudos", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Kudos_Artists_ToArtistID",
                        column: x => x.ToArtistID,
                        principalTable: "Artists",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Kudos_Performances_PerformanceID",
                        column: x => x.PerformanceID,
                        principalTable: "Performances",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Kudos_Users_FromUserID",
                        column: x => x.FromUserID,
                        principalTable: "Users",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Kudos_VenueEvents_VenueEventID",
                        column: x => x.VenueEventID,
                        principalTable: "VenueEvents",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PerformanceGuests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ArtistID = table.Column<int>(type: "int", nullable: true),
                    GuestName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PerformanceID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PerformanceGuests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PerformanceGuests_Artists_ArtistID",
                        column: x => x.ArtistID,
                        principalTable: "Artists",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_PerformanceGuests_Performances_PerformanceID",
                        column: x => x.PerformanceID,
                        principalTable: "Performances",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PerformancePhotos",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PerformanceID = table.Column<int>(type: "int", nullable: false),
                    PerformingArtistID = table.Column<int>(type: "int", nullable: false),
                    TakenByUserID = table.Column<int>(type: "int", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ThumbnailUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HostApprovalStatus = table.Column<int>(type: "int", nullable: false),
                    ArtistApprovalStatus = table.Column<int>(type: "int", nullable: false),
                    HostApprovedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ArtistApprovedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsUpgraded = table.Column<bool>(type: "bit", nullable: false),
                    ShowOnDisplay = table.Column<bool>(type: "bit", nullable: false),
                    TakenAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PerformancePhotos", x => x.ID);
                    table.ForeignKey(
                        name: "FK_PerformancePhotos_Artists_PerformingArtistID",
                        column: x => x.PerformingArtistID,
                        principalTable: "Artists",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PerformancePhotos_Performances_PerformanceID",
                        column: x => x.PerformanceID,
                        principalTable: "Performances",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PerformancePhotos_Users_TakenByUserID",
                        column: x => x.TakenByUserID,
                        principalTable: "Users",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PerformanceQueues",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VenueEventID = table.Column<int>(type: "int", nullable: false),
                    PerformanceID = table.Column<int>(type: "int", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    QueuedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StartedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PerformanceQueues", x => x.ID);
                    table.ForeignKey(
                        name: "FK_PerformanceQueues_Performances_PerformanceID",
                        column: x => x.PerformanceID,
                        principalTable: "Performances",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PerformanceQueues_VenueEvents_VenueEventID",
                        column: x => x.VenueEventID,
                        principalTable: "VenueEvents",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ArtistInvitations_ArtistID",
                table: "ArtistInvitations",
                column: "ArtistID");

            migrationBuilder.CreateIndex(
                name: "IX_ArtistInvitations_InvitedByUserID",
                table: "ArtistInvitations",
                column: "InvitedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_Artists_AddedByUserID",
                table: "Artists",
                column: "AddedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_Artists_LastName",
                table: "Artists",
                column: "LastName");

            migrationBuilder.CreateIndex(
                name: "IX_Artists_UserID",
                table: "Artists",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_DisplayMessages_VenueEventID",
                table: "DisplayMessages",
                column: "VenueEventID");

            migrationBuilder.CreateIndex(
                name: "IX_DisplaySettings_VenueEventID",
                table: "DisplaySettings",
                column: "VenueEventID");

            migrationBuilder.CreateIndex(
                name: "IX_EventManagers_VenueEventID",
                table: "EventManagers",
                column: "VenueEventID");

            migrationBuilder.CreateIndex(
                name: "IX_Hosts_UserID",
                table: "Hosts",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_HostUserNotes_HostID",
                table: "HostUserNotes",
                column: "HostID");

            migrationBuilder.CreateIndex(
                name: "IX_HostUserNotes_UserID",
                table: "HostUserNotes",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_Kudos_FromUserID",
                table: "Kudos",
                column: "FromUserID");

            migrationBuilder.CreateIndex(
                name: "IX_Kudos_PerformanceID",
                table: "Kudos",
                column: "PerformanceID");

            migrationBuilder.CreateIndex(
                name: "IX_Kudos_ToArtistID",
                table: "Kudos",
                column: "ToArtistID");

            migrationBuilder.CreateIndex(
                name: "IX_Kudos_VenueEventID",
                table: "Kudos",
                column: "VenueEventID");

            migrationBuilder.CreateIndex(
                name: "IX_PerformanceGuests_ArtistID",
                table: "PerformanceGuests",
                column: "ArtistID");

            migrationBuilder.CreateIndex(
                name: "IX_PerformanceGuests_PerformanceID",
                table: "PerformanceGuests",
                column: "PerformanceID");

            migrationBuilder.CreateIndex(
                name: "IX_PerformancePhotos_PerformanceID",
                table: "PerformancePhotos",
                column: "PerformanceID");

            migrationBuilder.CreateIndex(
                name: "IX_PerformancePhotos_PerformingArtistID",
                table: "PerformancePhotos",
                column: "PerformingArtistID");

            migrationBuilder.CreateIndex(
                name: "IX_PerformancePhotos_TakenByUserID",
                table: "PerformancePhotos",
                column: "TakenByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_PerformanceQueues_PerformanceID",
                table: "PerformanceQueues",
                column: "PerformanceID");

            migrationBuilder.CreateIndex(
                name: "IX_PerformanceQueues_VenueEventID_SortOrder",
                table: "PerformanceQueues",
                columns: new[] { "VenueEventID", "SortOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_Performances_StarID",
                table: "Performances",
                column: "StarID");

            migrationBuilder.CreateIndex(
                name: "IX_Performances_VenueEventID",
                table: "Performances",
                column: "VenueEventID");

            migrationBuilder.CreateIndex(
                name: "IX_PreselectedKudos_VenueEventID",
                table: "PreselectedKudos",
                column: "VenueEventID");

            migrationBuilder.CreateIndex(
                name: "IX_StarQueues_ArtistID",
                table: "StarQueues",
                column: "ArtistID");

            migrationBuilder.CreateIndex(
                name: "IX_StarQueues_VenueEventID_SortOrder",
                table: "StarQueues",
                columns: new[] { "VenueEventID", "SortOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_Tips_ArtistID",
                table: "Tips",
                column: "ArtistID");

            migrationBuilder.CreateIndex(
                name: "IX_Tips_VenueEventID",
                table: "Tips",
                column: "VenueEventID");

            migrationBuilder.CreateIndex(
                name: "IX_UserFans_ArtistID",
                table: "UserFans",
                column: "ArtistID");

            migrationBuilder.CreateIndex(
                name: "IX_UserFans_UserID",
                table: "UserFans",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_UserFriends_FriendID",
                table: "UserFriends",
                column: "FriendID");

            migrationBuilder.CreateIndex(
                name: "IX_UserFriends_UserID",
                table: "UserFriends",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_VenueAgeRestrictions_VenueID",
                table: "VenueAgeRestrictions",
                column: "VenueID");

            migrationBuilder.CreateIndex(
                name: "IX_VenueEvents_EventDate",
                table: "VenueEvents",
                column: "EventDate");

            migrationBuilder.CreateIndex(
                name: "IX_VenueEvents_HostID",
                table: "VenueEvents",
                column: "HostID");

            migrationBuilder.CreateIndex(
                name: "IX_VenueEvents_VenueID",
                table: "VenueEvents",
                column: "VenueID");

            migrationBuilder.CreateIndex(
                name: "IX_VenueKitchenHours_VenueID",
                table: "VenueKitchenHours",
                column: "VenueID");

            migrationBuilder.CreateIndex(
                name: "IX_VenueManagers_VenueID",
                table: "VenueManagers",
                column: "VenueID");

            migrationBuilder.CreateIndex(
                name: "IX_VenueRegularHours_VenueID",
                table: "VenueRegularHours",
                column: "VenueID");

            migrationBuilder.CreateIndex(
                name: "IX_Venues_City_State",
                table: "Venues",
                columns: new[] { "City", "State" });

            migrationBuilder.CreateIndex(
                name: "IX_Venues_Name",
                table: "Venues",
                column: "Name");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ArtistInvitations");

            migrationBuilder.DropTable(
                name: "DisplayMessages");

            migrationBuilder.DropTable(
                name: "DisplaySettings");

            migrationBuilder.DropTable(
                name: "EventManagers");

            migrationBuilder.DropTable(
                name: "HostUserNotes");

            migrationBuilder.DropTable(
                name: "Kudos");

            migrationBuilder.DropTable(
                name: "PerformanceGuests");

            migrationBuilder.DropTable(
                name: "PerformancePhotos");

            migrationBuilder.DropTable(
                name: "PerformanceQueues");

            migrationBuilder.DropTable(
                name: "PreselectedKudos");

            migrationBuilder.DropTable(
                name: "StarQueues");

            migrationBuilder.DropTable(
                name: "Tips");

            migrationBuilder.DropTable(
                name: "UserFans");

            migrationBuilder.DropTable(
                name: "UserFriends");

            migrationBuilder.DropTable(
                name: "VenueAgeRestrictions");

            migrationBuilder.DropTable(
                name: "VenueKitchenHours");

            migrationBuilder.DropTable(
                name: "VenueManagers");

            migrationBuilder.DropTable(
                name: "VenueRegularHours");

            migrationBuilder.DropTable(
                name: "Performances");

            migrationBuilder.DropTable(
                name: "Artists");

            migrationBuilder.DropTable(
                name: "VenueEvents");

            migrationBuilder.DropTable(
                name: "Hosts");

            migrationBuilder.DropTable(
                name: "Venues");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
