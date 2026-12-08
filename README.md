# Payload CMS: Power Platform integrations

Connectors and integrations for Microsoft Power Platform that work with
[Payload CMS](https://payloadcms.com) plugins.

## Integrations

| Folder | Plugin | Description |
|---|---|---|
| [environments-plugin](environments-plugin/) | [`@payloadcms/plugin-environments`](https://www.npmjs.com/package/@payloadcms/plugin-environments) | Custom connector to sync documents between Payload environments from a Power Automate flow |
| [mcp-plugin](mcp-plugin/) | [`@payloadcms/plugin-mcp`](https://www.npmjs.com/package/@payloadcms/plugin-mcp) | Connect a Payload MCP server to a Copilot Studio agent |

## Getting started

Each folder contains a README with setup and usage instructions. The
environments-plugin uses the `pac` CLI to import a custom connector; the
mcp-plugin connects directly via Copilot Studio's MCP onboarding wizard.

You will need the **Power Platform CLI** installed. On macOS or Linux:

```bash
dotnet tool install --global Microsoft.PowerApps.CLI.Tool
```

On Windows you can also use the standalone installer or the **Power Platform
Tools** VS Code extension. See
[Microsoft's documentation](https://learn.microsoft.com/en-us/power-platform/developer/cli/introduction)
for details.
