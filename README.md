# Azure Functions: GitHub Wiki Webhook

## Overview

This C# Azure Function receives HTTP requests containing GitHub wiki webhook payloads. It uses the .NET isolated worker model to read the updated pages and log each page's title and action.

The class exercise demonstrates running the function locally, deploying it to Azure, and testing it with a simulated GitHub wiki event.

## Features

- HTTP trigger using function-level authorization
- Deserializes wiki event JSON into C# classes
- Logs the repository name and each wiki page's title and action
- Returns `400 Bad Request` when no pages are provided
- Supports local testing with Azure Functions Core Tools
- Can be deployed to an Azure Function App on the Flex Consumption plan

## Getting Started

### Prerequisites

- .NET 10 SDK or a later compatible SDK and the .NET 10 runtime
- Azure Functions Core Tools v4
- Azurite or an Azure Storage account for local host storage
- An Azure subscription and a .NET 10 isolated Function App for deployment
- A GitHub repository with a wiki for testing real webhook events

### Configure local settings

Create `local.settings.json` in the project root:

```json
{
  "IsEncrypted": false,
  "Values": {
    "AzureWebJobsStorage": "UseDevelopmentStorage=true",
    "FUNCTIONS_WORKER_RUNTIME": "dotnet-isolated"
  }
}
```

Start Azurite when using development storage, or configure a suitable Azure Storage connection string. The local settings file is excluded from Git because it can contain secrets.

### Run locally

From the project directory, start the Functions host:

```powershell
func start
```

In another PowerShell terminal, send a sample wiki event:

```powershell
$body = @{
    pages = @(@{ page_name = "Home"; title = "Home"; action = "edited" })
    repository = @{ full_name = "octocat/Hello-World" }
} | ConvertTo-Json -Depth 5

Invoke-WebRequest -Uri "http://localhost:7071/api/MSAD_WebhookFunction" `
    -Method POST -Body $body -ContentType "application/json"
```

Use the URL displayed by the host if the port differs. The response should report that the wiki webhook was received; the host logs show `Wiki page: Home, action: edited`. This request is a simulation, not an event sent by GitHub.

### Deploy to Azure

Create or select a .NET 10 isolated Function App and publish from the project directory:

```powershell
func azure functionapp publish <function-app-name>
```

Publishing replaces the deployed application contents. Configure Azure application settings separately; do not publish local secrets. Azure resources, including storage and Application Insights, may incur charges.

### Connect a GitHub wiki

In the repository's **Settings > Webhooks**, add a webhook using the function URL obtained from Azure. Select `application/json`, choose individual events, and select **Wiki**. Editing a wiki page sends a `gollum` event to the function.

The function URL includes a function key; treat it as a secret and do not commit or share it. GitHub's initial `ping` delivery does not contain wiki pages and may receive a `400` response from this function.

## HTTP Endpoint

| Method | Request | Behavior |
| --- | --- | --- |
| `POST` | `/api/MSAD_WebhookFunction` with a nonempty `pages` array | Logs each page's title and action and returns `200 OK`. |
| `GET` or `POST` | Request with no `pages` array or an empty array | Returns `400 Bad Request`. |

Azure requests require a function key. Local Core Tools normally bypasses key authorization unless authentication is explicitly enabled.

This exercise does **not** validate GitHub's webhook signature or check the event type. A function key restricts access but does not independently verify that a request came from GitHub.

## Project Structure

```text
.
├── .gitignore
├── MSAD_WebHookFunction.csproj
├── MSAD_WebhookFunction.cs
├── Program.cs
├── host.json
└── README.md
```

Local settings, build output, and developer-specific files are excluded from this listing.

## How It Works

1. `Program.cs` starts the isolated worker.
2. The HTTP trigger receives the request in `MSAD_WebhookFunction.cs`.
3. The function reads and deserializes the request body as a `GitHubEvent`.
4. It checks for wiki pages and logs each page's title and action.
5. It returns an HTTP response to the caller.

## Key Concepts Demonstrated

- Azure Functions HTTP triggers and function keys
- GitHub wiki (`gollum`) webhook payloads
- JSON deserialization into C# classes
- Local testing with Azure Functions Core Tools
- The .NET isolated worker model and Azure deployment

## About

This C# Azure Functions project was built for Microsoft's Create Serverless Applications course, part of the Azure Developer Associate (AZ-204) Professional Certificate. It demonstrates receiving GitHub wiki webhook events, testing locally, and deploying to an Azure Function App on the Flex Consumption plan.

## Author

Daisy Viruet-Allen (boricua007)

GitHub: [https://github.com/boricua007](https://github.com/boricua007)

LinkedIn: [https://www.linkedin.com/in/daisyviruetallen/](https://www.linkedin.com/in/daisyviruetallen/)
