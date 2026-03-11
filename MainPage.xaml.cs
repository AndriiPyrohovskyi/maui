using WeatherMauiApp.ViewModels;

namespace WeatherMauiApp;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        BindingContext = new MainViewModel();
        
        if (BindingContext is MainViewModel viewModel)
        {
            viewModel.LoadWeatherCommand.Execute(null);
        }
    }
}

