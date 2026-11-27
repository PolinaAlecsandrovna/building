using System;
using System.Collections.Generic;

namespace building.Models;

/// <summary>
/// Позиции заказа
/// </summary>
public partial class OrderItem
{
    public long OrderId { get; set; }

    public long ProductId { get; set; }

    public int Quantity { get; set; }

    /// <summary>
    /// Цена товара на момент оформления заказа
    /// </summary>
    public decimal UnitPrice { get; set; }

    public virtual CustomerOrder Order { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;
}
