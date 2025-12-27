using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

public class TfvcClient
{
    private readonly HttpClient _httpClient;
    private readonly string _baseUrl;

    public TfvcClient(string organization, string project, string pat)
    {
        _baseUrl = $"https://dev.azure.com/{organization}/{project}/_apis/tfvc/";

        var authToken = Convert.ToBase64String(
            Encoding.ASCII.GetBytes($":{pat}")
        );

        _httpClient = new HttpClient();
        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Basic", authToken);
    }

    public async Task<string> GetAsync(string endpoint)
    {
        var response = await _httpClient.GetAsync(_baseUrl + endpoint);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync();
    }
}
