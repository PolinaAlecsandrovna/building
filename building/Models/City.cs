using System;
using System.Collections.Generic;

namespace building.Models;

/// <summary>
/// Города пунктов выдачи
/// </summary>
public partial class City
{
    public short CityId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<CityStreet> CityStreets { get; set; } = new List<CityStreet>();
}
