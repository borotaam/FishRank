using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FishRank.Data;
using FishRank.Models;
using System.Collections.ObjectModel;
using System.Windows;
using System.ComponentModel;

namespace FishRank.ViewModels
{
    public class MainViewModel : ObservableObject
    {
        // Kolekcija koja automatski osvežava tabelu (DataGrid) na ekranu
        public ObservableCollection<Takmicar> Takmicari { get; } = new();

        private List<Takmicar> _sviTakmicariTakmicenja = new();

        // Trenutno aktivno takmičenje
        private Takmicenje? _aktivnoTakmicenje;
        public Takmicenje? AktivnoTakmicenje
        {
            get => _aktivnoTakmicenje;
            set => SetProperty(ref _aktivnoTakmicenje, value);
        }

        // Polja za unos i izmenu podataka o takmičenju
        private string _nazivTakmicenja = string.Empty;
        public string NazivTakmicenja
        {
            get => _nazivTakmicenja;
            set => SetProperty(ref _nazivTakmicenja, value);
        }

        private DateTime _datumTakmicenja = DateTime.Today;
        public DateTime DatumTakmicenja
        {
            get => _datumTakmicenja;
            set => SetProperty(ref _datumTakmicenja, value);
        }

        private string _lokacijaTakmicenja = string.Empty;
        public string LokacijaTakmicenja
        {
            get => _lokacijaTakmicenja;
            set => SetProperty(ref _lokacijaTakmicenja, value);
        }

        private string _disciplinaTakmicenja = string.Empty;
        public string DisciplinaTakmicenja
        {
            get => _disciplinaTakmicenja;
            set => SetProperty(ref _disciplinaTakmicenja, value);
        }

        // Polja za unos i izmenu takmičara
        private string _ime = string.Empty;
        public string Ime
        {
            get => _ime;
            set => SetProperty(ref _ime, value);
        }

        private string _prezime = string.Empty;
        public string Prezime
        {
            get => _prezime;
            set => SetProperty(ref _prezime, value);
        }

        private string _tezinaUlovaUnos = string.Empty;
        public string TezinaUlovaUnos
        {
            get => _tezinaUlovaUnos;
            set => SetProperty(ref _tezinaUlovaUnos, value);
        }

        // Polje za pretragu takmičara po imenu i prezimenu
        private string _tekstPretrage = string.Empty;
        public string TekstPretrage
        {
            get => _tekstPretrage;
            set
            {
                if (SetProperty(ref _tekstPretrage, value))
                {
                    PrimeniPretraguIOsveziListu();
                }
            }
        }

        // Izabrani red u tabeli takmičara
        private Takmicar? _izabraniTakmicar;
        public Takmicar? IzabraniTakmicar
        {
            get => _izabraniTakmicar;
            set
            {
                if (SetProperty(ref _izabraniTakmicar, value) && value != null)
                {
                    Ime = value.Ime;
                    Prezime = value.Prezime;
                    TezinaUlovaUnos = value.TezinaUlovaGrami.ToString();
                }
            }
        }

        // Komande za dugmad u korisničkom interfejsu (CommunityToolkit.Mvvm)
        public IRelayCommand SacuvajTakmicenjeCommand { get; }
        public IRelayCommand NovoTakmicenjeCommand { get; }
        public IRelayCommand DodajTakmicaraCommand { get; }
        public IRelayCommand IzmeniTakmicaraCommand { get; }
        public IRelayCommand ObrisiTakmicaraCommand { get; }
        public IRelayCommand ObrisiUlovCommand { get; }
        public IRelayCommand OcistiFormuCommand { get; }

        public MainViewModel()
        {
            SacuvajTakmicenjeCommand = new RelayCommand(SacuvajTakmicenje);
            NovoTakmicenjeCommand = new RelayCommand(NovoTakmicenje);
            DodajTakmicaraCommand = new RelayCommand(DodajTakmicara);
            IzmeniTakmicaraCommand = new RelayCommand(IzmeniTakmicara);
            ObrisiTakmicaraCommand = new RelayCommand(ObrisiTakmicara);
            ObrisiUlovCommand = new RelayCommand(ObrisiUlov);
            OcistiFormuCommand = new RelayCommand(OcistiFormuTakmicara);

            // Sprečava XAML Designer u Visual Studiju da pristupa bazi tokom dizajna
            if (!DesignerProperties.GetIsInDesignMode(new DependencyObject()))
            {
                UcitajPoslednjeTakmicenje();
            }
        }

