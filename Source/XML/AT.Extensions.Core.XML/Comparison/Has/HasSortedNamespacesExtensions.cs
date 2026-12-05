using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Has;

public static class HasSortedNamespacesExtensions
    {
    public static bool HasSortedNamespaces(this XDocument source, IEnumerable<string> names)
        {
        return HasSortedNamespacesPrivate(source, names);
    }

    public static bool HasSortedNamespaces(this XElement source, IEnumerable<string> names)
        {
        return HasSortedNamespacesPrivate(source, names);
    }

    public static bool HasSortedNamespaces(this XNode source, IEnumerable<string> names)
        {
        return HasSortedNamespacesPrivate(source, names);
    }

    public static bool HasSortedNamespaces(this XContainer source, IEnumerable<string> names)
        {
        return HasSortedNamespacesPrivate(source, names);
    }

    public static bool HasSortedNamespaces(this XmlDocument source, IEnumerable<string> names)
        {
        return HasSortedNamespacesPrivate(source, names);
    }

    public static bool HasSortedNamespaces(this XmlElement source, IEnumerable<string> names)
        {
        return HasSortedNamespacesPrivate(source, names);
    }

    public static bool HasSortedNamespaces(this XmlNode source, IEnumerable<string> names)
        {
        return HasSortedNamespacesPrivate(source, names);
    }

    public static bool HasSortedNamespaces(this string source, IEnumerable<string> names)
        {
        return HasSortedNamespacesPrivate(source, names);
    }

    public static bool HasSortedNamespaces(this StringBuilder source, IEnumerable<string> names)
        {
        return HasSortedNamespacesPrivate(source, names);
    }

    public static bool HasSortedNamespaces(this char[] source, IEnumerable<string> names)
        {
        return HasSortedNamespacesPrivate(source, names);
    }

    public static bool HasSortedNamespaces(this byte[] source, IEnumerable<string> names)
        {
        return HasSortedNamespacesPrivate(source, names);
    }

    public static bool HasSortedNamespaces(this Stream source, IEnumerable<string> names)
        {
        return HasSortedNamespacesPrivate(source, names);
    }

    public static bool HasSortedNamespaces(this MemoryStream source, IEnumerable<string> names)
        {
        return HasSortedNamespacesPrivate(source, names);
    }

    public static bool HasSortedNamespaces(this TextReader source, IEnumerable<string> names)
        {
        return HasSortedNamespacesPrivate(source, names);
    }

    public static bool HasSortedNamespaces(this FileInfo source, IEnumerable<string> names)
        {
        return HasSortedNamespacesPrivate(source, names);
    }

    public static bool HasSortedNamespaces(this Uri source, IEnumerable<string> names)
        {
        return HasSortedNamespacesPrivate(source, names);
    }

    public static bool HasSortedNamespaces(this HttpResponseMessage source, IEnumerable<string> names)
        {
        return HasSortedNamespacesPrivate(source, names);
    }

    public static bool HasSortedNamespaces(this HttpContent source, IEnumerable<string> names)
        {
        return HasSortedNamespacesPrivate(source, names);
    }

    public static bool HasSortedNamespaces(this DirectoryInfo source, IEnumerable<string> names)
        {
        return HasSortedNamespacesPrivate(source, names);
    }

    public static bool HasSortedNamespaces(this JsonDocument source, IEnumerable<string> names)
        {
        return HasSortedNamespacesPrivate(source, names);
    }

    public static bool HasSortedNamespaces(this object source, IEnumerable<string> names)
        {
        return HasSortedNamespacesPrivate(source, names);
    }

    private static bool HasSortedNamespacesPrivate(object? __xmlSource, IEnumerable<string> names)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); ArgumentNullException.ThrowIfNull(names); var actual = XmlExtensionRuntime.AllElements(source).Select(__LocalFunction0).Where(__LocalFunction1).Distinct(StringComparer.Ordinal).ToList(); var expected = names.ToList(); return actual.SequenceEqual(actual.OrderBy(__LocalFunction2, StringComparer.Ordinal)) && expected.Count == 0 || actual.SequenceEqual(expected);

            String __LocalFunction0(XElement e)
                {
            return e.Name.NamespaceName;
            }
            Boolean __LocalFunction1(String n)
                {
            return !string.IsNullOrEmpty(n);
            }
            String __LocalFunction2(String n)
                {
            return n;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for HasSortedNamespaces was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasSortedNamespaces is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasSortedNamespaces.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasSortedNamespaces.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during HasSortedNamespaces.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasSortedNamespaces completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasSortedNamespaces.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasSortedNamespaces could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasSortedNamespaces could not complete the requested XML operation.", exception);
        }
    }
}