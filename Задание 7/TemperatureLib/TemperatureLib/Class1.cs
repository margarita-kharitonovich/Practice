using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TemperatureLib
{
    [Serializable]
    public class TemperatureConverter
    {
        [Obsolete("Используйте метод ConvertToFahrenheit")]
        public double ToFahrenheit(double celsius)
        {
            return (celsius * 9 / 5) + 32;
        }

        public double ConvertToFahrenheit(double celsius)
        {
            return (celsius * 9 / 5) + 32;
        }
    }
}