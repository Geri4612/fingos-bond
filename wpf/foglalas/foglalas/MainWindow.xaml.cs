using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace SzallodaFoglalas
{
    public partial class MainWindow : Window
    {
        private readonly ObservableCollection<Foglalas> foglalasok = new ObservableCollection<Foglalas>();
        private readonly List<int> szobak = Enumerable.Range(101, 20).ToList();
        private Foglalas? kivalasztott = null;

        public MainWindow()
        {
            InitializeComponent();

            foglalasok.Add(new Foglalas { SzobaSzam = 101, VendegNeve = "Kovács Anna", Erkezes = new DateTime(2026, 4, 10), Tavozas = new DateTime(2026, 4, 15), Ar = 22500m });
            foglalasok.Add(new Foglalas { SzobaSzam = 105, VendegNeve = "Nagy Péter", Erkezes = new DateTime(2026, 4, 12), Tavozas = new DateTime(2026, 4, 18), Ar = 19800m });
            foglalasok.Add(new Foglalas { SzobaSzam = 112, VendegNeve = "Szabó Éva", Erkezes = new DateTime(2026, 4, 20), Tavozas = new DateTime(2026, 4, 22), Ar = 25000m });

            dgFoglalasok.ItemsSource = foglalasok;
            cbFoglalasok.ItemsSource = foglalasok;

            dpKeresErkezes.SelectedDate = DateTime.Today;
            dpKeresTavozas.SelectedDate = DateTime.Today.AddDays(3);
            dpKihaszKezdo.SelectedDate = DateTime.Today;
            dpKihaszVeg.SelectedDate = DateTime.Today.AddDays(7);
        }

        private bool VanAtfedes(int szobaSzam, DateTime erkezes, DateTime tavozas, Foglalas? kizart = null)
        {
            return foglalasok.Any(b =>
                b != kizart &&
                b.SzobaSzam == szobaSzam &&
                b.Erkezes < tavozas &&
                b.Tavozas > erkezes);
        }

        private void btnUj_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput(out int szoba, out string nev, out DateTime erk, out DateTime tav, out decimal ar)) return;

            if (VanAtfedes(szoba, erk, tav))
            {
                MessageBox.Show("Hiba");
                return;
            }

            foglalasok.Add(new Foglalas
            {
                SzobaSzam = szoba,
                VendegNeve = nev,
                Erkezes = erk,
                Tavozas = tav,
                Ar = ar
            });

            ClearForm();
        }

        private void btnModosit_Click(object sender, RoutedEventArgs e)
        {
            if (kivalasztott == null) return;

            if (!ValidateInput(out int szoba, out string nev, out DateTime erk, out DateTime tav, out decimal ar)) return;

            if (VanAtfedes(szoba, erk, tav, kivalasztott))
            {
                MessageBox.Show("Hiba");
                return;
            }

            kivalasztott.SzobaSzam = szoba;
            kivalasztott.VendegNeve = nev;
            kivalasztott.Erkezes = erk;
            kivalasztott.Tavozas = tav;
            kivalasztott.Ar = ar;

            dgFoglalasok.Items.Refresh();
        }

        private void btnTorol_Click(object sender, RoutedEventArgs e)
        {
            if (dgFoglalasok.SelectedItem is Foglalas f)
                foglalasok.Remove(f);
        }

        private void dgFoglalasok_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgFoglalasok.SelectedItem is Foglalas f)
            {
                kivalasztott = f;
                txtSzobaSzam.Text = f.SzobaSzam.ToString();
                txtVendegNeve.Text = f.VendegNeve;
                dpErkezes.SelectedDate = f.Erkezes;
                dpTavozas.SelectedDate = f.Tavozas;
                txtAr.Text = f.Ar.ToString();
            }
        }

        private bool ValidateInput(out int szoba, out string nev, out DateTime erk, out DateTime tav, out decimal ar)
        {
            szoba = 0; nev = ""; erk = DateTime.MinValue; tav = DateTime.MinValue; ar = 0;

            if (!int.TryParse(txtSzobaSzam.Text, out szoba)) return false;
            if (string.IsNullOrWhiteSpace(txtVendegNeve.Text)) return false;
            if (dpErkezes.SelectedDate == null || dpTavozas.SelectedDate == null) return false;

            erk = dpErkezes.SelectedDate.Value;
            tav = dpTavozas.SelectedDate.Value;

            if (erk >= tav) return false;
            if (!decimal.TryParse(txtAr.Text, out ar)) return false;

            nev = txtVendegNeve.Text;

            return true;
        }

        private void ClearForm()
        {
            txtSzobaSzam.Clear();
            txtVendegNeve.Clear();
            dpErkezes.SelectedDate = null;
            dpTavozas.SelectedDate = null;
            txtAr.Clear();
            dgFoglalasok.SelectedIndex = -1;
        }

        private void btnKeresSzabad_Click(object sender, RoutedEventArgs e)
        {
            if (dpKeresErkezes.SelectedDate == null || dpKeresTavozas.SelectedDate == null) return;

            DateTime erk = dpKeresErkezes.SelectedDate.Value;
            DateTime tav = dpKeresTavozas.SelectedDate.Value;

            var szabad = szobak.Where(s => !VanAtfedes(s, erk, tav)).ToList();

            if (!szabad.Any())
            {
                lbSzabadSzobak.ItemsSource = null;
                lbSzabadSzobak.Items.Clear();
                lbSzabadSzobak.Items.Add("Nincs szabad szoba");
            }
            else
            {
                lbSzabadSzobak.ItemsSource = szabad;
            }
        }

        private void btnSzamla_Click(object sender, RoutedEventArgs e)
        {
            if (cbFoglalasok.SelectedItem is not Foglalas f) return;

            int ejszakak = (f.Tavozas - f.Erkezes).Days;
            decimal osszesen = ejszakak * f.Ar;

            tbSzamla.Text = $"Vendég: {f.VendegNeve}\nÖsszeg: {osszesen} Ft";
        }

        private void btnKihasznaltsag_Click(object sender, RoutedEventArgs e)
        {
            if (dpKihaszKezdo.SelectedDate == null || dpKihaszVeg.SelectedDate == null) return;

            var lista = new List<object>();

            for (DateTime nap = dpKihaszKezdo.SelectedDate.Value; nap <= dpKihaszVeg.SelectedDate.Value; nap = nap.AddDays(1))
            {
                int foglalt = foglalasok.Count(b => b.Erkezes <= nap && b.Tavozas > nap);

                lista.Add(new
                {
                    Nap = nap.ToShortDateString(),
                    Foglalt = foglalt
                });
            }

            dgKihasznaltsag.ItemsSource = lista;
        }
    }
}