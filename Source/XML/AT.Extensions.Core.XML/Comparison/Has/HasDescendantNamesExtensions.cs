using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Has;

public static class HasDescendantNamesExtensions
    {
    public static bool HasDescendantNames(this XDocument source, IEnumerable<string> names)
        {
        return HasDescendantNamesPrivate(source, names);
    }

    public static bool HasDescendantNames(this XElement source, IEnumerable<string> names)
        {
        return HasDescendantNamesPrivate(source, names);
    }

    public static bool HasDescendantNames(this XNode source, IEnumerable<string> names)
        {
        return HasDescendantNamesPrivate(source, names);
    }

    public static bool HasDescendantNames(this XContainer source, IEnumerable<string> names)
        {
        return HasDescendantNamesPrivate(source, names);
    }

    public static bool HasDescendantNames(this XmlDocument source, IEnumerable<string> names)
        {
        return HasDescendantNamesPrivate(source, names);
    }

    public static bool HasDescendantNames(this XmlElement source, IEnumerable<string> names)
        {
        return HasDescendantNamesPrivate(source, names);
    }

    public static bool HasDescendantNames(this XmlNode source, IEnumerable<string> names)
        {
        return HasDescendantNamesPrivate(source, names);
    }

    public static bool HasDescendantNames(this string source, IEnumerable<string> names)
        {
        return HasDescendantNamesPrivate(source, names);
    }

    public static bool HasDescendantNames(this StringBuilder source, IEnumerable<string> names)
        {
        return HasDescendantNamesPrivate(source, names);
    }

    public static bool HasDescendantNames(this char[] source, IEnumerable<string> names)
        {
        return HasDescendantNamesPrivate(source, names);
    }

    public static bool HasDescendantNames(this byte[] source, IEnumerable<string> names)
        {
        return HasDescendantNamesPrivate(source, names);
    }

    public static bool HasDescendantNames(this Stream source, IEnumerable<string> names)
        {
        return HasDescendantNamesPrivate(source, names);
    }

    public static bool HasDescendantNames(this MemoryStream source, IEnumerable<string> names)
        {
        return HasDescendantNamesPrivate(source, names);
    }

    public static bool HasDescendantNames(this TextReader source, IEnumerable<string> names)
        {
        return HasDescendantNamesPrivate(source, names);
    }

    public static bool HasDescendantNames(this FileInfo source, IEnumerable<string> names)
        {
        return HasDescendantNamesPrivate(source, names);
    }

    public static bool HasDescendantNames(this Uri source, IEnumerable<string> names)
        {
        return HasDescendantNamesPrivate(source, names);
    }

    public static bool HasDescendantNames(this HttpResponseMessage source, IEnumerable<string> names)
        {
        return HasDescendantNamesPrivate(source, names);
    }

    public static bool HasDescendantNames(this HttpContent source, IEnumerable<string> names)
        {
        return HasDescendantNamesPrivate(source, names);
    }

    public static bool HasDescendantNames(this DirectoryInfo source, IEnumerable<string> names)
        {
        return HasDescendantNamesPrivate(source, names);
    }

    public static bool HasDescendantNames(this JsonDocument source, IEnumerable<string> names)
        {
        return HasDescendantNamesPrivate(source, names);
    }

    public static bool HasDescendantNames(this object source, IEnumerable<string> names)
        {
        return HasDescendantNamesPrivate(source, names);
    }

    private static bool HasDescendantNamesPrivate(object? __xmlSource, IEnumerable<string> names)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); ArgumentNullException.ThrowIfNull(names); var actual = source.Descendants().Select(__LocalFunction0).ToHashSet(StringComparer.OrdinalIgnoreCase); var expected = names.ToArray(); return expected.Length > 0 && expected.All(actual.Contains);

            String __LocalFunction0(XElement e)
                {
            return e.Name.LocalName;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for HasDescendantNames was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasDescendantNames is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasDescendantNames.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasDescendantNames.", exception);
        }
        catch (UnauthorizedAccessException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("Access to a required XML resource was denied.", exception);
        }
        catch (FileNotFoundException exception) when (!String.IsNullOrWhiteSpace(exception.FileName))
            {
            throw new InvalidOperationException("A required XML source file could not be found.", exception);
        }
        catch (IOException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("An input or output operation failed during HasDescendantNames.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasDescendantNames completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasDescendantNames.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasDescendantNames could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasDescendantNames could not complete the requested XML operation.", exception);
        }
    }
}