using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Tarif.MainWindow;

namespace Tarif
{
    public class BillingCalculator
    {
        public static decimal Calculate(
           int minutes,
           Tariff tariff,
           out int overMinutes)
        {
            if (tariff == null)
                throw new ArgumentNullException(nameof(tariff));

            if (minutes < 0)
                throw new ArgumentException("Количество минут не может быть отрицательным");

            overMinutes = Math.Max(0, minutes - tariff.IncludedMinutes);
            int normalMinutes = minutes - overMinutes;

            decimal total =
                normalMinutes * tariff.PricePerMinute +
                overMinutes * tariff.OverPricePerMinute;

            return total;
        }
    }
}
