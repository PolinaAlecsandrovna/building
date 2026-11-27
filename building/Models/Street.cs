using System;
using System.Collections.Generic;

namespace building.Models;

/// <summary>
/// Улицы (уникальные названия)
/// </summary>
public partial class Street
{
    public short StreetId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<CityStreet> CityStreets { get; set; } = new List<CityStreet>();
}
