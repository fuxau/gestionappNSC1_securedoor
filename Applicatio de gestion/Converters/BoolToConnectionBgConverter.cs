using System.Globalization;

namespace Applicatio_de_gestion.Converters
{
    public class BoolToConnectionBgConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool boolValue)
            {
                return boolValue ? Color.FromArgb("#30D15820") : Color.FromArgb("#FF453A20");
            }
            return Color.FromArgb("#8B92A820");
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
