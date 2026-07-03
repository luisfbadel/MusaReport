using Microsoft.UI.Xaml.Data;
using System;

namespace MusaReport.Presentation.Converters
{
    public class ToggleButtonTextConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            return (bool)value ? "Desactivar" : "Activar";
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
            => throw new NotImplementedException();
    }
}