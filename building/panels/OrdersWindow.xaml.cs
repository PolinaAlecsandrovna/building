using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.EntityFrameworkCore;
using building.Models;

namespace building.panels;

public partial class OrdersWindow : Window
{
    private readonly AppUser _user;
    private readonly bool _isAdmin;

    public OrdersWindow(AppUser user)
    {
        InitializeComponent();
        _user = user;
        _isAdmin = user.Role?.Code == "admin";

        UserText.Text = user.FullName;
        AddButton.Visibility = _isAdmin ? Visibility.Visible : Visibility.Collapsed;
        DeleteButton.Visibility = _isAdmin ? Visibility.Visible : Visibility.Collapsed;

        LoadOrders();
    }

    private void LoadOrders()
    {
        using var db = new AppDbContext();

        const string sql = @"SELECT order_id AS ""Id"", article AS ""Article"", status AS ""Status"",
                                    pickup_point AS ""PickupPoint"", order_date AS ""OrderDate"",
                                    issue_date AS ""IssueDate"", total_amount AS ""Total""
                             FROM v_order_card ORDER BY order_date DESC";

        OrdersGrid.ItemsSource = db.Database.SqlQueryRaw<OrderRow>(sql).ToList();
    }

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        var window = new OrderEditWindow(null) { Owner = this };
        if (window.ShowDialog() == true)
        {
            LoadOrders();
        }
    }

    private void Row_Click(object sender, MouseButtonEventArgs e)
    {
        if (!_isAdmin)
        {
            return;
        }

        if (sender is DataGridRow gridRow && gridRow.DataContext is OrderRow order)
        {
            var window = new OrderEditWindow(order.Id) { Owner = this };
            if (window.ShowDialog() == true)
            {
                LoadOrders();
            }
        }
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (OrdersGrid.SelectedItem is not OrderRow row)
        {
            MessageBox.Show("Выберите заказ в списке.", "Удаление",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        if (MessageBox.Show($"Удалить заказ {row.Article}?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
        {
            return;
        }

        using var db = new AppDbContext();
        var order = db.CustomerOrders.Find(row.Id);
        if (order != null)
        {
            db.CustomerOrders.Remove(order);
            db.SaveChanges();
        }

        LoadOrders();
    }

    private void Back_Click(object sender, RoutedEventArgs e)
    {
        new ProductsWindow(_user).Show();
        Close();
    }
}

public class OrderRow
{
    public long Id { get; set; }
    public string Article { get; set; } = "";
    public string Status { get; set; } = "";
    public string PickupPoint { get; set; } = "";
    public DateOnly OrderDate { get; set; }
    public DateOnly? IssueDate { get; set; }
    public decimal Total { get; set; }
}
