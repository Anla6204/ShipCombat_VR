using System;
using System.Collections.Generic;

namespace Battleship.API.Models;

public partial class Player
{
    public int PlayerId { get; set; }

    public int UserId { get; set; }

    public int GroupId { get; set; }

    public string DisplayName { get; set; } = null!;

    public int? CurrentElo { get; set; }

    public int? ExpPoints { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<Game> GamePlayer1s { get; set; } = new List<Game>();

    public virtual ICollection<Game> GamePlayer2s { get; set; } = new List<Game>();

    public virtual ICollection<Game> GameWinners { get; set; } = new List<Game>();

    public virtual Group Group { get; set; } = null!;

    public virtual ICollection<ShipPlacement> ShipPlacements { get; set; } = new List<ShipPlacement>();

    public virtual ICollection<Turn> Turns { get; set; } = new List<Turn>();

    public virtual User User { get; set; } = null!;
}
