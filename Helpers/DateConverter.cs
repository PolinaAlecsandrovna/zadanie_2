using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace ProdLogMinimal;

public class DateConverter : IValueConverter
{
    private static readonly string[] DateFormats =
    {
        "dd.MM.yyyy", "d.M.yyyy", "dd.MM.yy", "d.M.yy",
        "dd/MM/yyyy", "d/M/yyyy", "MM/dd/yyyy", "M/d/yyyy",
        "yyyy-MM-dd"
    };

    private static readonly string[] TimeFormats =
    {
        "dd.MM.yyyy HH:mm", "d.M.yyyy H:mm", "dd.MM.yyyy H:mm",
        "dd.MM.yyyy HH:mm:ss", "yyyy-MM-dd HH:mm"
    };

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is DateTime date
            ? date.ToString(IsTime(parameter) ? "dd.MM.yyyy HH:mm" : "dd.MM.yyyy")
            : string.Empty;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var text = (value as string)?.Trim();
        if (string.IsNullOrEmpty(text))
            return targetType == typeof(DateTime?) ? null! : DependencyProperty.UnsetValue;

        var formats = IsTime(parameter) ? TimeFormats.Concat(DateFormats) : DateFormats;
        foreach (var format in formats)
        {
            if (DateTime.TryParseExact(text, format, CultureInfo.InvariantCulture,
                    DateTimeStyles.AllowWhiteSpaces, out var date))
                return DateTime.SpecifyKind(date, DateTimeKind.Local);
        }

        return DependencyProperty.UnsetValue;
    }

    private static bool IsTime(object parameter) => parameter as string == "time";
}
