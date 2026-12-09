namespace AT.Extensions.XML.XUnit.Infrastructure;

public static class SampleXmlFileProvider
{
    private static readonly string SamplesDirectory = Path.Combine(AppContext.BaseDirectory, "Samples Files");

    public static string GetPath(params string[] relativePathSegments)
    {
        ArgumentNullException.ThrowIfNull(relativePathSegments);

        var pathSegments = new[] { SamplesDirectory }.Concat(relativePathSegments).ToArray();
        var path = Path.GetFullPath(Path.Combine(pathSegments));

        if (!File.Exists(path))
            throw new FileNotFoundException("The requested XML sample file could not be found.", path);

        return path;
    }
}