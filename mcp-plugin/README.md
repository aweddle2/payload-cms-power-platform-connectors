# Payload CMS MCP Plugin: Copilot Studio integration

A custom connector that connects a Microsoft Copilot Studio agent to a Payload
CMS site running
[`@payloadcms/plugin-mcp`](https://www.npmjs.com/package/@payloadcms/plugin-mcp).
The connector handles the `Authorization: Bearer <key>` header automatically —
the user just enters their raw API key when creating a connection.

Once connected, the Copilot agent can discover your collections and globals,
read and write documents, and call any custom tools you define in the plugin
configuration.

## Built-in MCP tools

The plugin registers these tools automatically:

| Tool | Purpose |
|---|---|
| `getConfigInfo` | Lists visible collections and globals |
| `getCollectionSchema` | Returns the schema for a collection |
| `findDocuments` | List or fetch documents by ID |
| `createDocuments` | Create one or many documents |
| `updateDocument` | Update a single document |
| `deleteDocuments` | Delete documents |
| `getUploadInstructions` | File-upload instructions for upload-enabled collections |
| `getGlobalSchema` | Returns the schema for a global |
| `findGlobal` | Read a global singleton |
| `updateGlobal` | Update a global singleton |

You can also register custom tools, prompts, and resources in the plugin
configuration. See the
[plugin documentation](https://payloadcms.com/docs/v4/plugins/mcp.md) for
details.

## Files

- `apiDefinition.swagger.json`: the MCP endpoint (OpenAPI 2.0) with the
  `x-ms-agentic-protocol: mcp-streamable-1.0` extension that tells Copilot
  Studio this is an MCP server.
- `apiProperties.json`: the connection's fields (Payload API URL, API key),
  a "Set host URL" policy so each connection can point at a different Payload
  site, and a "Set Authorization header" policy that prepends `Bearer ` to the
  API key.

## Prerequisites

### 1. Install and enable the plugin

```bash
pnpm add @payloadcms/plugin-mcp
```

Add it to your Payload config:

```ts
import { mcpPlugin } from '@payloadcms/plugin-mcp'

export default buildConfig({
  plugins: [
    mcpPlugin({}),
  ],
  // ...
})
```

### 2. Enable API key authentication on your auth collection

Enable API keys on the user collection that the agent should act as:

```ts
import { buildConfig } from 'payload'

export default buildConfig({
  collections: [
    {
      slug: 'users',
      auth: {
        useAPIKey: true,
      },
      // ...
    },
  ],
  // ...
})
```

Then go to the Payload admin panel, open the user the agent should act as, and
generate an API key. Copy it — you will need it when creating the connection.

### 3. Install the Power Platform CLI

See the [environments-plugin prerequisites](../environments-plugin/README.md#prerequisites)
for installation instructions.

### 4. Make the endpoint reachable

The MCP endpoint must be accessible over HTTPS from the internet. If your
Payload site is behind a firewall or running locally, you will need to expose it
(e.g. via a tunnel or by deploying to a public host) before Copilot Studio can
reach it.

## Import

Import the connector with the Power Platform CLI:

```bash
pac connector create \
  --api-definition-file apiDefinition.swagger.json \
  --api-properties-file apiProperties.json \
  --icon-file ../PayloadIcon.png
```

To target a specific environment:

```bash
pac env list
pac env select --environment https://your-env.crm.dynamics.com
```

## Add to a Copilot Studio agent

1. Open your agent in **Copilot Studio**.
2. Go to the **Tools** page and select **Add a tool**.
3. Search for "Payload CMS MCP" and select the connector.
4. When prompted to create a connection, fill in:
   - **Payload API URL**: your site's API route, e.g.
     `https://cms.example.com/api`
   - **API Key**: the raw API key from the Payload admin panel — no prefix
     needed, the connector adds `Bearer ` for you
5. Select **Add to agent**.

The agent can now discover and call the MCP tools from your Payload site.

## Limits

- **Streamable HTTP only.** Copilot Studio does not support SSE or stdio
  transports. The Payload plugin uses Streamable HTTP by default, so no extra
  configuration is needed.
- **DLP policies apply.** The MCP server connection goes through a Power Platform
  connector, so your tenant's data loss prevention policies govern which tools
  the agent can call.
- **Access control.** The API key authenticates as a specific Payload user.
  The plugin's `access` option and each collection's access control determine
  what that user can read and write. Scope the user's permissions to only what
  the agent needs.
- **Request size.** The plugin defaults to a 4 MiB maximum request body. If the
  agent sends large payloads, increase this with the `mcp.maxRequestBodySize`
  option.
