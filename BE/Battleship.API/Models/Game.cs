using System;
using System.Collections.Generic;

namespace Battleship.API.Models;

public partial class Game
{
    public int GameId { get; set; }

    public int LevelId { get; set; }

    public int Player1Id { get; set; }

    public int Player2Id { get; set; }

    public int? CurrentTurnPlayerId { get; set; }

    public DateTime? StartTime { get; set; }

    public DateTime? EndTime { get; set; }

    public int? WinnerId { get; set; }

    public string? Status { get; set; }

    public virtual GameLevel Level { get; set; } = null!;

    public virtual Player Player1 { get; set; } = null!;

    public virtual Player Player2 { get; set; } = null!;

    public virtual ICollection<ShipPlacement> ShipPlacements { get; set; } = new List<ShipPlacement>();

    public virtual ICollection<Turn> Turns { get; set; } = new List<Turn>();

    public virtual Player? Winner { get; set; }
}
