using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SzallodaFoglalas
{
    public class Foglalas
    {
        public int SzobaSzam { get; set; }
        public string VendegNeve { get; set; }
        public DateTime Erkezes { get; set; }
        public DateTime Tavozas { get; set; }
        public decimal Ar { get; set; }           // Ft / éjszaka

        public Foglalas(int szobaSzam, string vendegNeve, DateTime erkezes, DateTime tavozas, decimal ar)
        {
            SzobaSzam = szobaSzam;
            VendegNeve = vendegNeve;
            Erkezes = erkezes.Date;
            Tavozas = tavozas.Date;
            Ar = ar;
        }

        public override string ToString()
        {
            int ejszakak = (Tavozas - Erkezes).Days;
            return $"Szoba: {SzobaSzam} | {VendegNeve,-20} | {Erkezes:yyyy.MM.dd} – {Tavozas:yyyy.MM.dd} | {ejszakak} éj | {Ar:N0} Ft/éj";
        }
    }
}
