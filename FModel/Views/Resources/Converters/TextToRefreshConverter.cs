using System;
using System.Globalization;
using System.Windows.Data;

namespace FModel.Views.Resources.Converters;

public class TextToRefreshConverter : IValueConverter
{
    public static readonly TextToRefreshConverter Instance = new();

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is DateTime dt && dt != DateTime.MaxValue)
            return $"下次刷新：{dt:yyyy年M月d日}";

        return "下次刷新：永不";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
