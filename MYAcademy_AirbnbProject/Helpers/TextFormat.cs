using System.Globalization;

namespace MYAcademy_AirbnbProject.Helpers
{
    public static class TextFormat
    {
        public static string Percent(double value, int decimals = 0) => (value / 100).ToString("P" + decimals, CultureInfo.CurrentCulture);

        public static string Percent(double? value) => value == null ? "" : Percent(value.Value);
    }
}
