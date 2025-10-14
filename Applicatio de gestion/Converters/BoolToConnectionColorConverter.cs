using System.Globalization;

namespace Applicatio_de_gestion.Converters
{
    public class BoolToConnectionColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool boolValue)
            {
                return boolValue ? Color.FromArgb("#30D158") : Color.FromArgb("#FF453A");
            }
            return Color.FromArgb("#8B92A8");
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
