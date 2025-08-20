using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;

namespace gibbstundenplan.Pages
{
    public partial class PruefungenPage : ContentPage
    {
        public PruefungenPage()
        {
            InitializeComponent();
            BindingContext = new PruefungenViewModel();
        }
    }
}