using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Has;

public static class HasRootNamespacesExtensions
    {
    public static bool HasRootNamespaces(this XDocument source, IEnumerable<string> names)
        {
        return HasRootNamespacesPrivate(source, names);
    }

    public static bool HasRootNamespaces(this XElement source, IEnumerable<string> names)
        {
        return HasRootNamespacesPrivate(source, names);
    }

    public static bool HasRootNamespaces(this XNode source, IEnumerable<string> names)
        {
        return HasRootNamespacesPrivate(source, names);
    }

    public static bool HasRootNamespaces(this XContainer source, IEnumerable<string> names)
        {
        return HasRootNamespacesPrivate(source, names);
    }

    public static bool HasRootNamespaces(this XmlDocument source, IEnumerable<string> names)
        {
        return HasRootNamespacesPrivate(source, names);
    }

    public static bool HasRootNamespaces(this XmlElement source, IEnumerable<string> names)
        {
        return HasRootNamespacesPrivate(source, names);
    }

    public static bool HasRootNamespaces(this XmlNode source, IEnumerable<string> names)
        {
        return HasRootNamespacesPrivate(source, names);
    }

    public static bool HasRootNamespaces(this string source, IEnumerable<string> names)
        {
        return HasRootNamespacesPrivate(source, names);
    }

    public static bool HasRootNamespaces(this StringBuilder source, IEnumerable<string> names)
        {
        return HasRootNamespacesPrivate(source, names);
    }

    public static bool HasRootNamespaces(this char[] source, IEnumerable<string> names)
        {
        return HasRootNamespacesPrivate(source, names);
    }

    public static bool HasRootNamespaces(this byte[] source, IEnumerable<string> names)
        {
        return HasRootNamespacesPrivate(source, names);
    }

    public static bool HasRootNamespaces(this Stream source, IEnumerable<string> names)
        {
        return HasRootNamespacesPrivate(source, names);
    }

    public static bool HasRootNamespaces(this MemoryStream source, IEnumerable<string> names)
        {
        return HasRootNamespacesPrivate(source, names);
    }

    public static bool HasRootNamespaces(this TextReader source, IEnumerable<string> names)
        {
        return HasRootNamespacesPrivate(source, names);
    }

    public static bool HasRootNamespaces(this FileInfo source, IEnumerable<string> names)
        {
        return HasRootNamespacesPrivate(source, names);
    }

    public static bool HasRootNamespaces(this Uri source, IEnumerable<string> names)
        {
        return HasRootNamespacesPrivate(source, names);
    }

    public static bool HasRootNamespaces(this HttpResponseMessage source, IEnumerable<string> names)
        {
        return HasRootNamespacesPrivate(source, names);
    }

    public static bool HasRootNamespaces(this HttpContent source, IEnumerable<string> names)
        {
        return HasRootNamespacesPrivate(source, names);
    }

    public static bool HasRootNamespaces(this DirectoryInfo source, IEnumerable<string> names)
        {
        return HasRootNamespacesPrivate(source, names);
    }

    public static bool HasRootNamespaces(this JsonDocument source, IEnumerable<string> names)
        {
        return HasRootNamespacesPrivate(source, names);
    }

    public static bool HasRootNamespaces(this object source, IEnumerable<string> names)
        {
        return HasRootNamespacesPrivate(source, names);
    }

    private static bool HasRootNamespacesPrivate(object? __xmlSource, IEnumerable<string> names)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); ArgumentNullException.ThrowIfNull(names); var root = source is XElement e ? e : (source as XDocument)?.Root; if (root is null) return false; var actual = root.Attributes().Where(__LocalFunction0).Select(__LocalFunction1).Append(root.Name.NamespaceName).ToHashSet(StringComparer.Ordinal); return names.Any(actual.Contains);

            Boolean __LocalFunction0(XAttribute a)
                {
            return a.IsNamespaceDeclaration;
            }
            String __LocalFunction1(XAttribute a)
                {
            return a.Value;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for HasRootNamespaces was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasRootNamespaces is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasRootNamespaces.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasRootNamespaces.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during HasRootNamespaces.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasRootNamespaces completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasRootNamespaces.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasRootNamespaces could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasRootNamespaces could not complete the requested XML operation.", exception);
        }
    }
}