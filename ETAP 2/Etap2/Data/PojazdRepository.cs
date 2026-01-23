using System;
using System.Collections.Generic;
using System.Linq;
using Etap2.Models;

namespace Etap2.Data
{
    public static class PojazdRepository
    {
        public static List<Pojazd> PobierzWszystkie()
        {
            return new List<Pojazd>
            {
                new Pojazd { NrRejestracyjny="KR1234A", Marka="Toyota", Wlasciciel="Jan Kowalski", DataPrzegladu=DateTime.Today.AddDays(5) },
                new Pojazd { NrRejestracyjny="KR5678B", Marka="BMW", Wlasciciel="Anna Nowak", DataPrzegladu=DateTime.Today.AddDays(15) },
                new Pojazd { NrRejestracyjny="WA9999C", Marka="Audi", Wlasciciel="Piotr Lis", DataPrzegladu=DateTime.Today.AddMonths(1) }
            };
        }

        public static List<Pojazd> DoPrzegladuWTymMiesiacu()
        {
            var today = DateTime.Today;
            var start = new DateTime(today.Year, today.Month, 1);
            var end = start.AddMonths(1);

            return PobierzWszystkie()
                .Where(p => p.DataPrzegladu >= start && p.DataPrzegladu < end)
                .OrderBy(p => p.DataPrzegladu)
                .ToList();
        }
    }
}
