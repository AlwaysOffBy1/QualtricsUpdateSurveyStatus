using System.Net.Http.Headers;
using System.Text.Json;
using System.Text;
using QualtricsOfflineSurvey;
using System.Diagnostics;
using System.Reflection.Metadata.Ecma335;


AppConfig.Initialize();
Console.WriteLine($"Survey ID: {AppConfig.SurveyId}");
string? setStatusTo = args.Length > 0 ? args[0].ToLower() : null;
while (setStatusTo == null)
{
    Console.WriteLine("Should survey be activated (a) or deactivated (d)?");
    setStatusTo = Console.ReadLine()?.ToLower();
    if (setStatusTo != "a" && setStatusTo != "d")
        setStatusTo = null;
}
Console.WriteLine($"Updating survey status to {(setStatusTo == "a" ? "ACTIVE" : "INACTIVE")}...");
int result = await UpdateSurvey(AppConfig.ApiToken, AppConfig.SurveyId, AppConfig.DataCenter, setStatusTo == "a");
Console.WriteLine("STATUS CODE = " + result);
if (args.Length == 0) Console.Read();
Environment.Exit(result);
return result;


static async Task<int> UpdateSurvey(string apiToken, string surveyId, string dataCenter, bool setStatusTo)
{
    //Base URL and sending information
    string baseUrl = $"https://{dataCenter}.qualtrics.com/API/v3/surveys/{surveyId}";
    using var client = new HttpClient()
    {
        Timeout = TimeSpan.FromSeconds(10)
    };
    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    client.DefaultRequestHeaders.Add("x-api-token", apiToken);

    //Qualtrics uses this data type to update survey status
    //Set status to active = true, inactive = false
    var data = new
    {
        isActive = setStatusTo,
    };
    var json = JsonSerializer.Serialize(data);
    var content = new StringContent(json, Encoding.UTF8, "application/json");

    //Send PUT
    try
    {
        using var response = await client.PutAsync(baseUrl, content);
        var responseString = await response.Content.ReadAsStringAsync();
        File.AppendAllText(AppConfig.LogPath, $"{DateTime.Now}: Set to {(setStatusTo ? "ACTIVE" : "INACTIVE")} {responseString}{Environment.NewLine}");
        Console.WriteLine(responseString);
        return ((int)response.StatusCode); //"OK" = 200, etc
    }
    catch (Exception ex)
    {
        Console.WriteLine($"An error occurred: {ex.Message}");
        return -1;
    }
}
