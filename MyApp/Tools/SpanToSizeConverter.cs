using System.Globalization;

namespace MyApp.Tools;

public class SpanToSizeConverter : IValueConverter {
	private const double TileUnit = 100;
	private const double Gap = 6;

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture) {
		int span = (int)(value ?? 1);
		return TileUnit * span + Gap * (span - 1);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
		=> throw new NotImplementedException();
}