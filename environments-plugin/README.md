# Payload CMS Environments: Power Platform custom connector

A custom connector for Power Automate and Power Apps that drives
[`@payloadcms/plugin-environments`](https://www.npmjs.com/package/@payloadcms/plugin-environments)
over Payload's REST API. Written against plugin version 0.1.3.

| Action | Endpoint | What it does |
|---|---|---|
| Sync single document | `POST {api}/environment-sync/start-single-doc-sync` | Pushes one document (optionally with related documents and versions) to another environment; finishes within the request |
| Sync all content | `POST {api}/environment-sync/create-snapshot` | Starts, or schedules, a full sync. Replaces all synced content on the destination; runs in the background |

Each action signs in to Payload itself, with the email and password saved on
the connection, so a flow needs one step per sync.

## Files

- `apiDefinition.swagger.json`: the actions (OpenAPI 2.0), with basic
  authentication for the connection's email and password.
- `apiProperties.json`: the connection's fields (Payload API URL, email,
  password), a "Set host URL" policy so each connection can point at a
  different environment, and which actions run the custom code.
- `script.csx`: custom code. Before each action it calls
  `POST {api}/{authCollection}/login` and sends the action with
  `Authorization: JWT <token>`.

## Prerequisites

The `pac` command comes from the **Power Platform CLI**.

**macOS / Linux** — install via the .NET tool:

```bash
dotnet tool install --global Microsoft.PowerApps.CLI.Tool
```

You need the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (or
later) first. After installing, make sure `~/.dotnet/tools` is on your `PATH`.

**Windows** — choose either the .NET tool (same command as above) or the
standalone MSI installer from
[Microsoft's documentation](https://learn.microsoft.com/en-us/power-platform/developer/cli/introduction#install-using-power-platform-tools-for-visual-studio-code).
The CLI is also bundled with the **Power Platform Tools** extension for VS Code.

Verify the installation:

```bash
pac --version
```

Before using `pac connector` commands you need to authenticate:

```bash
pac auth create
```

This opens a browser sign-in to your Power Platform environment.

By default, commands target your tenant's default environment. To install the
connector in a different environment, list your environments and select one:

```bash
pac env list
pac env select --environment https://your-env.crm.dynamics.com
```

Use the environment URL or ID from the list. The selection persists until you
change it.

## Import

The maker portal's "Import an OpenAPI file" only takes the Swagger file. Import
all three files with the Power Platform CLI:

```bash
pac connector create \
  --api-definition-file apiDefinition.swagger.json \
  --api-properties-file apiProperties.json \
  --script-file script.csx \
  --icon-file ../PayloadIcon.png
```

When creating a connection:

- **Payload API URL**: the site's origin followed by its API route, with no
  trailing slash, for example `https://cms.example.com/api`. Use the
  environment where the content is authored: single-document syncs always
  push from the environment the connection points at.
- **Email** and **Password**: a Payload user the plugin's `access` and
  `canSync` options allow. It needs a Payload password; SSO-only users cannot
  sign in this way.

If your site's users are not in the `users` collection, change the default of
the `X-Payload-Auth-Collection` parameter in `apiDefinition.swagger.json`
before importing. The script reads and removes that header.

Environment names in the actions are the keys of the plugin's `environments`
option.

## Limits

- **Time limit.** Power Platform stops custom code after about 5 seconds, and
  that includes the sync call. "Sync all content" only queues a job, so it
  returns quickly. "Sync single document" pushes the document before it
  answers; a large document with many related documents may run out of time.
  Turn off **Include related documents** or **Include all versions** if it
  does.
- Every action logs in again. Payload can lock a user after repeated failed
  logins (`maxLoginAttempts`), so fix a wrong password on the connection
  before re-running failed flows.
- The plugin supports MongoDB and Postgres. Document IDs are sent as text;
  Payload converts them for Postgres's numeric IDs.
- A single-document sync stores the document under the same ID on the
  destination. Related documents overwrite the destination's copies.
- The plugin's endpoints are not a documented public API and may change
  between plugin versions.
