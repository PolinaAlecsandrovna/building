using System;
using System.Collections.Generic;

namespace building.Models;

/// <summary>
/// Справочник статусов заказа
/// </summary>
public partial class OrderStatus
{
    public short OrderStatusId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<CustomerOrder> CustomerOrders { get; set; } = new List<CustomerOrder>();
}
