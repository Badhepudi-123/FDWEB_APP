using System;
using System.Collections.Generic;

namespace FDWEB_APP.Models;

public partial class Restaurant
{
    public int RestaurantId { get; set; }

    public string? Name { get; set; }

    public string? Address { get; set; }

    public string? Phone { get; set; }

    public decimal? Rating { get; set; }

    public virtual ICollection<Menu> Menus { get; set; } = new List<Menu>();
}
