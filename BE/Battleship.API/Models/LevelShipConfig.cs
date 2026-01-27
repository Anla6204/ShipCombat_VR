using System;
using System.Collections.Generic;

namespace Battleship.API.Models;

public partial class LevelShipConfig
{
    public int ConfigId { get; set; }

    public int LevelId { get; set; }

    public int ShipTypeId { get; set; }

    public int? Quantity { get; set; }

    public virtual GameLevel Level { get; set; } = null!;

    public virtual ShipType ShipType { get; set; } = null!;
}
