using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Media;

namespace qwiz 
{   
        public class BoolToBrushConverter : IValueConverter
        {
            public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            {
                bool isCorrect = (bool)value;
                return isCorrect
                    ? new SolidColorBrush(Color.FromRgb(0x39, 0xFF, 0x14))  
                    : new SolidColorBrush(Color.FromRgb(0x00, 0xE5, 0xFF));  
            }

            public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
                => throw new NotImplementedException();
        }
    
}
