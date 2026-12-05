using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Has;

public static class HasFirstNamespaceExtensions
    {
    public static bool HasFirstNamespace(this XDocument source, IEnumerable<string> names)
        {
        return HasFirstNamespacePrivate(source, names);
    }

    public static bool HasFirstNamespace(this XElement source, IEnumerable<string> names)
        {
        return HasFirstNamespacePrivate(source, names);
    }

    public static bool HasFirstNamespace(this XNode source, IEnumerable<string> names)
        {
        return HasFirstNamespacePrivate(source, names);
    }

    public static bool HasFirstNamespace(this XContainer source, IEnumerable<string> names)
        {
        return HasFirstNamespacePrivate(source, names);
    }

    public static bool HasFirstNamespace(this XmlDocument source, IEnumerable<string> names)
        {
        return HasFirstNamespacePrivate(source, names);
    }

    public static bool HasFirstNamespace(this XmlElement source, IEnumerable<string> names)
        {
        return HasFirstNamespacePrivate(source, names);
    }

    public static bool HasFirstNamespace(this XmlNode source, IEnumerable<string> names)
        {
        return HasFirstNamespacePrivate(source, names);
    }

    public static bool HasFirstNamespace(this string source, IEnumerable<string> names)
        {
        return HasFirstNamespacePrivate(source, names);
    }

    public static bool HasFirstNamespace(this StringBuilder source, IEnumerable<string> names)
        {
        return HasFirstNamespacePrivate(source, names);
    }

    public static bool HasFirstNamespace(this char[] source, IEnumerable<string> names)
        {
        return HasFirstNamespacePrivate(source, names);
    }

    public static bool HasFirstNamespace(this byte[] source, IEnumerable<string> names)
        {
        return HasFirstNamespacePrivate(source, names);
    }

    public static bool HasFirstNamespace(this Stream source, IEnumerable<string> names)
        {
        return HasFirstNamespacePrivate(source, names);
    }

    public static bool HasFirstNamespace(this MemoryStream source, IEnumerable<string> names)
        {
        return HasFirstNamespacePrivate(source, names);
    }

    public static bool HasFirstNamespace(this TextReader source, IEnumerable<string> names)
        {
        return HasFirstNamespacePrivate(source, names);
    }

    public static bool HasFirstNamespace(this FileInfo source, IEnumerable<string> names)
        {
        return HasFirstNamespacePrivate(source, names);
    }

    public static bool HasFirstNamespace(this Uri source, IEnumerable<string> names)
        {
        return HasFirstNamespacePrivate(source, names);
    }

    public static bool HasFirstNamespace(this HttpResponseMessage source, IEnumerable<string> names)
        {
        return HasFirstNamespacePrivate(source, names);
    }

    public static bool HasFirstNamespace(this HttpContent source, IEnumerable<string> names)
        {
        return HasFirstNamespacePrivate(source, names);
    }

    public static bool HasFirstNamespace(this DirectoryInfo source, IEnumerable<string> names)
        {
        return HasFirstNamespacePrivate(source, names);
    }

    public static bool HasFirstNamespace(this JsonDocument source, IEnumerable<string> names)
        {
        return HasFirstNamespacePrivate(source, names);
    }

    public static bool HasFirstNamespace(this object source, IEnumerable<string> names)
        {
        return HasFirstNamespacePrivate(source, names);
    }

    private static bool HasFirstNamespacePrivate(object? __xmlSource, IEnumerable<string> names)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); ArgumentNullException.ThrowIfNull(names); var first = XmlExtensionRuntime.AllElements(source).Select(__LocalFunction0).FirstOrDefault(__LocalFunction1); return first is not null && names.Contains(first, StringComparer.Ordinal);

            String __LocalFunction0(XElement e)
                {
            return e.Name.NamespaceName;
            }
            Boolean __LocalFunction1(String n)
                {
            return !string.IsNullOrEmpty(n);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for HasFirstNamespace was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasFirstNamespace is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasFirstNamespace.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasFirstNamespace.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during HasFirstNamespace.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasFirstNamespace completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasFirstNamespace.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasFirstNamespace could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasFirstNamespace could not complete the requested XML operation.", exception);
        }
    }
}