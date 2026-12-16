using CommunityToolkit.Mvvm.ComponentModel;

namespace FishRank.Models
{
    public class Takmicenje : ObservableObject
    {
        public int Id { get; set; }

        private string _naziv = string.Empty;
        public string Naziv
        {
            get => _naziv;
            set => SetProperty(ref _naziv, value);
        }

        private DateTime _datum = DateTime.Today;
        public DateTime Datum
        {
            get => _datum;
            set => SetProperty(ref _datum, value);
        }

        private string _lokacija = string.Empty;
        public string Lokacija
        {
            get => _lokacija;
            set => SetProperty(ref _lokacija, value);
        }

        private string _disciplina = string.Empty;
        public string Disciplina
        {
            get => _disciplina;
            set => SetProperty(ref _disciplina, value);
        }

        // Veza 1-na-više: jedno takmičenje ima više takmičara
        public ICollection<Takmicar> Takmicari { get; set; } = new List<Takmicar>();
    }
}