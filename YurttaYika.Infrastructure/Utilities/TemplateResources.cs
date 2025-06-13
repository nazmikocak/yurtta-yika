using System.Reflection;
using YurttaYika.Infrastructure.Clients;

namespace YurttaYika.Infrastructure.Utilities;

/// <summary>
/// Reads the e-mail templates and their pictures, which are embedded in the assembly.
/// </summary>
public static class TemplateResources
{
    private static readonly Assembly ResourceAssembly = typeof(TemplateResources).Assembly;

    private static readonly Lazy<IReadOnlyList<InlineImage>> Images = new(() => ResourceAssembly.GetManifestResourceNames()
        .Where(name => name.EndsWith(".png", StringComparison.Ordinal))
        .Select(name => new InlineImage(name, ReadImage(name)))
        .ToList());


    /// <exception cref="InvalidOperationException">The template does not exist.</exception>
    public static string GetTemplate(string templateName)
    {
        using var stream = ResourceAssembly.GetManifestResourceStream($"{templateName}.html")
            ?? throw new InvalidOperationException($"The template '{templateName}' does not exist.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }


    /// <summary>
    /// Returns the logo and the other fixed pictures; the content id is the file name.
    /// </summary>
    public static IReadOnlyList<InlineImage> GetImages()
        => Images.Value;


    private static byte[] ReadImage(string resourceName)
    {
        using var stream = ResourceAssembly.GetManifestResourceStream(resourceName)!;
        using var memory = new MemoryStream();
        stream.CopyTo(memory);
        return memory.ToArray();
    }
}
