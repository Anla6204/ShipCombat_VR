using System;
using System.Collections.Generic;

namespace Battleship.API.Models;

public partial class ShipPlacement
{
    public long PlacementId { get; set; }

    public int GameId { get; set; }

    public int PlayerId { get; set; }

    public int ShipTypeId { get; set; }

    public int XCoord { get; set; }

    public int YCoord { get; set; }

    public string Orientation { get; set; } = null!;

    public int CurrentHealth { get; set; }

    public bool? IsSunk { get; set; }

    public virtual Game Game { get; set; } = null!;

    public virtual Player Player { get; set; } = null!;

    public virtual ShipType ShipType { get; set; } = null!;
}
