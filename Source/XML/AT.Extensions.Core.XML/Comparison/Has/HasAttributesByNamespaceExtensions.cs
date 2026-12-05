using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Has;

public static class HasAttributesByNamespaceExtensions
    {
    public static bool HasAttributesByNamespace(this XDocument source, IEnumerable<string> names)
        {
        return HasAttributesByNamespacePrivate(source, names);
    }

    public static bool HasAttributesByNamespace(this XElement source, IEnumerable<string> names)
        {
        return HasAttributesByNamespacePrivate(source, names);
    }

    public static bool HasAttributesByNamespace(this XNode source, IEnumerable<string> names)
        {
        return HasAttributesByNamespacePrivate(source, names);
    }

    public static bool HasAttributesByNamespace(this XContainer source, IEnumerable<string> names)
        {
        return HasAttributesByNamespacePrivate(source, names);
    }

    public static bool HasAttributesByNamespace(this XmlDocument source, IEnumerable<string> names)
        {
        return HasAttributesByNamespacePrivate(source, names);
    }

    public static bool HasAttributesByNamespace(this XmlElement source, IEnumerable<string> names)
        {
        return HasAttributesByNamespacePrivate(source, names);
    }

    public static bool HasAttributesByNamespace(this XmlNode source, IEnumerable<string> names)
        {
        return HasAttributesByNamespacePrivate(source, names);
    }

    public static bool HasAttributesByNamespace(this string source, IEnumerable<string> names)
        {
        return HasAttributesByNamespacePrivate(source, names);
    }

    public static bool HasAttributesByNamespace(this StringBuilder source, IEnumerable<string> names)
        {
        return HasAttributesByNamespacePrivate(source, names);
    }

    public static bool HasAttributesByNamespace(this char[] source, IEnumerable<string> names)
        {
        return HasAttributesByNamespacePrivate(source, names);
    }

    public static bool HasAttributesByNamespace(this byte[] source, IEnumerable<string> names)
        {
        return HasAttributesByNamespacePrivate(source, names);
    }

    public static bool HasAttributesByNamespace(this Stream source, IEnumerable<string> names)
        {
        return HasAttributesByNamespacePrivate(source, names);
    }

    public static bool HasAttributesByNamespace(this MemoryStream source, IEnumerable<string> names)
        {
        return HasAttributesByNamespacePrivate(source, names);
    }

    public static bool HasAttributesByNamespace(this TextReader source, IEnumerable<string> names)
        {
        return HasAttributesByNamespacePrivate(source, names);
    }

    public static bool HasAttributesByNamespace(this FileInfo source, IEnumerable<string> names)
        {
        return HasAttributesByNamespacePrivate(source, names);
    }

    public static bool HasAttributesByNamespace(this Uri source, IEnumerable<string> names)
        {
        return HasAttributesByNamespacePrivate(source, names);
    }

    public static bool HasAttributesByNamespace(this HttpResponseMessage source, IEnumerable<string> names)
        {
        return HasAttributesByNamespacePrivate(source, names);
    }

    public static bool HasAttributesByNamespace(this HttpContent source, IEnumerable<string> names)
        {
        return HasAttributesByNamespacePrivate(source, names);
    }

    public static bool HasAttributesByNamespace(this DirectoryInfo source, IEnumerable<string> names)
        {
        return HasAttributesByNamespacePrivate(source, names);
    }

    public static bool HasAttributesByNamespace(this JsonDocument source, IEnumerable<string> names)
        {
        return HasAttributesByNamespacePrivate(source, names);
    }

    public static bool HasAttributesByNamespace(this object source, IEnumerable<string> names)
        {
        return HasAttributesByNamespacePrivate(source, names);
    }

    private static bool HasAttributesByNamespacePrivate(object? __xmlSource, IEnumerable<string> names)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); ArgumentNullException.ThrowIfNull(names); var expected = names.ToHashSet(StringComparer.Ordinal); return XmlExtensionRuntime.AllElements(source).SelectMany(__LocalFunction0).Any(__LocalFunction1);

            IEnumerable<XAttribute> __LocalFunction0(XElement e)
                {
            return e.Attributes();
            }
            Boolean __LocalFunction1(XAttribute a)
                {
            return !a.IsNamespaceDeclaration && expected.Contains(a.Name.NamespaceName);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for HasAttributesByNamespace was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasAttributesByNamespace is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasAttributesByNamespace.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasAttributesByNamespace.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during HasAttributesByNamespace.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasAttributesByNamespace completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasAttributesByNamespace.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasAttributesByNamespace could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasAttributesByNamespace could not complete the requested XML operation.", exception);
        }
    }
}