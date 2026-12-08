// Custom code for the Payload CMS Environments connector.
//
// The connection stores a Payload email and password (basic authentication),
// so Power Platform sends them as "Authorization: Basic ...". Before each
// action this script signs in to Payload with them and replaces that header
// with "Authorization: JWT <token>", so a flow needs one step, not two.
//
// Custom code must finish within Power Platform's custom code time limit
// (about 5 seconds), and that includes the sync call itself.
public class Script : ScriptBase
{
    // Every action's path starts with this; what comes before it is the
    // Payload API URL from the connection.
    private const string SyncPathMarker = "/environment-sync/";
    private const string AuthCollectionHeader = "X-Payload-Auth-Collection";
    private const string DefaultAuthCollection = "users";

    public override async Task<HttpResponseMessage> ExecuteAsync()
    {
        var request = this.Context.Request;

        var credentials = ReadBasicCredentials(request);
        if (credentials == null)
        {
            return Error(HttpStatusCode.Unauthorized, "The connection has no Payload email and password.");
        }

        var uri = request.RequestUri.AbsoluteUri;
        var markerAt = uri.IndexOf(SyncPathMarker, StringComparison.Ordinal);
        if (markerAt < 0)
        {
            return Error(HttpStatusCode.BadRequest, "Unexpected request path: " + request.RequestUri.AbsolutePath);
        }
        var apiBase = uri.Substring(0, markerAt);

        var authCollection = DefaultAuthCollection;
        if (request.Headers.TryGetValues(AuthCollectionHeader, out var values))
        {
            var value = values.FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(value)) authCollection = value.Trim();
            request.Headers.Remove(AuthCollectionHeader);
        }

        var token = await LogInAsync(apiBase, authCollection, credentials.Item1, credentials.Item2).ConfigureAwait(false);
        if (token == null)
        {
            return Error(HttpStatusCode.Unauthorized, "Payload refused the connection's email and password.");
        }

        request.Headers.Authorization = new AuthenticationHeaderValue("JWT", token);
        return await this.Context.SendAsync(request, this.CancellationToken).ConfigureAwait(false);
    }

    private static Tuple<string, string> ReadBasicCredentials(HttpRequestMessage request)
    {
        var auth = request.Headers.Authorization;
        if (auth == null || !string.Equals(auth.Scheme, "Basic", StringComparison.OrdinalIgnoreCase) || string.IsNullOrEmpty(auth.Parameter))
        {
            return null;
        }
        string decoded;
        try
        {
            decoded = Encoding.UTF8.GetString(Convert.FromBase64String(auth.Parameter));
        }
        catch (FormatException)
        {
            return null;
        }
        var colon = decoded.IndexOf(':');
        if (colon <= 0) return null;
        return Tuple.Create(decoded.Substring(0, colon), decoded.Substring(colon + 1));
    }

    private async Task<string> LogInAsync(string apiBase, string authCollection, string email, string password)
    {
        var login = new HttpRequestMessage(HttpMethod.Post, apiBase + "/" + Uri.EscapeDataString(authCollection) + "/login")
        {
            Content = new StringContent(
                new JObject { ["email"] = email, ["password"] = password }.ToString(Newtonsoft.Json.Formatting.None),
                Encoding.UTF8,
                "application/json"),
        };
        var response = await this.Context.SendAsync(login, this.CancellationToken).ConfigureAwait(false);
        if (!response.IsSuccessStatusCode)
        {
            // Status only: the body is Payload's, and the request held the password.
            this.Context.Logger.LogWarning("Payload login failed with status " + (int)response.StatusCode);
            return null;
        }
        var body = JObject.Parse(await response.Content.ReadAsStringAsync().ConfigureAwait(false));
        var token = body["token"]?.ToString();
        return string.IsNullOrEmpty(token) ? null : token;
    }

    private static HttpResponseMessage Error(HttpStatusCode status, string message)
    {
        return new HttpResponseMessage(status)
        {
            Content = CreateJsonContent(new JObject { ["error"] = message }.ToString(Newtonsoft.Json.Formatting.None)),
        };
    }
}
