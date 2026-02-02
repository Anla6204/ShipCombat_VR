using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Battleship.API.Models;

public partial class BattleshipDbContext : DbContext
{
    public BattleshipDbContext()
    {
    }

    public BattleshipDbContext(DbContextOptions<BattleshipDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Game> Games { get; set; }

    public virtual DbSet<GameLevel> GameLevels { get; set; }

    public virtual DbSet<Group> Groups { get; set; }

    public virtual DbSet<LevelShipConfig> LevelShipConfigs { get; set; }

    public virtual DbSet<Player> Players { get; set; }

    public virtual DbSet<ShipPlacement> ShipPlacements { get; set; }

    public virtual DbSet<ShipType> ShipTypes { get; set; }

    public virtual DbSet<Turn> Turns { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Connection string được cấu hình từ Program.cs
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Game>(entity =>
        {
            entity.HasKey(e => e.GameId).HasName("PK__Games__FFE11FCF9EA3228F");

            entity.Property(e => e.GameId).HasColumnName("game_id");
            entity.Property(e => e.CurrentTurnPlayerId).HasColumnName("current_turn_player_id");
            entity.Property(e => e.EndTime)
                .HasColumnName("end_time");
            entity.Property(e => e.LevelId).HasColumnName("level_id");
            entity.Property(e => e.Player1Id).HasColumnName("player1_id");
            entity.Property(e => e.Player2Id).HasColumnName("player2_id");
            entity.Property(e => e.StartTime)
                .HasColumnName("start_time");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("Setup")
                .HasColumnName("status");
            entity.Property(e => e.WinnerId).HasColumnName("winner_id");

            entity.HasOne(d => d.Level).WithMany(p => p.Games)
                .HasForeignKey(d => d.LevelId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Games__level_id__5441852A");

            entity.HasOne(d => d.Player1).WithMany(p => p.GamePlayer1s)
                .HasForeignKey(d => d.Player1Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Games__player1_i__5535A963");

            entity.HasOne(d => d.Player2).WithMany(p => p.GamePlayer2s)
                .HasForeignKey(d => d.Player2Id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Games__player2_i__5629CD9C");

            entity.HasOne(d => d.Winner).WithMany(p => p.GameWinners)
                .HasForeignKey(d => d.WinnerId)
                .HasConstraintName("FK__Games__winner_id__571DF1D5");
        });

        modelBuilder.Entity<GameLevel>(entity =>
        {
            entity.HasKey(e => e.LevelId).HasName("PK__GameLeve__034616434D929083");

            entity.Property(e => e.LevelId).HasColumnName("level_id");
            entity.Property(e => e.BoardSize)
                .HasDefaultValue(10)
                .HasColumnName("board_size");
            entity.Property(e => e.LevelName)
                .HasMaxLength(50)
                .HasColumnName("level_name");
            entity.Property(e => e.TimeLimit)
                .HasDefaultValue(30)
                .HasColumnName("time_limit");
        });

        modelBuilder.Entity<Group>(entity =>
        {
            entity.HasKey(e => e.GroupId).HasName("PK__Groups__D57795A09E7C04EB");

            entity.Property(e => e.GroupId).HasColumnName("group_id");
            entity.Property(e => e.GroupName)
                .HasMaxLength(100)
                .HasColumnName("group_name");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("Active")
                .HasColumnName("status");
        });

        modelBuilder.Entity<LevelShipConfig>(entity =>
        {
            entity.HasKey(e => e.ConfigId).HasName("PK__Level_Sh__4AD1BFF1E7CFB479");

            entity.ToTable("Level_Ship_Configs");

            entity.Property(e => e.ConfigId).HasColumnName("config_id");
            entity.Property(e => e.LevelId).HasColumnName("level_id");
            entity.Property(e => e.Quantity)
                .HasDefaultValue(1)
                .HasColumnName("quantity");
            entity.Property(e => e.ShipTypeId).HasColumnName("ship_type_id");

            entity.HasOne(d => d.Level).WithMany(p => p.LevelShipConfigs)
                .HasForeignKey(d => d.LevelId)
                .HasConstraintName("FK__Level_Shi__level__4D94879B");

            entity.HasOne(d => d.ShipType).WithMany(p => p.LevelShipConfigs)
                .HasForeignKey(d => d.ShipTypeId)
                .HasConstraintName("FK__Level_Shi__ship___4E88ABD4");
        });

        modelBuilder.Entity<Player>(entity =>
        {
            entity.HasKey(e => e.PlayerId).HasName("PK__Players__44DA120CA7F4363E");

            entity.HasIndex(e => new { e.UserId, e.GroupId }, "UQ_User_Group").IsUnique();

            entity.Property(e => e.PlayerId).HasColumnName("player_id");
            entity.Property(e => e.CreatedAt)
                .HasColumnName("created_at");
            entity.Property(e => e.CurrentElo)
                .HasDefaultValue(1000)
                .HasColumnName("current_elo");
            entity.Property(e => e.DisplayName)
                .HasMaxLength(50)
                .HasColumnName("display_name");
            entity.Property(e => e.ExpPoints)
                .HasDefaultValue(0)
                .HasColumnName("exp_points");
            entity.Property(e => e.GroupId).HasColumnName("group_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Group).WithMany(p => p.Players)
                .HasForeignKey(d => d.GroupId)
                .HasConstraintName("FK__Players__group_i__440B1D61");

            entity.HasOne(d => d.User).WithMany(p => p.Players)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__Players__user_id__4316F928");
        });

        modelBuilder.Entity<ShipPlacement>(entity =>
        {
            entity.HasKey(e => e.PlacementId).HasName("PK__ShipPlac__C9DAD93CB08879DE");

            entity.Property(e => e.PlacementId).HasColumnName("placement_id");
            entity.Property(e => e.CurrentHealth).HasColumnName("current_health");
            entity.Property(e => e.GameId).HasColumnName("game_id");
            entity.Property(e => e.IsSunk)
                .HasDefaultValue(false)
                .HasColumnName("is_sunk");
            entity.Property(e => e.Orientation)
                .HasMaxLength(20)
                .HasColumnName("orientation");
            entity.Property(e => e.PlayerId).HasColumnName("player_id");
            entity.Property(e => e.ShipTypeId).HasColumnName("ship_type_id");
            entity.Property(e => e.XCoord).HasColumnName("x_coord");
            entity.Property(e => e.YCoord).HasColumnName("y_coord");

            entity.HasOne(d => d.Game).WithMany(p => p.ShipPlacements)
                .HasForeignKey(d => d.GameId)
                .HasConstraintName("FK__ShipPlace__game___5BE2A6F2");

            entity.HasOne(d => d.Player).WithMany(p => p.ShipPlacements)
                .HasForeignKey(d => d.PlayerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ShipPlace__playe__5CD6CB2B");

            entity.HasOne(d => d.ShipType).WithMany(p => p.ShipPlacements)
                .HasForeignKey(d => d.ShipTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ShipPlace__ship___5DCAEF64");
        });

        modelBuilder.Entity<ShipType>(entity =>
        {
            entity.HasKey(e => e.ShipTypeId).HasName("PK__ShipType__2B4ADB9975301482");

            entity.Property(e => e.ShipTypeId).HasColumnName("ship_type_id");
            entity.Property(e => e.ModelCode)
                .HasMaxLength(50)
                .HasColumnName("model_code");
            entity.Property(e => e.ShipName)
                .HasMaxLength(50)
                .HasColumnName("ship_name");
            entity.Property(e => e.Size).HasColumnName("size");
        });

        modelBuilder.Entity<Turn>(entity =>
        {
            entity.HasKey(e => e.TurnId).HasName("PK__Turns__40E3683096253DEB");

            entity.Property(e => e.TurnId).HasColumnName("turn_id");
            entity.Property(e => e.CreatedAt)
                .HasColumnName("created_at");
            entity.Property(e => e.GameId).HasColumnName("game_id");
            entity.Property(e => e.PlayerId).HasColumnName("player_id");
            entity.Property(e => e.Result)
                .HasMaxLength(20)
                .HasColumnName("result");
            entity.Property(e => e.XCoord).HasColumnName("x_coord");
            entity.Property(e => e.YCoord).HasColumnName("y_coord");

            entity.HasOne(d => d.Game).WithMany(p => p.Turns)
                .HasForeignKey(d => d.GameId)
                .HasConstraintName("FK__Turns__game_id__628FA481");

            entity.HasOne(d => d.Player).WithMany(p => p.Turns)
                .HasForeignKey(d => d.PlayerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Turns__player_id__6383C8BA");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__B9BE370FEBC819B1");

            entity.HasIndex(e => e.Username, "UQ__Users__F3DBC5721B18030C").IsUnique();

            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.CreatedAt)
                .HasColumnName("created_at");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .HasColumnName("email");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(255)
                .HasColumnName("password_hash");
            entity.Property(e => e.Username)
                .HasMaxLength(50)
                .HasColumnName("username");

            entity.Property(e => e.Role)
                .HasMaxLength(20)
                .HasDefaultValueSql("'Player'") // Removing ::character varying for generic SQL compatibility, or keep if Postgres specific logic is handled by provider
                .HasColumnName("role");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
