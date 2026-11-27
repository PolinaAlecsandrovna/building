using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.EntityFrameworkCore;
using building.Models;

namespace building.panels;

public partial class ProductsWindow : Window
{
    private readonly AppUser? _user;
    private readonly bool _isAdmin;
    private readonly bool _canFilter;
    private List<ProductCard> _all = new();

    public ProductsWindow(AppUser? user)
    {
        InitializeComponent();
        _user = user;

        var role = user?.Role?.Code;
        _isAdmin = role == "admin";
        _canFilter = role is "admin" or "manager";

        UserText.Text = user?.FullName ?? "Гость";

        var filterVisibility = _canFilter ? Visibility.Visible : Visibility.Collapsed;
        SearchBox.Visibility = ManufacturerBox.Visibility = SortBox.Visibility = filterVisibility;
        OrdersButton.Visibility = filterVisibility;

        AddButton.Visibility = _isAdmin ? Visibility.Visible : Visibility.Collapsed;
        DeleteButton.Visibility = _isAdmin ? Visibility.Visible : Visibility.Collapsed;

        SortBox.ItemsSource = new[]
        {
            "Без сортировки", "Количество ↑", "Количество ↓",
            "Цена ↑", "Цена ↓", "Скидка ↑", "Скидка ↓"
        };
        SortBox.SelectedIndex = 0;

        LoadManufacturers();
        LoadProducts();
    }

    private void LoadManufacturers()
    {
        using var db = new AppDbContext();
        var items = new List<string> { "Все производители" };
        items.AddRange(db.Manufacturers.OrderBy(m => m.Name).Select(m => m.Name).ToList());
        ManufacturerBox.ItemsSource = items;
        ManufacturerBox.SelectedIndex = 0;
    }

    private void LoadProducts()
    {
        using var db = new AppDbContext();

        var products = db.Products
            .Include(p => p.Category)
            .Include(p => p.Manufacturer)
            .Include(p => p.Supplier)
            .Include(p => p.Unit)
            .OrderBy(p => p.Name)
            .ToList();

        _all = products.Select(p => new ProductCard
        {
            Id = p.ProductId,
            Name = p.Name,
            Category = p.Category.Name,
            Description = p.Description ?? "",
            Manufacturer = p.Manufacturer.Name,
            Supplier = p.Supplier.Name,
            Price = p.Price,
            Unit = p.Unit.ShortName,
            Stock = p.StockQuantity,
            DiscountPercent = p.DiscountPercent,
            ImageFile = string.IsNullOrWhiteSpace(p.ImagePath) ? null : p.ImagePath
        }).ToList();

        ApplyFilters();
    }

    private void Filters_Changed(object sender, EventArgs e)
    {
        ApplyFilters();
    }

    private void ApplyFilters()
    {
        IEnumerable<ProductCard> result = _all;

        if (_canFilter)
        {
            var search = SearchBox.Text.Trim();
            if (search != "")
            {
                result = result.Where(p =>
                    (p.Name + " " + p.Description + " " + p.Category + " " + p.Manufacturer + " " + p.Supplier)
                    .Contains(search, StringComparison.OrdinalIgnoreCase));
            }

            if (ManufacturerBox.SelectedIndex > 0)
            {
                var manufacturer = (string)ManufacturerBox.SelectedItem;
                result = result.Where(p => p.Manufacturer == manufacturer);
            }

            result = SortBox.SelectedIndex switch
            {
                1 => result.OrderBy(p => p.Stock),
                2 => result.OrderByDescending(p => p.Stock),
                3 => result.OrderBy(p => p.Price),
                4 => result.OrderByDescending(p => p.Price),
                5 => result.OrderBy(p => p.DiscountPercent),
                6 => result.OrderByDescending(p => p.DiscountPercent),
                _ => result
            };
        }

        ProductsList.ItemsSource = result.ToList();
    }

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        var window = new ProductEditWindow(null) { Owner = this };
        if (window.ShowDialog() == true)
        {
            LoadProducts();
        }
    }

    private void Card_Click(object sender, MouseButtonEventArgs e)
    {
        if (!_isAdmin)
        {
            return;
        }

        if (sender is FrameworkElement element && element.DataContext is ProductCard card)
        {
            var window = new ProductEditWindow(card.Id) { Owner = this };
            if (window.ShowDialog() == true)
            {
                LoadProducts();
            }
        }
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (ProductsList.SelectedItem is not ProductCard card)
        {
            MessageBox.Show("Выберите товар в списке.", "Удаление",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        if (MessageBox.Show($"Удалить товар «{card.Name}»?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
        {
            return;
        }

        try
        {
            using var db = new AppDbContext();
            var product = db.Products.Find(card.Id);
            if (product != null)
            {
                db.Products.Remove(product);
                db.SaveChanges();
            }
            LoadProducts();
        }
        catch (DbUpdateException)
        {
            MessageBox.Show("Товар присутствует в заказе и не может быть удалён.",
                "Ошибка удаления", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void Orders_Click(object sender, RoutedEventArgs e)
    {
        new OrdersWindow(_user!).Show();
        Close();
    }

    private void Exit_Click(object sender, RoutedEventArgs e)
    {
        new LoginWindow().Show();
        Close();
    }
}

public class ProductCard
{
    public long Id { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public string Description { get; set; } = "";
    public string Manufacturer { get; set; } = "";
    public string Supplier { get; set; } = "";
    public decimal Price { get; set; }
    public string Unit { get; set; } = "";
    public int Stock { get; set; }
    public decimal DiscountPercent { get; set; }
    public string? ImageFile { get; set; }

    public decimal FinalPrice => Math.Round(Price * (1 - DiscountPercent / 100m), 2);
    public bool HasDiscount => DiscountPercent > 0;
    public bool HasBigDiscount => DiscountPercent > 15;
    public bool IsOutOfStock => Stock == 0;
}