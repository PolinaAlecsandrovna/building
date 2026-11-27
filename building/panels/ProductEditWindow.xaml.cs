using building.Models;
using Microsoft.Win32;
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace building.panels;

public partial class ProductEditWindow : Window
{
    private readonly long? _id;
    private string? _newImage;
    private string? _oldImage;

    public ProductEditWindow(long? id)
    {
        InitializeComponent();
        _id = id;

        using var db = new AppDbContext();
        CategoryBox.ItemsSource = db.Categories.OrderBy(c => c.Name).ToList();
        ManufacturerBox.ItemsSource = db.Manufacturers.OrderBy(m => m.Name).ToList();
        SupplierBox.ItemsSource = db.Suppliers.OrderBy(s => s.Name).ToList();
        UnitBox.ItemsSource = db.Units.ToList();

        if (id == null)
        {
            Title = "Добавление товара";
            return;
        }

        Title = "Редактирование товара";
        var product = db.Products.Find(id);
        if (product == null)
        {
            return;
        }

        NameBox.Text = product.Name;
        DescriptionBox.Text = product.Description ?? "";
        PriceBox.Text = product.Price.ToString("0.00");
        StockBox.Text = product.StockQuantity.ToString();
        DiscountBox.Text = product.DiscountPercent.ToString("0.##");
        CategoryBox.SelectedValue = product.CategoryId;
        ManufacturerBox.SelectedValue = product.ManufacturerId;
        SupplierBox.SelectedValue = product.SupplierId;
        UnitBox.SelectedValue = product.UnitId;

        _oldImage = product.ImagePath;
        ImagePreview.Source = LoadImage(product.ImagePath);

        // ID показываем только при редактировании и только для чтения
        IdPanel.Visibility = Visibility.Visible;
        IdBox.Text = product.ProductId.ToString();
    }

    private static BitmapImage? LoadImage(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return null;
        }

        var full = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, path);
        return File.Exists(full) ? new BitmapImage(new Uri(full)) : null;
    }

    private void ChooseImage_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog { Filter = "Изображения|*.png;*.jpg;*.jpeg" };
        if (dialog.ShowDialog() != true)
        {
            return;
        }

        var folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
        Directory.CreateDirectory(folder);

        var name = Guid.NewGuid().ToString("N") + ".png";
        var target = Path.Combine(folder, name);

        var image = new BitmapImage(new Uri(dialog.FileName));
        var scale = Math.Min(1.0, Math.Min(300.0 / image.PixelWidth, 200.0 / image.PixelHeight));
        var resized = new TransformedBitmap(image, new ScaleTransform(scale, scale));

        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(resized));
        using (var stream = File.Create(target))
        {
            encoder.Save(stream);
        }

        _newImage = Path.Combine("Images", name);
        ImagePreview.Source = new BitmapImage(new Uri(target));
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameBox.Text))
        {
            MessageBox.Show("Введите наименование товара.", "Проверка",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (!decimal.TryParse(PriceBox.Text, out var price) || price < 0)
        {
            MessageBox.Show("Цена должна быть неотрицательным числом.", "Проверка",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (!int.TryParse(StockBox.Text, out var stock) || stock < 0)
        {
            MessageBox.Show("Количество на складе не может быть отрицательным.", "Проверка",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (!decimal.TryParse(DiscountBox.Text, out var discount) || discount < 0 || discount > 100)
        {
            MessageBox.Show("Скидка должна быть от 0 до 100 %.", "Проверка",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (CategoryBox.SelectedItem is not Category category ||
            ManufacturerBox.SelectedItem is not Manufacturer manufacturer ||
            SupplierBox.SelectedItem is not Supplier supplier ||
            UnitBox.SelectedItem is not Unit unit)
        {
            MessageBox.Show("Выберите значения во всех выпадающих списках.", "Проверка",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        using var db = new AppDbContext();

        Product product;
        if (_id == null)
        {
            product = new Product();
            db.Products.Add(product);
        }
        else
        {
            product = db.Products.Find(_id)!;
        }

        product.Name = NameBox.Text.Trim();
        product.Description = DescriptionBox.Text.Trim();
        product.CategoryId = category.CategoryId;
        product.ManufacturerId = manufacturer.ManufacturerId;
        product.SupplierId = supplier.SupplierId;
        product.UnitId = unit.UnitId;
        product.Price = price;
        product.StockQuantity = stock;
        product.DiscountPercent = discount;

        if (_newImage != null)
        {
            product.ImagePath = _newImage;
        }

        db.SaveChanges();

        if (_newImage != null && !string.IsNullOrWhiteSpace(_oldImage))
        {
            var oldFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, _oldImage);
            if (File.Exists(oldFile))
            {
                File.Delete(oldFile);
            }
        }

        DialogResult = true;
    }
}
