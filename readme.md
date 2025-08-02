# KaleidoSavingPlan

## Purpose

**KaleidoSavingPlan** is a solution designed to help reduce costs on the [Kaleido](https://www.kaleido.io/) blockchain platform by automatically stopping and restarting node instances according to a specified schedule. The core libraries are built to be reusable in any .NET project, and an example implementation is provided as an Azure Function for easy automation.

## Features

- **Automated Scheduling:** Start and stop Kaleido node instances based on cron-like schedules.
- **Cost Optimization:** Avoid unnecessary charges by ensuring nodes only run when needed.
- **Reusable Core:** The main logic is implemented as libraries, allowing integration into any .NET application.
- **Azure Function Example:** Out-of-the-box serverless automation using Azure Functions and Timer Triggers.
- **Notification Support:** Optional notification system for operation results and errors.

## How It Works

The solution consists of two main parts:

1. **Core Libraries (`src/`):**  
   - Handle the logic for retrieving node information and controlling their power state (start/stop).
   - Can be integrated into any .NET project.

2. **Azure Function Implementation (`azure-function/`):**  
   - Provides a sample serverless deployment using Azure Functions.
   - Uses Timer Triggers to execute start/stop operations on a defined schedule.

### Example Flow

- The Azure Function is triggered by a timer (using a cron expression).
- It calls the core service to either start or stop all Kaleido nodes.
- Notifications are sent based on the result (success or error).

## Usage

### 1. Using the Core Library

You can reference the core library in your own .NET project:

```csharp
using KaleidoSavingPlan.Core.Services;
```

Instantiate and use the `IKaleidoNodeService` to start or stop your saving plan:

```csharp
var result = await kaleidoNodeService.StartSavingPlanAsync(); // To stop all nodes
var result = await kaleidoNodeService.StopSavingPlanAsync();  // To start all nodes
```

You can also skip specific nodes by passing their names as a string array.

### 2. Azure Function Example

The `azure-function` folder contains an implementation using Azure Functions:

- **StartInstances.cs**: Starts all nodes (stops the saving plan) on a schedule.
- **StopInstances.cs**: Stops all nodes (starts the saving plan) on a schedule.

#### Scheduling

Schedules are defined using cron expressions in the `ScheduleDefinition` class.  
You can customize the schedule to fit your needs.

#### Deployment

1. Configure your Azure Function app settings and dependencies.
2. Deploy the function to Azure.
3. The function will automatically execute according to the defined schedule.

## Configuration

- **Kaleido API Credentials:**  
  You must provide your Kaleido API credentials and endpoint information, typically via environment variables or configuration files.
- **Notification Settings:**  
  Configure SMTP or other notification services as needed.


### Azure Function environment variables

| **Name**                      | **Required** | **Description**                                                                   |
| ----------------------------- | ------------ | --------------------------------------------------------------------------------- |
| `KALEIDO_URL`                 | YES           | Base URL for Kaleido’s REST API (e.g. `https://console.kaleido.io/api/v1`).       |
| `CUSTOMCONNSTR_KALEIDO_KEY`   | YES           | Personal API key used to authenticate against Kaleido.                            |
| `SMTP_SERVER`                 | NO            | Hostname of your SMTP relay (e.g. `smtp.office365.com`).                          |
| `SMTP_PORT`                   | NO            | Port used by the SMTP server (usually `587` for TLS or `465` for SSL).            |
| `SMTP_USERNAME`               | NO            | SMTP account user.                                                                |
| `CUSTOMCONNSTR_SMTP_PASSWORD` | NO            | SMTP account password or app-secret.                                              |
| `SMTP_RECIPIENTS`             | NO            | Semicolon-separated list of e-mail addresses that will receive the notifications. |

> ** Automatic notifications**
> If **any** of the SMTP variables (`SMTP_SERVER`, `SMTP_PORT`, `SMTP_USERNAME`, `CUSTOMCONNSTR_SMTP_PASSWORD`, `SMTP_RECIPIENTS`) is missing, the library will silently disable e-mail delivery and continue executing the start/stop action without raising errors. This lets you run the function in environments where outgoing mail is not configured.

#### Example `local.settings.json`

```jsonc
{
  "IsEncrypted": false,
  "Values": {
    // Kaleido API
    "KALEIDO_URL": "https://console.kaleido.io/api/v1",
    "CUSTOMCONNSTR_KALEIDO_KEY": "<YOUR_KALEIDO_API_KEY>",

    // Optional SMTP (comment-out to disable e-mail)
    "SMTP_SERVER": "smtp.gmail.com",
    "SMTP_PORT": "587",
    "SMTP_USERNAME": "no-reply@example.com",
    "CUSTOMCONNSTR_SMTP_PASSWORD": "<SMTP_PASSWORD>",
    "SMTP_RECIPIENTS": "ops@example.com; dev@example.com"
  }
}
```

## Known Limitations / Caveats

* **System Monitor node is skipped intentionally**
  The shared "System Monitor" node that Kaleido provisions inside every environment is **not** paused/resumed by the current implementation because Kaleido’s *Environments API* still lacks UPSERT support.
  Until that feature is available, the only way to suspend the **System Monitor** node is through the Kaleido web portal by pausing the whole environment manually.


## Example: Timer Trigger

The Azure Function uses a Timer Trigger with a cron expression, e.g., `0 0 22 * * *` to run every day at 10 PM UTC.

## Extending

You can use the core libraries in any .NET project (console app, web app, etc.) to automate node management according to your own logic or triggers.

## License

MIT License
