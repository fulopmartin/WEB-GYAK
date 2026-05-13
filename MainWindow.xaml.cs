using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using vizprog_beadando.Modellek;

namespace vizprog_beadando
{
    public partial class MainWindow : Window
    {
        private readonly BeadandoContext _adatbazis = new BeadandoContext();

        public MainWindow()
        {
            InitializeComponent();
            AdatokBetoltese();
        }

        //Ez a metódus felelős az adatok frissítéséért és megjelenítéséért a főablak táblázatában
        private void AdatokBetoltese()
        {
            using (var frissAdatbazis = new BeadandoContext())
            {
                var termekLista = frissAdatbazis.Termekek
                    .Include(t => t.RaktarKeszlet)
                    .ToList();

                TermekekTabla.ItemsSource = termekLista;
            }
        }

        private void UjTermek_Click(object sender, RoutedEventArgs e)
        {
            var szerkesztoAblak = new TermekSzerkesztoAblak();
            szerkesztoAblak.Owner = this;
            if (szerkesztoAblak.ShowDialog() == true)
            {
                AdatokBetoltese();
            }
        }

        private void TermekKereses(object sender, TextChangedEventArgs e)
        {
            string keresettSzoveg = KeresoMezo.Text.ToLower();

            var szurtLista = _adatbazis.Termekek
                .Include(t => t.RaktarKeszlet)
                .Where(t => t.Nev.ToLower().Contains(keresettSzoveg))
                .ToList();

            TermekekTabla.ItemsSource = szurtLista;
        }

        private void Torles_Click(object sender, RoutedEventArgs e)
        {
            if (TermekekTabla.SelectedItem is Termekek kijeloltTermek)
            {
                var valasz = MessageBox.Show($"Biztosan törlöd a(z) {kijeloltTermek.Nev} terméket?",
                                             "Törlés megerősítése",
                                             MessageBoxButton.YesNo,
                                             MessageBoxImage.Warning);

                if (valasz == MessageBoxResult.Yes)
                {
                    _adatbazis.Termekek.Remove(kijeloltTermek);
                    _adatbazis.SaveChanges();
                    AdatokBetoltese();
                }
            }
            else
            {
                MessageBox.Show("Kérlek, válassz ki egy terméket a listából a törléshez!");
            }
        }

        private void Kilepes_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void Szerkesztes_Click(object sender, RoutedEventArgs e)
        {
            if (TermekekTabla.SelectedItem is Termekek kijelolt)
            {
                var szerkeszto = new TermekSzerkesztoAblak(kijelolt);
                szerkeszto.Owner = this;

                if (szerkeszto.ShowDialog() == true)
                {
                    AdatokBetoltese();
                    TermekekTabla.Items.Refresh();
                }
            }
        }


    }
}