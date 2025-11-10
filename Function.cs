using System.Text;
using System.Net.Http;
using System.Threading.Tasks;
using Amazon.Lambda.Core;
using Newtonsoft.Json;

[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]

namespace EsepWebhook;

public class Function
{
    public async Task<string> FunctionHandler(object input, ILambdaContext context)
    {

        dynamic json = JsonConvert.DeserializeObject<dynamic>(input.ToString());

        string issueUrl = json.issue?.html_url?.ToString() ?? "URL not found";
        var payloadObj = new {text = $"Issue Created: {issueUrl}"};
        string payload = JsonConvert.SerializeObject(payloadObj);

        context.Logger.LogInformation($"Slack payload: {payload}");

        using var client = new HttpClient();
        var webRequest = new HttpRequestMessage(HttpMethod.Post, Environment.GetEnvironmentVariable("SLACK_URL"))
        {
            Content = new StringContent(payload, Encoding.UTF8, "application/json")
        };
    
        var response = await client.SendAsync(webRequest);
        string result = await response.Content.ReadAsStringAsync();
        return result;
    }
}
