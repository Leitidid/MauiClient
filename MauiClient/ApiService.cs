using MauiClient;
using Newtonsoft.Json;
using System.Text;

public class ApiService
{
    private readonly string _baseUrl = "http://192.168.31.96:5000";
    private readonly HttpClient _client = new();

    // Урожайность
    public async Task<List<УрожайностьКультур>> GetУрожайностьAsync()
    {
        var response = await _client.GetStringAsync($"{_baseUrl}/api/УрожайностьКультур");
        return JsonConvert.DeserializeObject<List<УрожайностьКультур>>(response);
    }

    public async Task CreateУрожайностьAsync(УрожайностьКультур item)
    {
        var json = JsonConvert.SerializeObject(item);
        System.Diagnostics.Debug.WriteLine("Отправляю: " + json); // ← смотри в Output!
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        await _client.PostAsync($"{_baseUrl}/api/УрожайностьКультур", content);
    }

    // PUT
    public async Task UpdateУрожайностьAsync(int район, int культура, int год, УрожайностьКультур item)
    {
        var json = JsonConvert.SerializeObject(item);
        System.Diagnostics.Debug.WriteLine($"PUT: {json} -> /{район}/{культура}/{год}");
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        await _client.PutAsync($"{_baseUrl}/api/УрожайностьКультур/{район}/{культура}/{год}", content);
    }
    // DELETE
    public async Task DeleteУрожайностьAsync(int район, int культура, int год)
    {
        await _client.DeleteAsync($"{_baseUrl}/api/УрожайностьКультур/{район}/{культура}/{год}");
    }
    
    // Справочники
    public async Task<List<Культуры>> GetКультурыAsync() =>
        JsonConvert.DeserializeObject<List<Культуры>>(
            await _client.GetStringAsync($"{_baseUrl}/api/Культуры"));

    public async Task<List<Районы>> GetРайоныAsync() =>
        JsonConvert.DeserializeObject<List<Районы>>(
            await _client.GetStringAsync($"{_baseUrl}/api/Районы"));
}