using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using Newtonsoft.Json.Linq;

public class Script : ScriptBase
{
    public override async Task<HttpResponseMessage> ExecuteAsync()
    {
        // Correctly get request body using Context
        var requestBody = await this.Context.Request.Content.ReadAsStringAsync();

        // Parse the JSON input
        var data = JObject.Parse(requestBody);
        var textToCheck = (string)data["URL"];

        // Define regex for URLs
        string pattern = @"https?:\/\/[^\s""'<>]+";

        // Perform regex match
        var matches = Regex.Matches(textToCheck, pattern);
        var urls = new JArray();

        foreach (Match match in matches)
        {
            urls.Add(match.Value);
        }

        // Create the JSON output
        var result = new JObject
        {
            ["urls"] = urls
        };

        return new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(result.ToString(), System.Text.Encoding.UTF8, "application/json")
        };
    }
}