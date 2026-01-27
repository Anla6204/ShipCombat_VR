using System;
using System.Collections.Generic;

namespace Battleship.API.Models;

public partial class Group
{
    public int GroupId { get; set; }

    public string GroupName { get; set; } = null!;

    public string? Status { get; set; }

    public virtual ICollection<Player> Players { get; set; } = new List<Player>();
}
