using System;
using System.Collections.Generic;
using System.Text;

namespace PlantillaDesktopAppAndroidIOS.Pages
{
    // Convertidor de byte[] a ImageSource para bindings en XAML
    public class ByteArrayToImageSourceConverter : IValueConverter
    {
        // Convierte byte[] a ImageSource
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            // Verificamos que el valor sea un byte[]
            if (value is byte[] bytes && bytes.Length > 0)
            {
                // Usamos FromStream para crear el ImageSource desde los bytes
                return ImageSource.FromStream(() => new MemoryStream(bytes));

            }
            else
            {
                // Si no es un byte[] válido, retornamos null
                return null;

            }

        }
        // No implementado: Convertir ImageSource de vuelta a byte[]
        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
            => throw new NotImplementedException();
    }
}