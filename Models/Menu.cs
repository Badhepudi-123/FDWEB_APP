using System;
using System.Collections.Generic;

namespace FDWEB_APP.Models;

public partial class Menu
{
    public int MenuId { get; set; }

    public int? RestaurantId { get; set; }

    public string? ItemName { get; set; }

    public string? Description { get; set; }

    public decimal? Price { get; set; }

    public bool? IsAvailable { get; set; }

    public virtual Restaurant? Restaurant { get; set; }
}
