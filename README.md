# Payload CMS: Power Platform custom connectors

Custom connectors for Microsoft Power Automate and Power Apps that integrate
with [Payload CMS](https://payloadcms.com) plugins.

## Connectors

| Connector | Plugin | Description |
|---|---|---|
| [environments-plugin](environments-plugin/) | [`@payloadcms/plugin-environments`](https://www.npmjs.com/package/@payloadcms/plugin-environments) | Sync documents between Payload environments from a Power Automate flow |

## Getting started

Each connector folder contains the files needed to import it into Power Platform
with the `pac` CLI. See the connector's own README for setup and usage
instructions.

You will need the **Power Platform CLI** installed. On macOS or Linux:

```bash
dotnet tool install --global Microsoft.PowerApps.CLI.Tool
```

On Windows you can also use the standalone installer or the **Power Platform
Tools** VS Code extension. See
[Microsoft's documentation](https://learn.microsoft.com/en-us/power-platform/developer/cli/introduction)
for details.
