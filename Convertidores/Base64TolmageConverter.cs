using System.Globalization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace GestionEmpleadosApp.Convertidores
{
    public class Base64ToImageConverter : IValueConverter
    {
        // Convierte la cadena Base64 (el valor) a un ImageSource (el objetivo)
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null || !(value is string base64String) || string.IsNullOrEmpty(base64String))
            {
#pragma warning disable CS8603 // Possible null reference return.
                return null; // Retorna nulo si no hay cadena o está vacía
#pragma warning restore CS8603 // Possible null reference return.
            }

            try
            {
                // Convierte la cadena Base64 a un array de bytes
                byte[] imageBytes = System.Convert.FromBase64String(base64String);

                // Crea un ImageSource a partir del array de bytes
                return ImageSource.FromStream(() => new MemoryStream(imageBytes));
            }
            catch
            {
                // En caso de error de conversión (cadena inválida), retorna nulo.
#pragma warning disable CS8603 // Possible null reference return.
                return null;
#pragma warning restore CS8603 // Possible null reference return.
            }
        }

        // No necesitamos la conversión inversa para este caso de uso
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}

namespace GestionEmpleadosApp
{
    public class IValueConverter
    {
    }

    public class ImageSource
    {
        internal static object FromStream(Func<MemoryStream> value)
        {
            throw new NotImplementedException();
        }
    }
}