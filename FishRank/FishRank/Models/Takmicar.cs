using CommunityToolkit.Mvvm.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace FishRank.Models
{
    public class Takmicar : ObservableObject
    {
        public int Id { get; set; }

        private string _ime = string.Empty;
        public string Ime
        {
            get => _ime;
            set
            {
                if (SetProperty(ref _ime, value))
                {
                    OnPropertyChanged(nameof(PunoIme));
                }
            }
        }

        private string _prezime = string.Empty;
        public string Prezime
        {
            get => _prezime;
            set
            {
                if (SetProperty(ref _prezime, value))
                {
                    OnPropertyChanged(nameof(PunoIme));
                }
            }
        }

        private int _tezinaUlovaGrami;
        public int TezinaUlovaGrami
        {
            get => _tezinaUlovaGrami;
            set
            {
                if (SetProperty(ref _tezinaUlovaGrami, value))
                {
                    OnPropertyChanged(nameof(Poeni));
                }
            }
        }

        // Strani ključ ka tabeli Takmicenja
        public int TakmicenjeId { get; set; }
        public Takmicenje? Takmicenje { get; set; }

        // Izvedena svojstva (ne prave kolone u bazi, već se računaju u aplikaciji)
        [NotMapped]
        public int Poeni => TezinaUlovaGrami;

        [NotMapped]
        public string PunoIme => $"{Ime} {Prezime}".Trim();

        private int _plasman;
        [NotMapped]
        public int Plasman
        {
            get => _plasman;
            set => SetProperty(ref _plasman, value);
        }
    }
}