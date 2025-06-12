using System.Diagnostics;

namespace YurttaYika.Web.Extensions;

public static class HttpContextExtensions
{
    /// <summary>
    /// Returns the identifier that links a response to the server records of the same request.
    /// </summary>
    public static string GetTraceId(this HttpContext context)
        => Activity.Current?.Id ?? context.TraceIdentifier;


    /// <summary>
    /// Tells a request sent by our JavaScript from a page opened in the browser.
    /// </summary>
    public static bool ExpectsJson(this HttpRequest request)
        => request.Headers.Accept.ToString().Contains("application/json", StringComparison.OrdinalIgnoreCase);
}
