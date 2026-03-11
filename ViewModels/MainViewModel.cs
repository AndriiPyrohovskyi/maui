using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using WeatherMauiApp.Models;
using WeatherMauiApp.Services;

namespace WeatherMauiApp.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private readonly WeatherService _weatherService;
    private bool _isLoading;
    private string _selectedFilter = "Всі";

    public ObservableCollection<WeatherData> WeatherItems { get; set; }
    public ICommand LoadWeatherCommand { get; }
    public ICommand FilterCommand { get; }

    public bool IsLoading
    {
        get => _isLoading;
        set
        {
            _isLoading = value;
            OnPropertyChanged();
        }
    }

    public string SelectedFilter
    {
        get => _selectedFilter;
        set
        {
            _selectedFilter = value;
            OnPropertyChanged();
        }
    }

    public MainViewModel()
    {
        _weatherService = new WeatherService();
        WeatherItems = new ObservableCollection<WeatherData>();
        LoadWeatherCommand = new Command(async () => await LoadWeatherAsync());
        FilterCommand = new Command<string>(async (filter) => await FilterWeatherAsync(filter));
    }

    private async Task LoadWeatherAsync()
    {
        IsLoading = true;
        var data = await _weatherService.GetAllWeatherAsync();
        WeatherItems.Clear();
        foreach (var item in data)
        {
            WeatherItems.Add(item);
        }
        IsLoading = false;
    }

    private async Task FilterWeatherAsync(string filter)
    {
        SelectedFilter = filter;
        IsLoading = true;
        
        List<WeatherData> data = filter switch
        {
            "Поточна" => await _weatherService.GetCurrentWeatherAsync(),
            "Прогноз" => await _weatherService.GetForecastAsync(),
            _ => await _weatherService.GetAllWeatherAsync()
        };

        WeatherItems.Clear();
        foreach (var item in data)
        {
            WeatherItems.Add(item);
        }
        IsLoading = false;
    }

    public event PropertyChangedEventHandler PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
