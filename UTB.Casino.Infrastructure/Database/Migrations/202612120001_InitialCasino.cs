
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using UTB.Casino.Infrastructure.Database;

namespace UTB.Casino.Infrastructure.Database.Migrations;

[DbContext(typeof(CasinoDbContext))]
[Migration("202612120001_InitialCasino")]
public partial class InitialCasino : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Role
        migrationBuilder.CreateTable(
            name: "AspNetRoles",
            columns: table => new
            {
                Id = table.Column<int>(nullable: false)
                    .Annotation(
                        "Npgsql:ValueGenerationStrategy",
                        Npgsql.EntityFrameworkCore.PostgreSQL.Metadata
                            .NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),

                Name = table.Column<string>(maxLength: 256, nullable: true),
                NormalizedName = table.Column<string>(maxLength: 256, nullable: true),
                ConcurrencyStamp = table.Column<string>(nullable: true)
            },
            constraints: constraints =>
            {
                constraints.PrimaryKey("PK_AspNetRoles", x => x.Id);
            });

        // Uživatelé
        migrationBuilder.CreateTable(
            name: "AspNetUsers",
            columns: table => new
            {
                Id = table.Column<int>(nullable: false)
                    .Annotation(
                        "Npgsql:ValueGenerationStrategy",
                        Npgsql.EntityFrameworkCore.PostgreSQL.Metadata
                            .NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),

                FirstName = table.Column<string>(nullable: true),
                LastName = table.Column<string>(nullable: true),
                UserName = table.Column<string>(maxLength: 256, nullable: true),
                NormalizedUserName = table.Column<string>(maxLength: 256, nullable: true),
                Email = table.Column<string>(maxLength: 256, nullable: true),
                NormalizedEmail = table.Column<string>(maxLength: 256, nullable: true),
                EmailConfirmed = table.Column<bool>(nullable: false),
                PasswordHash = table.Column<string>(nullable: true),
                SecurityStamp = table.Column<string>(nullable: true),
                ConcurrencyStamp = table.Column<string>(nullable: true),
                PhoneNumber = table.Column<string>(nullable: true),
                PhoneNumberConfirmed = table.Column<bool>(nullable: false),
                TwoFactorEnabled = table.Column<bool>(nullable: false),
                LockoutEnd = table.Column<DateTimeOffset>(nullable: true),
                LockoutEnabled = table.Column<bool>(nullable: false),
                AccessFailedCount = table.Column<int>(nullable: false)
            },
            constraints: constraints =>
            {
                constraints.PrimaryKey("PK_AspNetUsers", x => x.Id);
            });

        // Hry
        migrationBuilder.CreateTable(
            name: "Games",
            columns: table => new
            {
                Id = table.Column<int>(nullable: false)
                    .Annotation(
                        "Npgsql:ValueGenerationStrategy",
                        Npgsql.EntityFrameworkCore.PostgreSQL.Metadata
                            .NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),

                Name = table.Column<string>(maxLength: 50, nullable: false),
                Description = table.Column<string>(maxLength: 1000, nullable: true),
                Cost = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                Picture = table.Column<string>(maxLength: 500, nullable: true),
                AltPicture = table.Column<string>(maxLength: 200, nullable: true),
                IsActive = table.Column<bool>(nullable: false)
            },
            constraints: constraints =>
            {
                constraints.PrimaryKey("PK_Games", x => x.Id);
            });

        // Nároky rolí
        migrationBuilder.CreateTable(
            name: "AspNetRoleClaims",
            columns: table => new
            {
                Id = table.Column<int>(nullable: false)
                    .Annotation(
                        "Npgsql:ValueGenerationStrategy",
                        Npgsql.EntityFrameworkCore.PostgreSQL.Metadata
                            .NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),

                RoleId = table.Column<int>(nullable: false),
                ClaimType = table.Column<string>(nullable: true),
                ClaimValue = table.Column<string>(nullable: true)
            },
            constraints: constraints =>
            {
                constraints.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);

                constraints.ForeignKey(
                    "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                    x => x.RoleId,
                    "AspNetRoles",
                    "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        // Nároky uživatelů
        migrationBuilder.CreateTable(
            name: "AspNetUserClaims",
            columns: table => new
            {
                Id = table.Column<int>(nullable: false)
                    .Annotation(
                        "Npgsql:ValueGenerationStrategy",
                        Npgsql.EntityFrameworkCore.PostgreSQL.Metadata
                            .NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),

                UserId = table.Column<int>(nullable: false),
                ClaimType = table.Column<string>(nullable: true),
                ClaimValue = table.Column<string>(nullable: true)
            },
            constraints: constraints =>
            {
                constraints.PrimaryKey("PK_AspNetUserClaims", x => x.Id);

                constraints.ForeignKey(
                    "FK_AspNetUserClaims_AspNetUsers_UserId",
                    x => x.UserId,
                    "AspNetUsers",
                    "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        // Externí přihlášení uživatelů
        migrationBuilder.CreateTable(
            name: "AspNetUserLogins",
            columns: table => new
            {
                LoginProvider = table.Column<string>(maxLength: 128, nullable: false),
                ProviderKey = table.Column<string>(maxLength: 128, nullable: false),
                ProviderDisplayName = table.Column<string>(nullable: true),
                UserId = table.Column<int>(nullable: false)
            },
            constraints: constraints =>
            {
                constraints.PrimaryKey(
                    "PK_AspNetUserLogins",
                    x => new { x.LoginProvider, x.ProviderKey });

                constraints.ForeignKey(
                    "FK_AspNetUserLogins_AspNetUsers_UserId",
                    x => x.UserId,
                    "AspNetUsers",
                    "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        // Přiřazení rolí uživatelům
        migrationBuilder.CreateTable(
            name: "AspNetUserRoles",
            columns: table => new
            {
                UserId = table.Column<int>(nullable: false),
                RoleId = table.Column<int>(nullable: false)
            },
            constraints: constraints =>
            {
                constraints.PrimaryKey(
                    "PK_AspNetUserRoles",
                    x => new { x.UserId, x.RoleId });

                constraints.ForeignKey(
                    "FK_AspNetUserRoles_AspNetUsers_UserId",
                    x => x.UserId,
                    "AspNetUsers",
                    "Id",
                    onDelete: ReferentialAction.Cascade);

                constraints.ForeignKey(
                    "FK_AspNetUserRoles_AspNetRoles_RoleId",
                    x => x.RoleId,
                    "AspNetRoles",
                    "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        // Tokeny uživatelů
        migrationBuilder.CreateTable(
            name: "AspNetUserTokens",
            columns: table => new
            {
                UserId = table.Column<int>(nullable: false),
                LoginProvider = table.Column<string>(maxLength: 128, nullable: false),
                Name = table.Column<string>(maxLength: 128, nullable: false),
                Value = table.Column<string>(nullable: true)
            },
            constraints: constraints =>
            {
                constraints.PrimaryKey(
                    "PK_AspNetUserTokens",
                    x => new { x.UserId, x.LoginProvider, x.Name });

                constraints.ForeignKey(
                    "FK_AspNetUserTokens_AspNetUsers_UserId",
                    x => x.UserId,
                    "AspNetUsers",
                    "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        // Herní účty
        migrationBuilder.CreateTable(
            name: "Accounts",
            columns: table => new
            {
                Id = table.Column<int>(nullable: false)
                    .Annotation(
                        "Npgsql:ValueGenerationStrategy",
                        Npgsql.EntityFrameworkCore.PostgreSQL.Metadata
                            .NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),

                Balance = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                Currency = table.Column<string>(maxLength: 3, nullable: false),
                UserId = table.Column<int>(nullable: false)
            },
            constraints: constraints =>
            {
                constraints.PrimaryKey("PK_Accounts", x => x.Id);

                constraints.ForeignKey(
                    "FK_Accounts_AspNetUsers_UserId",
                    x => x.UserId,
                    "AspNetUsers",
                    "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        // Bonusy
        migrationBuilder.CreateTable(
            name: "Bonuses",
            columns: table => new
            {
                Id = table.Column<int>(nullable: false)
                    .Annotation(
                        "Npgsql:ValueGenerationStrategy",
                        Npgsql.EntityFrameworkCore.PostgreSQL.Metadata
                            .NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),

                Title = table.Column<string>(maxLength: 100, nullable: false),
                Amount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                ValidUntil = table.Column<DateTime>(nullable: false),
                IsUsed = table.Column<bool>(nullable: false),
                AccountId = table.Column<int>(nullable: false)
            },
            constraints: constraints =>
            {
                constraints.PrimaryKey("PK_Bonuses", x => x.Id);

                constraints.ForeignKey(
                    "FK_Bonuses_Accounts_AccountId",
                    x => x.AccountId,
                    "Accounts",
                    "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        // Herní relace
        migrationBuilder.CreateTable(
            name: "GameSessions",
            columns: table => new
            {
                Id = table.Column<int>(nullable: false)
                    .Annotation(
                        "Npgsql:ValueGenerationStrategy",
                        Npgsql.EntityFrameworkCore.PostgreSQL.Metadata
                            .NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),

                StartTime = table.Column<DateTime>(nullable: false),
                EndTime = table.Column<DateTime>(nullable: true),
                GameId = table.Column<int>(nullable: false),
                AccountId = table.Column<int>(nullable: false),
                BetAmount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                Exchange = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                Result = table.Column<string>(maxLength: 100, nullable: true)
            },
            constraints: constraints =>
            {
                constraints.PrimaryKey("PK_GameSessions", x => x.Id);

                constraints.ForeignKey(
                    "FK_GameSessions_Games_GameId",
                    x => x.GameId,
                    "Games",
                    "Id",
                    onDelete: ReferentialAction.Restrict);

                constraints.ForeignKey(
                    "FK_GameSessions_Accounts_AccountId",
                    x => x.AccountId,
                    "Accounts",
                    "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        // Finanční transakce
        migrationBuilder.CreateTable(
            name: "Transactions",
            columns: table => new
            {
                Id = table.Column<int>(nullable: false)
                    .Annotation(
                        "Npgsql:ValueGenerationStrategy",
                        Npgsql.EntityFrameworkCore.PostgreSQL.Metadata
                            .NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),

                Amount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                Date = table.Column<DateTime>(nullable: false),
                Type = table.Column<string>(maxLength: 50, nullable: false),
                Description = table.Column<string>(maxLength: 300, nullable: true),
                AccountId = table.Column<int>(nullable: false)
            },
            constraints: constraints =>
            {
                constraints.PrimaryKey("PK_Transactions", x => x.Id);

                constraints.ForeignKey(
                    "FK_Transactions_Accounts_AccountId",
                    x => x.AccountId,
                    "Accounts",
                    "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        // Indexy
        migrationBuilder.CreateIndex(
            name: "EmailIndex",
            table: "AspNetUsers",
            column: "NormalizedEmail");

        migrationBuilder.CreateIndex(
            name: "RoleNameIndex",
            table: "AspNetRoles",
            column: "NormalizedName",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "UserNameIndex",
            table: "AspNetUsers",
            column: "NormalizedUserName",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Accounts_UserId",
            table: "Accounts",
            column: "UserId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Bonuses_AccountId",
            table: "Bonuses",
            column: "AccountId");

        migrationBuilder.CreateIndex(
            name: "IX_GameSessions_AccountId",
            table: "GameSessions",
            column: "AccountId");

        migrationBuilder.CreateIndex(
            name: "IX_GameSessions_GameId",
            table: "GameSessions",
            column: "GameId");

        migrationBuilder.CreateIndex(
            name: "IX_Transactions_AccountId",
            table: "Transactions",
            column: "AccountId");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "AspNetRoleClaims");
        migrationBuilder.DropTable(name: "AspNetUserClaims");
        migrationBuilder.DropTable(name: "AspNetUserLogins");
        migrationBuilder.DropTable(name: "AspNetUserRoles");
        migrationBuilder.DropTable(name: "AspNetUserTokens");
        migrationBuilder.DropTable(name: "Bonuses");
        migrationBuilder.DropTable(name: "GameSessions");
        migrationBuilder.DropTable(name: "Transactions");
        migrationBuilder.DropTable(name: "AspNetRoles");
        migrationBuilder.DropTable(name: "Games");
        migrationBuilder.DropTable(name: "Accounts");
        migrationBuilder.DropTable(name: "AspNetUsers");
    }
}