        private void UcitajPoslednjeTakmicenje()
        {
            using var db = new AppDbContext();
            var poslednje = db.Takmicenja
                .OrderByDescending(t => t.Id)
                .FirstOrDefault();

            if (poslednje != null)
            {
                AktivnoTakmicenje = poslednje;
                NazivTakmicenja = poslednje.Naziv;
                DatumTakmicenja = poslednje.Datum;
                LokacijaTakmicenja = poslednje.Lokacija;
                DisciplinaTakmicenja = poslednje.Disciplina;
                UcitajIOsveziRangListu();
            }
        }

        private void SacuvajTakmicenje()
        {
            if (string.IsNullOrWhiteSpace(NazivTakmicenja) ||
                string.IsNullOrWhiteSpace(LokacijaTakmicenja) ||
                string.IsNullOrWhiteSpace(DisciplinaTakmicenja))
            {
                MessageBox.Show("Unesite naziv, lokaciju i disciplinu takmičenja.", "Provera unosa", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using var db = new AppDbContext();

            if (AktivnoTakmicenje == null)
            {
                var novo = new Takmicenje
                {
                    Naziv = NazivTakmicenja.Trim(),
                    Datum = DatumTakmicenja,
                    Lokacija = LokacijaTakmicenja.Trim(),
                    Disciplina = DisciplinaTakmicenja.Trim()
                };

                db.Takmicenja.Add(novo);
                db.SaveChanges();
                AktivnoTakmicenje = novo;
                MessageBox.Show("Takmičenje je uspešno kreirano.", "FishRank", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                var izBaze = db.Takmicenja.Find(AktivnoTakmicenje.Id);
                if (izBaze != null)
                {
                    izBaze.Naziv = NazivTakmicenja.Trim();
                    izBaze.Datum = DatumTakmicenja;
                    izBaze.Lokacija = LokacijaTakmicenja.Trim();
                    izBaze.Disciplina = DisciplinaTakmicenja.Trim();
                    db.SaveChanges();
                    AktivnoTakmicenje = izBaze;
                    MessageBox.Show("Podaci o takmičenju su ažurirani.", "FishRank", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        private void NovoTakmicenje()
        {
            AktivnoTakmicenje = null;
            NazivTakmicenja = string.Empty;
            DatumTakmicenja = DateTime.Today;
            LokacijaTakmicenja = string.Empty;
            DisciplinaTakmicenja = string.Empty;
            TekstPretrage = string.Empty;

            _sviTakmicariTakmicenja.Clear();
            Takmicari.Clear();
            OcistiFormuTakmicara();
        }

        private void DodajTakmicara()
        {
            if (AktivnoTakmicenje == null)
            {
                MessageBox.Show("Prvo kreirajte i sačuvajte takmičenje pre dodavanja takmičara.", "Upozorenje", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!ValidirajUnosTakmicara(out int tezina))
                return;

            using var db = new AppDbContext();
            var novi = new Takmicar
            {
                Ime = Ime.Trim(),
                Prezime = Prezime.Trim(),
                TezinaUlovaGrami = tezina,
                TakmicenjeId = AktivnoTakmicenje.Id
            };

            db.Takmicari.Add(novi);
            db.SaveChanges();

            OcistiFormuTakmicara();
            UcitajIOsveziRangListu();
        }

        private void IzmeniTakmicara()
        {
            if (IzabraniTakmicar == null)
            {
                MessageBox.Show("Izaberite takmičara iz tabele kog želite da izmenite.", "Upozorenje", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!ValidirajUnosTakmicara(out int tezina))
                return;

            using var db = new AppDbContext();
            var izBaze = db.Takmicari.Find(IzabraniTakmicar.Id);
            if (izBaze != null)
            {
                izBaze.Ime = Ime.Trim();
                izBaze.Prezime = Prezime.Trim();
                izBaze.TezinaUlovaGrami = tezina;
                db.SaveChanges();
            }

            OcistiFormuTakmicara();
            UcitajIOsveziRangListu();
        }

        private void ObrisiTakmicara()
        {
            if (IzabraniTakmicar == null)
            {
                MessageBox.Show("Izaberite takmičara iz tabele kog želite da obrišete.", "Upozorenje", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var potvrda = MessageBox.Show(
                $"Da li ste sigurni da želite da obrišete takmičara {IzabraniTakmicar.PunoIme}?",
                "Potvrda brisanja",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (potvrda != MessageBoxResult.Yes)
                return;

            using var db = new AppDbContext();
            var izBaze = db.Takmicari.Find(IzabraniTakmicar.Id);
            if (izBaze != null)
            {
                db.Takmicari.Remove(izBaze);
                db.SaveChanges();
            }

            OcistiFormuTakmicara();
            UcitajIOsveziRangListu();
        }

        private void ObrisiUlov()
        {
            if (IzabraniTakmicar == null)
            {
                MessageBox.Show("Izaberite takmičara kome želite da obrišete težinu ulova.", "Upozorenje", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using var db = new AppDbContext();
            var izBaze = db.Takmicari.Find(IzabraniTakmicar.Id);
            if (izBaze != null)
            {
                izBaze.TezinaUlovaGrami = 0;
                db.SaveChanges();
            }

            OcistiFormuTakmicara();
            UcitajIOsveziRangListu();
        }

        private void OcistiFormuTakmicara()
        {
            IzabraniTakmicar = null;
            Ime = string.Empty;
            Prezime = string.Empty;
            TezinaUlovaUnos = string.Empty;
        }

        private bool ValidirajUnosTakmicara(out int tezina)
        {
            tezina = 0;

            if (string.IsNullOrWhiteSpace(Ime) || string.IsNullOrWhiteSpace(Prezime))
            {
                MessageBox.Show("Ime i prezime takmičara su obavezna polja.", "Provera unosa", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            // Ako je polje za težinu prazno, podrazumeva se 0 grama
            if (string.IsNullOrWhiteSpace(TezinaUlovaUnos))
            {
                tezina = 0;
                return true;
            }

            if (!int.TryParse(TezinaUlovaUnos.Trim(), out tezina) || tezina < 0)
            {
                MessageBox.Show("Težina ulova mora biti ceo nenegativan broj u gramima.", "Provera unosa", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }

        private void UcitajIOsveziRangListu()
        {
            if (AktivnoTakmicenje == null)
            {
                _sviTakmicariTakmicenja.Clear();
                Takmicari.Clear();
                return;
            }

            using var db = new AppDbContext();

            // LINQ: filtriranje takmičara za aktivno takmičenje i sortiranje opadajuće po težini ulova
            var sortirani = db.Takmicari
                .Where(t => t.TakmicenjeId == AktivnoTakmicenje.Id)
                .OrderByDescending(t => t.TezinaUlovaGrami)
                .ThenBy(t => t.Prezime)
                .ThenBy(t => t.Ime)
                .ToList();

            // Dodela plasmana (1, 2, 3...) na nivou celog takmičenja
            for (int i = 0; i < sortirani.Count; i++)
            {
                sortirani[i].Plasman = i + 1;
            }

            _sviTakmicariTakmicenja = sortirani;
            PrimeniPretraguIOsveziListu();
        }

        private void PrimeniPretraguIOsveziListu()
        {
            Takmicari.Clear();

            IEnumerable<Takmicar> rezultat = _sviTakmicariTakmicenja;

            // LINQ pretraga po imenu i prezimenu bez obzira na velika/mala slova
            if (!string.IsNullOrWhiteSpace(TekstPretrage))
            {
                string pojam = TekstPretrage.Trim();
                rezultat = rezultat.Where(t =>
                    t.Ime.Contains(pojam, StringComparison.OrdinalIgnoreCase) ||
                    t.Prezime.Contains(pojam, StringComparison.OrdinalIgnoreCase) ||
                    t.PunoIme.Contains(pojam, StringComparison.OrdinalIgnoreCase));
            }

            foreach (var takmicar in rezultat)
            {
                Takmicari.Add(takmicar);
            }
        }
    }
}