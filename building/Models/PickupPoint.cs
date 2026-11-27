using System;
using System.Collections.Generic;

namespace building.Models;

/// <summary>
/// Пункты выдачи заказов, импортированные из Excel
/// </summary>
public partial class PickupPoint
{
    public short PickupPointId { get; set; }

    /// <summary>
    /// Почтовый индекс, 6 цифр
    /// </summary>
    public string PostalIndex { get; set; } = null!;

    public short CityId { get; set; }

    public short StreetId { get; set; }

    /// <summary>
    /// Номер дома; NULL — дом в источнике не указан
    /// </summary>
    public string? House { get; set; }

    public virtual CityStreet CityStreet { get; set; } = null!;

    public virtual ICollection<CustomerOrder> CustomerOrders { get; set; } = new List<CustomerOrder>();
}
