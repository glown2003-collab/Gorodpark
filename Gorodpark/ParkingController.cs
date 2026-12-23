using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Gorodpark
{
    public class ParkingController
    {
        private readonly TariffService tariff = new TariffService();
        private readonly List<ParkingSession> sessions = new List<ParkingSession>();

        public IReadOnlyList<ParkingSession> Sessions => sessions;

        public bool IsValidPlate(string plate)
        {
            if (string.IsNullOrWhiteSpace(plate)) return false;
            plate = plate.Trim().ToUpperInvariant();
            return Regex.IsMatch(plate,
                @"^[АВЕКМНОРСТУХABEKMHOPCTYX]\d{3}[АВЕКМНОРСТУХABEKMHOPCTYX]{2}\d{2,3}$");
        }

        public decimal Calculate(int minutes, bool discount = false)
        {
            return tariff.CalculateWithDiscount(minutes, discount);
        }

        public ParkingSession PayParking(string plate, int minutes, bool discount = false)
        {
            plate = plate.Trim().ToUpperInvariant();
            if (!IsValidPlate(plate))
                throw new ArgumentException("Некорректный госномер");
            if (minutes <= 0)
                throw new ArgumentException("Выберите длительность");

            var session = new ParkingSession
            {
                Plate = plate,
                Minutes = minutes,
                Amount = Calculate(minutes, discount),
                PaidAt = DateTime.Now,
                IsPaid = true
            };

            sessions.Add(session);
            return session;
        }

        public bool RemoveSession(ParkingSession session)
        {
            return sessions.Remove(session);
        }

        public ParkingSession? FindByPlate(string plate)
        {
            plate = plate.Trim().ToUpperInvariant();
            return sessions.LastOrDefault(x => x.Plate == plate);
        }
    }
}