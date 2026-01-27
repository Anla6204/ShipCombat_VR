using System;
using System.Collections.Generic;

namespace Battleship.API.Models;

public partial class ShipType
{
    public int ShipTypeId { get; set; }

    public string ShipName { get; set; } = null!;

    public int Size { get; set; }

    public string? ModelCode { get; set; }

    public virtual ICollection<LevelShipConfig> LevelShipConfigs { get; set; } = new List<LevelShipConfig>();

    public virtual ICollection<ShipPlacement> ShipPlacements { get; set; } = new List<ShipPlacement>();
}
