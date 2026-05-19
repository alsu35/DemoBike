using Avalonia.Data.Converters;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using System;
using System.Globalization;
using System.IO;

namespace BikeApp;

// Подсветка фиолетовым при скидке > 15%
public class DiscountToBgConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is int discount && discount > 15)
            return new SolidColorBrush(Color.Parse("#483D8B"));
        return new SolidColorBrush(Colors.White);
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

// Серый фон при отсутствии товара на складе (stock = 0)
public class StockToBgConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is int stock && stock == 0)
            return new SolidColorBrush(Color.Parse("#A9A9A9"));
        return new SolidColorBrush(Colors.White);
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

// Загрузка изображения с заглушкой picture.png при отсутствии файла
public class ImageFallbackConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is string path && !string.IsNullOrEmpty(path))
        {
            try
            {
                if (path.StartsWith("avares://"))
                {
                    // Убираем расширение и ищем файл без учёта регистра
                    string resourcePath = path;
                    try
                    {
                        var uri = new Uri(resourcePath);
                        var asset = AssetLoader.Open(uri);
                        return new Bitmap(asset);
                    }
                    catch
                    {
                        // Пробуем разные варианты расширения
                        string withoutExt = resourcePath.Substring(0, resourcePath.LastIndexOf('.'));
                        foreach (var ext in new[] { ".jpg", ".JPG", ".jpeg", ".JPEG", ".png", ".PNG" })
                        {
                            try
                            {
                                var uri = new Uri(withoutExt + ext);
                                var asset = AssetLoader.Open(uri);
                                return new Bitmap(asset);
                            }
                            catch { }
                        }
                    }
                }
                else if (File.Exists(path))
                {
                    return new Bitmap(path);
                }
                else
                {
                    // Поиск файла в папке Assets без учёта регистра
                    string dir = Path.GetDirectoryName(path) ?? "";
                    string name = Path.GetFileNameWithoutExtension(path);
                    if (Directory.Exists(dir))
                    {
                        var files = Directory.GetFiles(dir, name + ".*");
                        if (files.Length > 0)
                            return new Bitmap(files[0]);
                    }
                }
            }
            catch { }
        }
        // Заглушка
        try
        {
            var fallback = AssetLoader.Open(new Uri("avares://BikeApp/Assets/picture.png"));
            return new Bitmap(fallback);
        }
        catch { return null; }
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

// Расчёт итоговой цены с учётом скидки
public class PriceWithDiscountConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is Product product && product.Discount > 0)
        {
            decimal discountedPrice = product.Price - (product.Price * product.Discount.Value / 100);
            return $"{discountedPrice:F2}";
        }
        return value is Product p ? p.Price.ToString("F2") : "0";
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

// Зачёркивание старой цены при наличии скидки
public class HasDiscountConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is int discount && discount > 0)
            return TextDecorations.Strikethrough;
        return null;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

// Видимость старой цены (показывается только при наличии скидки)
public class OldPriceVisibilityConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is int discount && discount > 0)
            return true;
        return false;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}