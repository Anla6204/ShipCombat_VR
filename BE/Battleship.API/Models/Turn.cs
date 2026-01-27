using System;
using System.Collections.Generic;

namespace Battleship.API.Models;

public partial class Turn
{
    public long TurnId { get; set; }

    public int GameId { get; set; }

    public int PlayerId { get; set; }

    public int XCoord { get; set; }

    public int YCoord { get; set; }

    public string Result { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public virtual Game Game { get; set; } = null!;

    public virtual Player Player { get; set; } = null!;
}
