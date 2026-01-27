using System;
using System.Collections.Generic;

namespace Battleship.API.Models;

public partial class GameLevel
{
    public int LevelId { get; set; }

    public string LevelName { get; set; } = null!;

    public int? BoardSize { get; set; }

    public int? TimeLimit { get; set; }

    public virtual ICollection<Game> Games { get; set; } = new List<Game>();

    public virtual ICollection<LevelShipConfig> LevelShipConfigs { get; set; } = new List<LevelShipConfig>();
}
