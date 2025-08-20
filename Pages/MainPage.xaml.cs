using gibbstundenplan.Models;
using gibbstundenplan.PageModels;

namespace gibbstundenplan.Pages
{
    public partial class MainPage : ContentPage
    {
        public MainPage(MainPageModel model)
        {
            InitializeComponent();
            BindingContext = model;
        }
    }
}