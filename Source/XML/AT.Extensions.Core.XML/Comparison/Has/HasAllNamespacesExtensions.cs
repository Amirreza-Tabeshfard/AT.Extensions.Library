using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Has;

public static class HasAllNamespacesExtensions
    {
    public static bool HasAllNamespaces(this XDocument source)
        {
        return HasAllNamespacesPrivate(source);
    }

    public static bool HasAllNamespaces(this XElement source)
        {
        return HasAllNamespacesPrivate(source);
    }

    public static bool HasAllNamespaces(this XNode source)
        {
        return HasAllNamespacesPrivate(source);
    }

    public static bool HasAllNamespaces(this XContainer source)
        {
        return HasAllNamespacesPrivate(source);
    }

    public static bool HasAllNamespaces(this XmlDocument source)
        {
        return HasAllNamespacesPrivate(source);
    }

    public static bool HasAllNamespaces(this XmlElement source)
        {
        return HasAllNamespacesPrivate(source);
    }

    public static bool HasAllNamespaces(this XmlNode source)
        {
        return HasAllNamespacesPrivate(source);
    }

    public static bool HasAllNamespaces(this string source)
        {
        return HasAllNamespacesPrivate(source);
    }

    public static bool HasAllNamespaces(this StringBuilder source)
        {
        return HasAllNamespacesPrivate(source);
    }

    public static bool HasAllNamespaces(this char[] source)
        {
        return HasAllNamespacesPrivate(source);
    }

    public static bool HasAllNamespaces(this byte[] source)
        {
        return HasAllNamespacesPrivate(source);
    }

    public static bool HasAllNamespaces(this Stream source)
        {
        return HasAllNamespacesPrivate(source);
    }

    public static bool HasAllNamespaces(this MemoryStream source)
        {
        return HasAllNamespacesPrivate(source);
    }

    public static bool HasAllNamespaces(this TextReader source)
        {
        return HasAllNamespacesPrivate(source);
    }

    public static bool HasAllNamespaces(this FileInfo source)
        {
        return HasAllNamespacesPrivate(source);
    }

    public static bool HasAllNamespaces(this Uri source)
        {
        return HasAllNamespacesPrivate(source);
    }

    public static bool HasAllNamespaces(this HttpResponseMessage source)
        {
        return HasAllNamespacesPrivate(source);
    }

    public static bool HasAllNamespaces(this HttpContent source)
        {
        return HasAllNamespacesPrivate(source);
    }

    public static bool HasAllNamespaces(this DirectoryInfo source)
        {
        return HasAllNamespacesPrivate(source);
    }

    public static bool HasAllNamespaces(this JsonDocument source)
        {
        return HasAllNamespacesPrivate(source);
    }

    public static bool HasAllNamespaces(this object source)
        {
        return HasAllNamespacesPrivate(source);
    }

    private static bool HasAllNamespacesPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); var elements = XmlExtensionRuntime.AllElements(source).ToList(); var namespaces = elements.Select(__LocalFunction0).Concat(elements.SelectMany(__LocalFunction1)).Where(__LocalFunction4).Distinct(StringComparer.Ordinal).ToList(); return namespaces.Count > 0 && namespaces.All(__LocalFunction5);

            String __LocalFunction0(XElement e)
                {
            return e.Name.NamespaceName;
            }
            IEnumerable<String> __LocalFunction1(XElement e)
                {
                Boolean __LocalFunction2(XAttribute a)
                    {
                return !a.IsNamespaceDeclaration;
                }
                String __LocalFunction3(XAttribute a)
                    {
                return a.Name.NamespaceName;
                }
            return e.Attributes().Where(__LocalFunction2).Select(__LocalFunction3);
            }
            Boolean __LocalFunction4(String n)
                {
            return !string.IsNullOrWhiteSpace(n);
            }
            Boolean __LocalFunction5(String uri)
                {
                Boolean __LocalFunction6(XElement e)
                    {
                return e.GetPrefixOfNamespace(XNamespace.Get(uri)) is not null;
                }
            return elements.Any(__LocalFunction6);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for HasAllNamespaces was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasAllNamespaces is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasAllNamespaces.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasAllNamespaces.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during HasAllNamespaces.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasAllNamespaces completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasAllNamespaces.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasAllNamespaces could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasAllNamespaces could not complete the requested XML operation.", exception);
        }
    }
}