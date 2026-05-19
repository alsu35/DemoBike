using Avalonia.Controls;
using Avalonia.Interactivity;
using dbApp;
using System.Linq;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using Avalonia.Media.Imaging;
using System.IO;
using System;
using Avalonia.Platform.Storage;
using Avalonia;

namespace BikeApp;

public partial class AddEditProductWindow : Window
{
    private readonly AppDbContext _context;
    private readonly Product? _product;
    private string? _selectedImagePath;
    private string? _oldImageName;

    public AddEditProductWindow(Product? product = null)
    {
        InitializeComponent();
        _context = new AppDbContext();
        _product = product;

        LoadComboBoxes();

        if (_product != null)
        {
            TitleText.Text = "Редактирование товара";
            IdTextBlock.Text = $"ID: {_product.Id}";
            IdTextBlock.IsVisible = true;
            ArticleTextBox.Text = _product.Article;
            NameTextBox.Text = _product.Name;
            DescriptionTextBox.Text = _product.Description;
            ManufacturerTextBox.Text = _product.Manufacturer;
            PriceTextBox.Text = _product.Price.ToString();
            UnitTextBox.Text = _product.Unit;
            StockTextBox.Text = _product.Stock?.ToString();
            DiscountTextBox.Text = _product.Discount?.ToString();
            ImageTextBox.Text = _product.Image;
            _oldImageName = _product.Image;
            CategoryComboBox.SelectedItem = _product.Category;
            SupplierComboBox.SelectedItem = _product.Supplier;
        }
        else
        {
            TitleText.Text = "Добавление товара";
        }
    }
    // Фильтрация  по категории и поставщик
    private void LoadComboBoxes()
    {
        var categories = _context.Products
            .Where(p => p.Category != null)
            .Select(p => p.Category)
            .Distinct()
            .ToList();
        CategoryComboBox.ItemsSource = categories;

        var suppliers = _context.Products
            .Where(p => p.Supplier != null)
            .Select(p => p.Supplier)
            .Distinct()
            .ToList();
        SupplierComboBox.ItemsSource = suppliers;
    }
    // Выбор изображения из файла
    private async void BrowseImage_Click(object? sender, RoutedEventArgs e)
    {
        var topLevel = TopLevel.GetTopLevel(this);
        var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Выберите изображение",
            AllowMultiple = false,
            FileTypeFilter = new[] { FilePickerFileTypes.ImageAll }
        });

        if (files.Count > 0)
        {
            _selectedImagePath = files[0].Path.LocalPath;
            ImageTextBox.Text = Path.GetFileName(_selectedImagePath);
        }
    }

    // Сохранение изображения
    private void SaveImage()
    {
        if (!string.IsNullOrEmpty(_selectedImagePath) && !string.IsNullOrEmpty(ImageTextBox.Text))
        {
            string targetDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets");
            Directory.CreateDirectory(targetDir);
            string targetPath = Path.Combine(targetDir, ImageTextBox.Text);

            if (!string.IsNullOrEmpty(_oldImageName) && _oldImageName != ImageTextBox.Text)
            {
                string oldPath = Path.Combine(targetDir, _oldImageName);
                if (File.Exists(oldPath)) File.Delete(oldPath);
            }

            using var image = new Bitmap(_selectedImagePath);
            using var resized = image.CreateScaledBitmap(new PixelSize(300, 200), BitmapInterpolationMode.HighQuality);
            resized.Save(targetPath);

            _oldImageName = ImageTextBox.Text;
        }
    }
    // Сохранение формы заказов
    private async void Save_Click(object? sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(ArticleTextBox.Text))
        {
            await MessageBoxManager.GetMessageBoxStandard("Ошибка", "Артикул обязателен для заполнения", ButtonEnum.Ok).ShowWindowDialogAsync(this);
            return;
        }

        if (string.IsNullOrWhiteSpace(NameTextBox.Text))
        {
            await MessageBoxManager.GetMessageBoxStandard("Ошибка", "Наименование обязательно для заполнения", ButtonEnum.Ok).ShowWindowDialogAsync(this);
            return;
        }

        if (!decimal.TryParse(PriceTextBox.Text, out var price) || price < 0)
        {
            await MessageBoxManager.GetMessageBoxStandard("Ошибка", "Цена не может быть отрицательной", ButtonEnum.Ok).ShowWindowDialogAsync(this);
            return;
        }

        if (!int.TryParse(StockTextBox.Text, out var stock) || stock < 0)
        {
            await MessageBoxManager.GetMessageBoxStandard("Ошибка", "Количество не может быть отрицательным", ButtonEnum.Ok).ShowWindowDialogAsync(this);
            return;
        }

        SaveImage();

        Product product;
        if (_product != null)
        {
            product = _context.Products.Find(_product.Id);
            if (product == null) return;
        }
        else
        {
            product = new Product();
            _context.Products.Add(product);
        }

        product.Article = ArticleTextBox.Text;
        product.Name = NameTextBox.Text;
        product.Category = CategoryComboBox.SelectedItem?.ToString();
        product.Description = DescriptionTextBox.Text;
        product.Manufacturer = ManufacturerTextBox.Text;
        product.Supplier = SupplierComboBox.SelectedItem?.ToString();
        product.Price = price;
        product.Unit = UnitTextBox.Text ?? "шт.";
        product.Stock = stock;
        product.Discount = int.TryParse(DiscountTextBox.Text, out var discount) ? discount : null;
        product.Image = ImageTextBox.Text;

        _context.SaveChanges();
        Close();
    }
    // Отмена и закрытие формы
    private void Cancel_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}