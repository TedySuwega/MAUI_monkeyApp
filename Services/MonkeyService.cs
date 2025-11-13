namespace MonkeyApp.Services;

using System.Net.Http.Json;
using System.Text.Json;
using MonkeyApp.Model;

public class MonkeyService
{
    HttpClient httpClient;

    public MonkeyService()
    {
        httpClient = new HttpClient();
    }

    List<Monkey> monkeysList = new List<Monkey>();

    public async Task<List<Monkey>> GetMonkeys()
    {
        if (monkeysList?.Count > 0)
            return monkeysList;

        var url = "https://montemagno.com/monkeys.json";

        var response = await httpClient.GetAsync(url);

        if (response.IsSuccessStatusCode)
        {
            monkeysList = await response.Content.ReadFromJsonAsync<List<Monkey>>();
        }

        // Use This Code For Read Data Locally From File
        // using var stream = await FileSystem.OpenAppPackageFileAsync("monkeydata.json");
        // using var reader = new StreamReader(stream);
        // var contents = await reader.ReadToEndAsync();
        // monkeysList = JsonSerializer.Deserialize(contents, MonkeyContext.Default.ListMonkey);

        return monkeysList;
    }

    public async Task<List<Monkey>> GetMonkey()
    {
        if (monkeysList?.Count > 0)
            return monkeysList;

        var url = "https://montemagno.com/monkeys.json";

        var response = await httpClient.GetAsync(url);

        if (response.IsSuccessStatusCode)
        {
            monkeysList = await response.Content.ReadFromJsonAsync<List<Monkey>>();
        }

        // Use This Code For Read Data Locally From File
        // using var stream = await FileSystem.OpenAppPackageFileAsync("monkeydata.json");
        // using var reader = new StreamReader(stream);
        // var contents = await reader.ReadToEndAsync();
        // monkeysList = JsonSerializer.Deserialize(contents, MonkeyContext.Default.ListMonkey);

        return monkeysList;
    }
}
