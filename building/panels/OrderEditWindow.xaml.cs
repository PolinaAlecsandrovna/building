using System;
using System.Linq;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using building.Models;

namespace building.panels;

public partial class OrderEditWindow : Window
{
    private readonly long? _id;

    public OrderEditWindow(long? id)
    {
        InitializeComponent();
        _id = id;

        using var db = new AppDbContext();

        ClientBox.ItemsSource = db.AppUsers
            .Where(u => u.Role!.Code == "client")
            .OrderBy(u => u.LastName)
            .ToList();
        StatusBox.ItemsSource = db.OrderStatuses.OrderBy(s => s.Name).ToList();

        PointBox.ItemsSource = db.Database
            .SqlQueryRaw<PointRow>(@"SELECT pickup_point_id AS ""Id"", address AS ""Address""
                                     FROM v_pickup_point ORDER BY address")
            .ToList();

        if (id == null)
        {
            Title = "Добавление заказа";
            ArticleBox.Text = "автоматически";
            OrderDatePicker.SelectedDate = DateTime.Today;
            return;
        }

        Title = "Редактирование заказа";
        var order = db.CustomerOrders.Find(id);
        if (order == null)
        {
            return;
        }

        ArticleBox.Text = order.Article;
        ClientBox.SelectedValue = order.UserId;
        StatusBox.SelectedValue = order.OrderStatusId;
        PointBox.SelectedValue = order.PickupPointId;
        OrderDatePicker.SelectedDate = order.OrderDate.ToDateTime(TimeOnly.MinValue);
        IssueDatePicker.SelectedDate = order.IssueDate?.ToDateTime(TimeOnly.MinValue);
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (ClientBox.SelectedItem is not AppUser client ||
            StatusBox.SelectedItem is not OrderStatus status ||
            PointBox.SelectedItem is not PointRow point)
        {
            MessageBox.Show("Выберите клиента, статус и пункт выдачи.", "Проверка",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (OrderDatePicker.SelectedDate == null)
        {
            MessageBox.Show("Укажите дату заказа.", "Проверка",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        using var db = new AppDbContext();

        CustomerOrder order;
        if (_id == null)
        {
            order = new CustomerOrder();
            db.CustomerOrders.Add(order);
        }
        else
        {
            order = db.CustomerOrders.Find(_id)!;
        }

        order.UserId = client.UserId;
        order.OrderStatusId = status.OrderStatusId;
        order.PickupPointId = point.Id;
        order.OrderDate = DateOnly.FromDateTime(OrderDatePicker.SelectedDate.Value);
        order.IssueDate = IssueDatePicker.SelectedDate is DateTime issue
            ? DateOnly.FromDateTime(issue)
            : null;

        try
        {
            db.SaveChanges();
            DialogResult = true;
        }
        catch (DbUpdateException)
        {
            MessageBox.Show("Дата выдачи не может быть раньше даты заказа.",
                "Ошибка сохранения", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}

public class PointRow
{
    public short Id { get; set; }
    public string Address { get; set; } = "";
}
