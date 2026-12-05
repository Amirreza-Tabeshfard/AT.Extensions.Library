using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Has;

public static class HasSiblingNamesExtensions
    {
    public static bool HasSiblingNames(this XDocument source, IEnumerable<string> names)
        {
        return HasSiblingNamesPrivate(source, names);
    }

    public static bool HasSiblingNames(this XElement source, IEnumerable<string> names)
        {
        return HasSiblingNamesPrivate(source, names);
    }

    public static bool HasSiblingNames(this XNode source, IEnumerable<string> names)
        {
        return HasSiblingNamesPrivate(source, names);
    }

    public static bool HasSiblingNames(this XContainer source, IEnumerable<string> names)
        {
        return HasSiblingNamesPrivate(source, names);
    }

    public static bool HasSiblingNames(this XmlDocument source, IEnumerable<string> names)
        {
        return HasSiblingNamesPrivate(source, names);
    }

    public static bool HasSiblingNames(this XmlElement source, IEnumerable<string> names)
        {
        return HasSiblingNamesPrivate(source, names);
    }

    public static bool HasSiblingNames(this XmlNode source, IEnumerable<string> names)
        {
        return HasSiblingNamesPrivate(source, names);
    }

    public static bool HasSiblingNames(this string source, IEnumerable<string> names)
        {
        return HasSiblingNamesPrivate(source, names);
    }

    public static bool HasSiblingNames(this StringBuilder source, IEnumerable<string> names)
        {
        return HasSiblingNamesPrivate(source, names);
    }

    public static bool HasSiblingNames(this char[] source, IEnumerable<string> names)
        {
        return HasSiblingNamesPrivate(source, names);
    }

    public static bool HasSiblingNames(this byte[] source, IEnumerable<string> names)
        {
        return HasSiblingNamesPrivate(source, names);
    }

    public static bool HasSiblingNames(this Stream source, IEnumerable<string> names)
        {
        return HasSiblingNamesPrivate(source, names);
    }

    public static bool HasSiblingNames(this MemoryStream source, IEnumerable<string> names)
        {
        return HasSiblingNamesPrivate(source, names);
    }

    public static bool HasSiblingNames(this TextReader source, IEnumerable<string> names)
        {
        return HasSiblingNamesPrivate(source, names);
    }

    public static bool HasSiblingNames(this FileInfo source, IEnumerable<string> names)
        {
        return HasSiblingNamesPrivate(source, names);
    }

    public static bool HasSiblingNames(this Uri source, IEnumerable<string> names)
        {
        return HasSiblingNamesPrivate(source, names);
    }

    public static bool HasSiblingNames(this HttpResponseMessage source, IEnumerable<string> names)
        {
        return HasSiblingNamesPrivate(source, names);
    }

    public static bool HasSiblingNames(this HttpContent source, IEnumerable<string> names)
        {
        return HasSiblingNamesPrivate(source, names);
    }

    public static bool HasSiblingNames(this DirectoryInfo source, IEnumerable<string> names)
        {
        return HasSiblingNamesPrivate(source, names);
    }

    public static bool HasSiblingNames(this JsonDocument source, IEnumerable<string> names)
        {
        return HasSiblingNamesPrivate(source, names);
    }

    public static bool HasSiblingNames(this object source, IEnumerable<string> names)
        {
        return HasSiblingNamesPrivate(source, names);
    }

    private static bool HasSiblingNamesPrivate(object? __xmlSource, IEnumerable<string> names)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); ArgumentNullException.ThrowIfNull(names); if (source is not XElement element || element.Parent is null) return false; var actual = element.Parent.Elements().Where(__LocalFunction0).Select(__LocalFunction1).ToHashSet(StringComparer.OrdinalIgnoreCase); var expected = names.ToArray(); return expected.Length > 0 && expected.All(actual.Contains);

            Boolean __LocalFunction0(XElement e)
                {
            return !ReferenceEquals(e, element);
            }
            String __LocalFunction1(XElement e)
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
            throw new InvalidOperationException("A required argument for HasSiblingNames was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasSiblingNames is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasSiblingNames.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasSiblingNames.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during HasSiblingNames.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasSiblingNames completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasSiblingNames.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasSiblingNames could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasSiblingNames could not complete the requested XML operation.", exception);
        }
    }
}