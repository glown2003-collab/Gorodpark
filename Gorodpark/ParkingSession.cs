using System;

namespace Gorodpark
{
    public class ParkingSession
    {
        public string Plate { get; set; } = string.Empty;
        public int Minutes { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaidAt { get; set; }
        public bool IsPaid { get; set; }

        public override string ToString()
        {
            return $"{Plate} | {Minutes} мин | {Amount:0.00} ₽ | {(IsPaid ? "оплачено" : "не оплачено")}";
        }
    }
}