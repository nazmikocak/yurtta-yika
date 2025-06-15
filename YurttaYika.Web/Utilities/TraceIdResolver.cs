using System.Diagnostics;

namespace YurttaYika.Web.Utilities
{
    public static class TraceIdResolver
    {
        public static string GetTraceId(this HttpContext context)
            => Activity.Current?.TraceId.ToHexString() ?? context.TraceIdentifier;
    }
}
