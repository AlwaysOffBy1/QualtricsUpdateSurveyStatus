using System.Configuration;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

static async Task<string> UpdateSurvey(string apiToken, string surveyId, string dataCenter, bool isActive)
{

    if (string.IsNullOrEmpty(apiToken) || string.IsNullOrEmpty(surveyId) || string.IsNullOrEmpty(dataCenter))
    {
        return "Please provide an API key, survey ID, and data center in the app.config file.";
    }

    string baseUrl = $"https://{dataCenter}.qualtrics.com/API/v3/surveys/{surveyId}";
    var client = new HttpClient();
    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    client.DefaultRequestHeaders.Add("x-api-token", apiToken);

    var data = new
    {
        isActive = isActive,
    };

    var json = JsonSerializer.Serialize(data);
    var content = new StringContent(json, Encoding.UTF8, "application/json");

    try
    {
        var response = await client.PutAsync(baseUrl, content);
        var responseString = await response.Content.ReadAsStringAsync();
        return responseString;
    }
    catch (Exception ex)
    {
        return $"An error occurred: {ex.Message}";
    }
}
