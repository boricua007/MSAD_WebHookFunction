using System.IO;
using System.Net;
using System.Threading.Tasks;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

#nullable enable

namespace MSAD_WebHookFunction
{
    public static class MSAD_WebhookFunction
    {
        [Function("MSAD_WebhookFunction")]
        public static async Task<HttpResponseData> Run(
            [HttpTrigger(AuthorizationLevel.Function, "get", "post", Route = null)] HttpRequestData req,
            FunctionContext context)
        {
            var log = context.GetLogger("MSAD_WebhookFunction");
            log.LogInformation("C# HTTP trigger function processed a GitHub webhook event.");

            string requestBody = await new StreamReader(req.Body).ReadToEndAsync();

            // Deserialize the incoming JSON payload into a GitHubEvent object
            GitHubEvent? gitHubEvent = JsonConvert.DeserializeObject<GitHubEvent>(requestBody);

            // Log the GitHub event details
            log.LogInformation($"Repository: {gitHubEvent?.Repository?.FullName}");
            

            string responseMessage = $"Wiki webhook received for {gitHubEvent?.Repository?.FullName}.";

            if (gitHubEvent?.Pages == null || gitHubEvent.Pages.Length == 0)
            {
                var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                await badResponse.WriteStringAsync("No wiki pages were provided.");
                return badResponse;
            }

            foreach (WikiPage page in gitHubEvent.Pages)
            {
                log.LogInformation("Wiki page: {Title}, action: {Action}", page.Title, page.Action);
            }

            var okResponse = req.CreateResponse(HttpStatusCode.OK);
            await okResponse.WriteStringAsync(responseMessage);
            return okResponse;
        }
    }

    /// <summary>
    /// Represents a GitHub webhook event payload.
    /// </summary>
    public class GitHubEvent
    {
        [JsonProperty("repository")]
        public Repository? Repository { get; set; }

        [JsonProperty("sender")]
        public User? Sender { get; set; }

        [JsonProperty("pages")]
        public WikiPage[]? Pages { get; set; }
    }

    /// <summary>
    /// Represents a repository in a GitHub webhook event.
    /// </summary>
    public class Repository
    {
        [JsonProperty("id")]
        public long Id { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("full_name")]
        public string? FullName { get; set; }

        [JsonProperty("owner")]
        public User? Owner { get; set; }
    }

    /// <summary>
    /// Represents a user in a GitHub webhook event.
    /// </summary>
    public class User
    {
        [JsonProperty("login")]
        public string? Login { get; set; }

        [JsonProperty("id")]
        public long Id { get; set; }

        [JsonProperty("avatar_url")]
        public string? AvatarUrl { get; set; }
    }

    /// <summary>
    /// Represents a wiki page in a GitHub webhook event.
    /// </summary>
    public class WikiPage
    {
        [JsonProperty("page_name")]
        public string? PageName { get; set; }

        [JsonProperty("title")]
        public string? Title { get; set; }

        [JsonProperty("action")]
        public string? Action { get; set; }

        [JsonProperty("html_url")]
        public string? HtmlUrl { get; set; }
    }
}
