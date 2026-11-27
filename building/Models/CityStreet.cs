using System;
using System.Collections.Generic;

namespace building.Models;

/// <summary>
/// Связь «город — улица»: одноимённые улицы возможны в разных городах
/// </summary>
public partial class CityStreet
{
    public short CityId { get; set; }

    public short StreetId { get; set; }

    public virtual City City { get; set; } = null!;

    public virtual ICollection<PickupPoint> PickupPoints { get; set; } = new List<PickupPoint>();

    public virtual Street Street { get; set; } = null!;
}
