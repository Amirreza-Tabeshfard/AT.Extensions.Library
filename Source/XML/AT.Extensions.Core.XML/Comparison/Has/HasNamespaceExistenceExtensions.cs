using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Has;

public static class HasNamespaceExistenceExtensions
    {
    public static bool HasNamespaceExistence(this XDocument source, IEnumerable<string> names)
        {
        return HasNamespaceExistencePrivate(source, names);
    }

    public static bool HasNamespaceExistence(this XElement source, IEnumerable<string> names)
        {
        return HasNamespaceExistencePrivate(source, names);
    }

    public static bool HasNamespaceExistence(this XNode source, IEnumerable<string> names)
        {
        return HasNamespaceExistencePrivate(source, names);
    }

    public static bool HasNamespaceExistence(this XContainer source, IEnumerable<string> names)
        {
        return HasNamespaceExistencePrivate(source, names);
    }

    public static bool HasNamespaceExistence(this XmlDocument source, IEnumerable<string> names)
        {
        return HasNamespaceExistencePrivate(source, names);
    }

    public static bool HasNamespaceExistence(this XmlElement source, IEnumerable<string> names)
        {
        return HasNamespaceExistencePrivate(source, names);
    }

    public static bool HasNamespaceExistence(this XmlNode source, IEnumerable<string> names)
        {
        return HasNamespaceExistencePrivate(source, names);
    }

    public static bool HasNamespaceExistence(this string source, IEnumerable<string> names)
        {
        return HasNamespaceExistencePrivate(source, names);
    }

    public static bool HasNamespaceExistence(this StringBuilder source, IEnumerable<string> names)
        {
        return HasNamespaceExistencePrivate(source, names);
    }

    public static bool HasNamespaceExistence(this char[] source, IEnumerable<string> names)
        {
        return HasNamespaceExistencePrivate(source, names);
    }

    public static bool HasNamespaceExistence(this byte[] source, IEnumerable<string> names)
        {
        return HasNamespaceExistencePrivate(source, names);
    }

    public static bool HasNamespaceExistence(this Stream source, IEnumerable<string> names)
        {
        return HasNamespaceExistencePrivate(source, names);
    }

    public static bool HasNamespaceExistence(this MemoryStream source, IEnumerable<string> names)
        {
        return HasNamespaceExistencePrivate(source, names);
    }

    public static bool HasNamespaceExistence(this TextReader source, IEnumerable<string> names)
        {
        return HasNamespaceExistencePrivate(source, names);
    }

    public static bool HasNamespaceExistence(this FileInfo source, IEnumerable<string> names)
        {
        return HasNamespaceExistencePrivate(source, names);
    }

    public static bool HasNamespaceExistence(this Uri source, IEnumerable<string> names)
        {
        return HasNamespaceExistencePrivate(source, names);
    }

    public static bool HasNamespaceExistence(this HttpResponseMessage source, IEnumerable<string> names)
        {
        return HasNamespaceExistencePrivate(source, names);
    }

    public static bool HasNamespaceExistence(this HttpContent source, IEnumerable<string> names)
        {
        return HasNamespaceExistencePrivate(source, names);
    }

    public static bool HasNamespaceExistence(this DirectoryInfo source, IEnumerable<string> names)
        {
        return HasNamespaceExistencePrivate(source, names);
    }

    public static bool HasNamespaceExistence(this JsonDocument source, IEnumerable<string> names)
        {
        return HasNamespaceExistencePrivate(source, names);
    }

    public static bool HasNamespaceExistence(this object source, IEnumerable<string> names)
        {
        return HasNamespaceExistencePrivate(source, names);
    }

    private static bool HasNamespaceExistencePrivate(object? __xmlSource, IEnumerable<string> names)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); ArgumentNullException.ThrowIfNull(names); var actual = XmlExtensionRuntime.AllElements(source).Select(__LocalFunction0).Concat(XmlExtensionRuntime.AllElements(source).SelectMany(__LocalFunction1)).ToHashSet(StringComparer.Ordinal); return names.Any(actual.Contains);

            String __LocalFunction0(XElement e)
                {
            return e.Name.NamespaceName;
            }
            IEnumerable<String> __LocalFunction1(XElement e)
                {
                Boolean __LocalFunction2(XAttribute a)
                    {
                return a.IsNamespaceDeclaration;
                }
                String __LocalFunction3(XAttribute a)
                    {
                return a.Value;
                }
            return e.Attributes().Where(__LocalFunction2).Select(__LocalFunction3);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for HasNamespaceExistence was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasNamespaceExistence is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasNamespaceExistence.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasNamespaceExistence.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during HasNamespaceExistence.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasNamespaceExistence completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasNamespaceExistence.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasNamespaceExistence could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasNamespaceExistence could not complete the requested XML operation.", exception);
        }
    }
}