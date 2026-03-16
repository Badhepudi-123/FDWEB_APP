using System;
using System.Collections.Generic;

namespace FDWEB_APP.Models;

public partial class Delivery
{
    public int DeliveryId { get; set; }

    public int? OrderId { get; set; }

    public string? DeliveryPersonName { get; set; }

    public string? DeliveryStatus { get; set; }

    public DateTime? DeliveryTime { get; set; }
}
