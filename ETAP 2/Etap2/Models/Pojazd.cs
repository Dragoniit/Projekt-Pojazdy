using System;

namespace Etap2.Models
{
    public class Pojazd
    {
        public string NrRejestracyjny { get; set; }
        public string Marka { get; set; }
        public string Wlasciciel { get; set; }
        public DateTime DataPrzegladu { get; set; }
    }
}
