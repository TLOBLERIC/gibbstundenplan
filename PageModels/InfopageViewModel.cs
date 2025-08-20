using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace gibbstundenplan.PageModels
{
    public class InfopageViewModel : INotifyPropertyChanged
    {
        private string _eingabe;
        public string Eingabe
        {
            get => _eingabe;
            set
            {
                _eingabe = value;
                OnPropertyChanged();
            }
        }

        private string _fehlermeldung;
        public string Fehlermeldung
        {
            get => _fehlermeldung;
            set
            {
                _fehlermeldung = value;
                OnPropertyChanged();
            }
        }

        private bool _zeigeFehlermeldung;
        public bool ZeigeFehlermeldung
        {
            get => _zeigeFehlermeldung;
            set
            {
                _zeigeFehlermeldung = value;
                OnPropertyChanged();
            }
        }

        private string _bestaetigung;
        public string Bestaetigung
        {
            get => _bestaetigung;
            set
            {
                _bestaetigung = value;
                OnPropertyChanged();
            }
        }

        private bool _zeigeBestaetigung;
        public bool ZeigeBestaetigung
        {
            get => _zeigeBestaetigung;
            set
            {
                _zeigeBestaetigung = value;
                OnPropertyChanged();
            }
        }

        public ICommand AbsendenCommand => new Command(() =>
        {
            // Validierung
            if (string.IsNullOrWhiteSpace(Eingabe))
            {
                Fehlermeldung = "Bitte gib deinen Namen ein.";
                ZeigeFehlermeldung = true;
                ZeigeBestaetigung = false;
            }
            else
            {
                Fehlermeldung = string.Empty;
                ZeigeFehlermeldung = false;
                Bestaetigung = $"Vielen Dank, {Eingabe}!";
                ZeigeBestaetigung = true;
            }
        });

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
