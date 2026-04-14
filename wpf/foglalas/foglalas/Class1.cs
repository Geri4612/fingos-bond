using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SzallodaFoglalas
{
    public class Foglalas : INotifyPropertyChanged
    {
        private int _szobaSzam;
        private string _vendegNeve = string.Empty;
        private DateTime _erkezes;
        private DateTime _tavozas;
        private decimal _ar;

        public int SzobaSzam
        {
            get => _szobaSzam;
            set { _szobaSzam = value; OnPropertyChanged(); }
        }

        public string VendegNeve
        {
            get => _vendegNeve;
            set { _vendegNeve = value; OnPropertyChanged(); }
        }

        public DateTime Erkezes
        {
            get => _erkezes;
            set { _erkezes = value; OnPropertyChanged(); }
        }

        public DateTime Tavozas
        {
            get => _tavozas;
            set { _tavozas = value; OnPropertyChanged(); }
        }

        public decimal Ar // Éjszakánkénti ár (Ft)
        {
            get => _ar;
            set { _ar = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public override string ToString()
        {
            return $"{SzobaSzam} - {VendegNeve} ({Erkezes:yyyy.MM.dd} – {Tavozas:yyyy.MM.dd})";
        }
    }
}