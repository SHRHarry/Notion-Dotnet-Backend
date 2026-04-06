using System.Net.Http.Headers;
using System.Text.Json;
using MySimpleBackend.Models;
using System.Text.RegularExpressions;

namespace MySimpleBackend.Services;

public class NotionService : INotionService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _config;

    public NotionService(HttpClient httpClient, IConfiguration config) 
    {
        _httpClient = httpClient;
        _config = config;

        _httpClient.BaseAddress = new Uri("https://api.notion.com/v1/");
        _httpClient.DefaultRequestHeaders.Clear();
        _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_config["Notion:Token"]}");
        _httpClient.DefaultRequestHeaders.Add("Notion-Version", "2022-06-28");
    }

    public async Task<List<NotionTask>> ReadDbAsync() 
    {
        var dbId = _config["Notion:DatabaseID"];
        var response = await _httpClient.PostAsync($"databases/{dbId}/query", null);

        if (!response.IsSuccessStatusCode) 
        {
            return new List<NotionTask>();
        }

        var jsonString = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(jsonString);

        var tasks = new List<NotionTask>();
        foreach (var result in doc.RootElement.GetProperty("results").EnumerateArray()) 
        {
            var properties = result.GetProperty("properties");
            var name = properties.GetProperty("項目名稱")
                                 .GetProperty("title")[0]
                                 .GetProperty("plain_text")
                                 .GetString();
            var currentTask = new NotionTask { Name = name ?? "Unknown" };
            foreach (var property in properties.EnumerateObject()) 
            {
                var propertyName = property.Name;
                var info = ExtractDateAndPerson(propertyName);

                if (info.Month != 0)
                {
                    bool isChecked = property.Value.GetProperty("checkbox")
                                                   .GetBoolean();
                    currentTask.Checkboxes[propertyName] = isChecked;
                }
            }

            tasks.Add(currentTask);
        }
        return tasks;
    }

    private (int Month, int Day, string Person) ExtractDateAndPerson(string key) 
    {
        var match = Regex.Match(key, @"(\d+)/(\d+)\((.+)\)");
        if (match.Success) 
        {
            return (
                int.Parse(match.Groups[1].Value),
                int.Parse(match.Groups[2].Value),
                match.Groups[3].Value
                );
        }
        return (0, 0, "Unknown");
    }
}