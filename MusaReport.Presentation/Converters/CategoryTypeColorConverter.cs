using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI;
using MusaReport.Domain.Enums;
using System;

namespace MusaReport.Presentation.Converters
{
    public class CategoryTypeColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            return (MovementType)value switch
            {
                MovementType.Cost => new SolidColorBrush(Colors.IndianRed),
                MovementType.Expense => new SolidColorBrush(Colors.DarkOrange),
                _ => new SolidColorBrush(Colors.Gray)
            };
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
            => throw new NotImplementedException();
    }
}
