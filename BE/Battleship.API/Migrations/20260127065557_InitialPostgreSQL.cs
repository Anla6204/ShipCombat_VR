using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Battleship.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialPostgreSQL : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GameLevels",
                columns: table => new
                {
                    level_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    level_name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    board_size = table.Column<int>(type: "integer", nullable: true, defaultValue: 10),
                    time_limit = table.Column<int>(type: "integer", nullable: true, defaultValue: 30)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__GameLeve__034616434D929083", x => x.level_id);
                });

            migrationBuilder.CreateTable(
                name: "Groups",
                columns: table => new
                {
                    group_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    group_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, defaultValue: "Active")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Groups__D57795A09E7C04EB", x => x.group_id);
                });

            migrationBuilder.CreateTable(
                name: "ShipTypes",
                columns: table => new
                {
                    ship_type_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ship_name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    size = table.Column<int>(type: "integer", nullable: false),
                    model_code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__ShipType__2B4ADB9975301482", x => x.ship_type_id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    user_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    username = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    password_hash = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    email = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Users__B9BE370FEBC819B1", x => x.user_id);
                });

            migrationBuilder.CreateTable(
                name: "Level_Ship_Configs",
                columns: table => new
                {
                    config_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    level_id = table.Column<int>(type: "integer", nullable: false),
                    ship_type_id = table.Column<int>(type: "integer", nullable: false),
                    quantity = table.Column<int>(type: "integer", nullable: true, defaultValue: 1)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Level_Sh__4AD1BFF1E7CFB479", x => x.config_id);
                    table.ForeignKey(
                        name: "FK__Level_Shi__level__4D94879B",
                        column: x => x.level_id,
                        principalTable: "GameLevels",
                        principalColumn: "level_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK__Level_Shi__ship___4E88ABD4",
                        column: x => x.ship_type_id,
                        principalTable: "ShipTypes",
                        principalColumn: "ship_type_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Players",
                columns: table => new
                {
                    player_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    user_id = table.Column<int>(type: "integer", nullable: false),
                    group_id = table.Column<int>(type: "integer", nullable: false),
                    display_name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    current_elo = table.Column<int>(type: "integer", nullable: true, defaultValue: 1000),
                    exp_points = table.Column<int>(type: "integer", nullable: true, defaultValue: 0),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Players__44DA120CA7F4363E", x => x.player_id);
                    table.ForeignKey(
                        name: "FK__Players__group_i__440B1D61",
                        column: x => x.group_id,
                        principalTable: "Groups",
                        principalColumn: "group_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK__Players__user_id__4316F928",
                        column: x => x.user_id,
                        principalTable: "Users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Games",
                columns: table => new
                {
                    game_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    level_id = table.Column<int>(type: "integer", nullable: false),
                    player1_id = table.Column<int>(type: "integer", nullable: false),
                    player2_id = table.Column<int>(type: "integer", nullable: false),
                    current_turn_player_id = table.Column<int>(type: "integer", nullable: true),
                    start_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    end_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    winner_id = table.Column<int>(type: "integer", nullable: true),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, defaultValue: "Setup")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Games__FFE11FCF9EA3228F", x => x.game_id);
                    table.ForeignKey(
                        name: "FK__Games__level_id__5441852A",
                        column: x => x.level_id,
                        principalTable: "GameLevels",
                        principalColumn: "level_id");
                    table.ForeignKey(
                        name: "FK__Games__player1_i__5535A963",
                        column: x => x.player1_id,
                        principalTable: "Players",
                        principalColumn: "player_id");
                    table.ForeignKey(
                        name: "FK__Games__player2_i__5629CD9C",
                        column: x => x.player2_id,
                        principalTable: "Players",
                        principalColumn: "player_id");
                    table.ForeignKey(
                        name: "FK__Games__winner_id__571DF1D5",
                        column: x => x.winner_id,
                        principalTable: "Players",
                        principalColumn: "player_id");
                });

            migrationBuilder.CreateTable(
                name: "ShipPlacements",
                columns: table => new
                {
                    placement_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    game_id = table.Column<int>(type: "integer", nullable: false),
                    player_id = table.Column<int>(type: "integer", nullable: false),
                    ship_type_id = table.Column<int>(type: "integer", nullable: false),
                    x_coord = table.Column<int>(type: "integer", nullable: false),
                    y_coord = table.Column<int>(type: "integer", nullable: false),
                    orientation = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    current_health = table.Column<int>(type: "integer", nullable: false),
                    is_sunk = table.Column<bool>(type: "boolean", nullable: true, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__ShipPlac__C9DAD93CB08879DE", x => x.placement_id);
                    table.ForeignKey(
                        name: "FK__ShipPlace__game___5BE2A6F2",
                        column: x => x.game_id,
                        principalTable: "Games",
                        principalColumn: "game_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK__ShipPlace__playe__5CD6CB2B",
                        column: x => x.player_id,
                        principalTable: "Players",
                        principalColumn: "player_id");
                    table.ForeignKey(
                        name: "FK__ShipPlace__ship___5DCAEF64",
                        column: x => x.ship_type_id,
                        principalTable: "ShipTypes",
                        principalColumn: "ship_type_id");
                });

            migrationBuilder.CreateTable(
                name: "Turns",
                columns: table => new
                {
                    turn_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    game_id = table.Column<int>(type: "integer", nullable: false),
                    player_id = table.Column<int>(type: "integer", nullable: false),
                    x_coord = table.Column<int>(type: "integer", nullable: false),
                    y_coord = table.Column<int>(type: "integer", nullable: false),
                    result = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Turns__40E3683096253DEB", x => x.turn_id);
                    table.ForeignKey(
                        name: "FK__Turns__game_id__628FA481",
                        column: x => x.game_id,
                        principalTable: "Games",
                        principalColumn: "game_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK__Turns__player_id__6383C8BA",
                        column: x => x.player_id,
                        principalTable: "Players",
                        principalColumn: "player_id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Games_level_id",
                table: "Games",
                column: "level_id");

            migrationBuilder.CreateIndex(
                name: "IX_Games_player1_id",
                table: "Games",
                column: "player1_id");

            migrationBuilder.CreateIndex(
                name: "IX_Games_player2_id",
                table: "Games",
                column: "player2_id");

            migrationBuilder.CreateIndex(
                name: "IX_Games_winner_id",
                table: "Games",
                column: "winner_id");

            migrationBuilder.CreateIndex(
                name: "IX_Level_Ship_Configs_level_id",
                table: "Level_Ship_Configs",
                column: "level_id");

            migrationBuilder.CreateIndex(
                name: "IX_Level_Ship_Configs_ship_type_id",
                table: "Level_Ship_Configs",
                column: "ship_type_id");

            migrationBuilder.CreateIndex(
                name: "IX_Players_group_id",
                table: "Players",
                column: "group_id");

            migrationBuilder.CreateIndex(
                name: "UQ_User_Group",
                table: "Players",
                columns: new[] { "user_id", "group_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ShipPlacements_game_id",
                table: "ShipPlacements",
                column: "game_id");

            migrationBuilder.CreateIndex(
                name: "IX_ShipPlacements_player_id",
                table: "ShipPlacements",
                column: "player_id");

            migrationBuilder.CreateIndex(
                name: "IX_ShipPlacements_ship_type_id",
                table: "ShipPlacements",
                column: "ship_type_id");

            migrationBuilder.CreateIndex(
                name: "IX_Turns_game_id",
                table: "Turns",
                column: "game_id");

            migrationBuilder.CreateIndex(
                name: "IX_Turns_player_id",
                table: "Turns",
                column: "player_id");

            migrationBuilder.CreateIndex(
                name: "UQ__Users__F3DBC5721B18030C",
                table: "Users",
                column: "username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Level_Ship_Configs");

            migrationBuilder.DropTable(
                name: "ShipPlacements");

            migrationBuilder.DropTable(
                name: "Turns");

            migrationBuilder.DropTable(
                name: "ShipTypes");

            migrationBuilder.DropTable(
                name: "Games");

            migrationBuilder.DropTable(
                name: "GameLevels");

            migrationBuilder.DropTable(
                name: "Players");

            migrationBuilder.DropTable(
                name: "Groups");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
