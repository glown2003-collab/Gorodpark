using System;

namespace Gorodpark
{
    public class TariffService
    {
        public decimal PricePerHour { get; set; } = 100m;

        public decimal Calculate(int minutes)
        {
            if (minutes <= 0) return 0m;
            return Math.Ceiling(minutes / 60m) * PricePerHour;
        }

        public decimal CalculateWithDiscount(int minutes, bool discount)
        {
            var sum = Calculate(minutes);
            return discount ? Math.Round(sum * 0.5m, 2) : sum;
        }
    }
}