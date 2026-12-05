using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Has;

public static class HasAttributeNamesExtensions
    {
    public static bool HasAttributeNames(this XDocument source, IEnumerable<string> names)
        {
        return HasAttributeNamesPrivate(source, names);
    }

    public static bool HasAttributeNames(this XElement source, IEnumerable<string> names)
        {
        return HasAttributeNamesPrivate(source, names);
    }

    public static bool HasAttributeNames(this XNode source, IEnumerable<string> names)
        {
        return HasAttributeNamesPrivate(source, names);
    }

    public static bool HasAttributeNames(this XContainer source, IEnumerable<string> names)
        {
        return HasAttributeNamesPrivate(source, names);
    }

    public static bool HasAttributeNames(this XmlDocument source, IEnumerable<string> names)
        {
        return HasAttributeNamesPrivate(source, names);
    }

    public static bool HasAttributeNames(this XmlElement source, IEnumerable<string> names)
        {
        return HasAttributeNamesPrivate(source, names);
    }

    public static bool HasAttributeNames(this XmlNode source, IEnumerable<string> names)
        {
        return HasAttributeNamesPrivate(source, names);
    }

    public static bool HasAttributeNames(this string source, IEnumerable<string> names)
        {
        return HasAttributeNamesPrivate(source, names);
    }

    public static bool HasAttributeNames(this StringBuilder source, IEnumerable<string> names)
        {
        return HasAttributeNamesPrivate(source, names);
    }

    public static bool HasAttributeNames(this char[] source, IEnumerable<string> names)
        {
        return HasAttributeNamesPrivate(source, names);
    }

    public static bool HasAttributeNames(this byte[] source, IEnumerable<string> names)
        {
        return HasAttributeNamesPrivate(source, names);
    }

    public static bool HasAttributeNames(this Stream source, IEnumerable<string> names)
        {
        return HasAttributeNamesPrivate(source, names);
    }

    public static bool HasAttributeNames(this MemoryStream source, IEnumerable<string> names)
        {
        return HasAttributeNamesPrivate(source, names);
    }

    public static bool HasAttributeNames(this TextReader source, IEnumerable<string> names)
        {
        return HasAttributeNamesPrivate(source, names);
    }

    public static bool HasAttributeNames(this FileInfo source, IEnumerable<string> names)
        {
        return HasAttributeNamesPrivate(source, names);
    }

    public static bool HasAttributeNames(this Uri source, IEnumerable<string> names)
        {
        return HasAttributeNamesPrivate(source, names);
    }

    public static bool HasAttributeNames(this HttpResponseMessage source, IEnumerable<string> names)
        {
        return HasAttributeNamesPrivate(source, names);
    }

    public static bool HasAttributeNames(this HttpContent source, IEnumerable<string> names)
        {
        return HasAttributeNamesPrivate(source, names);
    }

    public static bool HasAttributeNames(this DirectoryInfo source, IEnumerable<string> names)
        {
        return HasAttributeNamesPrivate(source, names);
    }

    public static bool HasAttributeNames(this JsonDocument source, IEnumerable<string> names)
        {
        return HasAttributeNamesPrivate(source, names);
    }

    public static bool HasAttributeNames(this object source, IEnumerable<string> names)
        {
        return HasAttributeNamesPrivate(source, names);
    }

    private static bool HasAttributeNamesPrivate(object? __xmlSource, IEnumerable<string> names)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); ArgumentNullException.ThrowIfNull(names); var actual = XmlExtensionRuntime.AllElements(source).SelectMany(__LocalFunction0).Where(__LocalFunction1).Select(__LocalFunction2).ToHashSet(StringComparer.OrdinalIgnoreCase); var expected = names.ToArray(); return expected.Length > 0 && expected.All(actual.Contains);

            IEnumerable<XAttribute> __LocalFunction0(XElement e)
                {
            return e.Attributes();
            }
            Boolean __LocalFunction1(XAttribute a)
                {
            return !a.IsNamespaceDeclaration;
            }
            String __LocalFunction2(XAttribute a)
                {
            return a.Name.LocalName;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for HasAttributeNames was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasAttributeNames is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasAttributeNames.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasAttributeNames.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during HasAttributeNames.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasAttributeNames completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasAttributeNames.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasAttributeNames could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasAttributeNames could not complete the requested XML operation.", exception);
        }
    }
}