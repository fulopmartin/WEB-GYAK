using System;
using System.Linq;
using System.Windows;
using vizprog_beadando.Modellek;

namespace vizprog_beadando
{
    public partial class TermekSzerkesztoAblak : Window
    {
        private readonly BeadandoContext _adatbazis = new BeadandoContext();
        private Termekek _szerkesztendoTermek;

        // Alapértelmezett konstruktor (Új termékhez)
        public TermekSzerkesztoAblak()
        {
            InitializeComponent();
            KategoriaValaszto.ItemsSource = _adatbazis.Kategoriak.ToList();
        }

        // Második konstruktor (Szerkesztéshez)
        public TermekSzerkesztoAblak(Termekek termek) : this()
        {
            _szerkesztendoTermek = _adatbazis.Termekek.Find(termek.Id);

            // Mezők feltöltése a meglévő adatokkal
            NevBevitel.Text = _szerkesztendoTermek.Nev;
            ArBevitel.Text = _szerkesztendoTermek.Egysegar.ToString();
            KategoriaValaszto.SelectedItem = _adatbazis.Kategoriak
                .FirstOrDefault(k => k.Id == _szerkesztendoTermek.KategoriaId);
        }

        private void Mentes_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(ArBevitel.Text, out int ar)) return;

            if (_szerkesztendoTermek == null)
            {
                // ÚJ TERMÉK mentése
                var uj = new Termekek
                {
                    Nev = NevBevitel.Text,
                    Egysegar = ar,
                    KategoriaId = ((Kategoriak)KategoriaValaszto.SelectedItem).Id
                };
                _adatbazis.Termekek.Add(uj);
            }
            else
            {
                // MEGLÉVŐ módosítása
                _szerkesztendoTermek.Nev = NevBevitel.Text;
                _szerkesztendoTermek.Egysegar = ar;
                _szerkesztendoTermek.KategoriaId = ((Kategoriak)KategoriaValaszto.SelectedItem).Id;
            }

            _adatbazis.SaveChanges();
            this.DialogResult = true;
        }

        private void Megse_Click(object sender, RoutedEventArgs e) => this.Close();
    }
}