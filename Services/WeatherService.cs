using System.Net.Http.Json;
using WeatherMauiApp.Models;

namespace WeatherMauiApp.Services;

public class WeatherService
{
    private readonly HttpClient _httpClient;
    private const string BaseUrl = "http://localhost:3000/api/weather";

    public WeatherService()
    {
        _httpClient = new HttpClient();
    }

    public async Task<List<WeatherData>> GetAllWeatherAsync()
    {
        try
        {
            var data = await _httpClient.GetFromJsonAsync<List<WeatherData>>(BaseUrl);
            return data ?? new List<WeatherData>();
        }
        catch
        {
            return new List<WeatherData>();
        }
    }

    public async Task<List<WeatherData>> GetCurrentWeatherAsync()
    {
        try
        {
            var data = await _httpClient.GetFromJsonAsync<List<WeatherData>>($"{BaseUrl}/current");
            return data ?? new List<WeatherData>();
        }
        catch
        {
            return new List<WeatherData>();
        }
    }

    public async Task<List<WeatherData>> GetForecastAsync()
    {
        try
        {
            var data = await _httpClient.GetFromJsonAsync<List<WeatherData>>($"{BaseUrl}/forecast");
            return data ?? new List<WeatherData>();
        }
        catch
        {
            return new List<WeatherData>();
        }
    }
}
