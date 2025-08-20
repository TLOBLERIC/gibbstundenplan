using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace gibbstundenplan.PageModels
{

    public class PruefungenViewModel : BindableObject
    {
        public ObservableCollection<Pruefung> Pruefungen { get; set; } = new();

        private string _neuerTitel;
        public string NeuerTitel
        {
            get => _neuerTitel;
            set
            {
                _neuerTitel = value;
                OnPropertyChanged();
            }
        }

        private string _neuesFach;
        public string NeuesFach
        {
            get => _neuesFach;
            set
            {
                _neuesFach = value;
                OnPropertyChanged();
            }
        }

        private DateTime _neuesDatum = DateTime.Today;
        public DateTime NeuesDatum
        {
            get => _neuesDatum;
            set
            {
                _neuesDatum = value;
                OnPropertyChanged();
            }
        }

        public ICommand HinzufuegenPruefungCommand => new Command(() =>
        {
            if (!string.IsNullOrWhiteSpace(NeuerTitel) && !string.IsNullOrWhiteSpace(NeuesFach))
            {
                Pruefungen.Add(new Pruefung
                {
                    Titel = NeuerTitel,
                    Fach = NeuesFach,
                    Datum = NeuesDatum.ToString("dd.MM.yyyy")
                });

                // Felder zurücksetzen
                NeuerTitel = string.Empty;
                NeuesFach = string.Empty;
                NeuesDatum = DateTime.Today;
            }
        });
    }

    public class Pruefung
    {
        public string Titel { get; set; }
        public string Fach { get; set; }
        public string Datum { get; set; }
    }
}
