using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Has;

public static class HasNamespaceCountExtensions
    {
    public static bool HasNamespaceCount(this XDocument source, int expectedCount)
        {
        return HasNamespaceCountPrivate(source, expectedCount);
    }

    public static bool HasNamespaceCount(this XElement source, int expectedCount)
        {
        return HasNamespaceCountPrivate(source, expectedCount);
    }

    public static bool HasNamespaceCount(this XNode source, int expectedCount)
        {
        return HasNamespaceCountPrivate(source, expectedCount);
    }

    public static bool HasNamespaceCount(this XContainer source, int expectedCount)
        {
        return HasNamespaceCountPrivate(source, expectedCount);
    }

    public static bool HasNamespaceCount(this XmlDocument source, int expectedCount)
        {
        return HasNamespaceCountPrivate(source, expectedCount);
    }

    public static bool HasNamespaceCount(this XmlElement source, int expectedCount)
        {
        return HasNamespaceCountPrivate(source, expectedCount);
    }

    public static bool HasNamespaceCount(this XmlNode source, int expectedCount)
        {
        return HasNamespaceCountPrivate(source, expectedCount);
    }

    public static bool HasNamespaceCount(this string source, int expectedCount)
        {
        return HasNamespaceCountPrivate(source, expectedCount);
    }

    public static bool HasNamespaceCount(this StringBuilder source, int expectedCount)
        {
        return HasNamespaceCountPrivate(source, expectedCount);
    }

    public static bool HasNamespaceCount(this char[] source, int expectedCount)
        {
        return HasNamespaceCountPrivate(source, expectedCount);
    }

    public static bool HasNamespaceCount(this byte[] source, int expectedCount)
        {
        return HasNamespaceCountPrivate(source, expectedCount);
    }

    public static bool HasNamespaceCount(this Stream source, int expectedCount)
        {
        return HasNamespaceCountPrivate(source, expectedCount);
    }

    public static bool HasNamespaceCount(this MemoryStream source, int expectedCount)
        {
        return HasNamespaceCountPrivate(source, expectedCount);
    }

    public static bool HasNamespaceCount(this TextReader source, int expectedCount)
        {
        return HasNamespaceCountPrivate(source, expectedCount);
    }

    public static bool HasNamespaceCount(this FileInfo source, int expectedCount)
        {
        return HasNamespaceCountPrivate(source, expectedCount);
    }

    public static bool HasNamespaceCount(this Uri source, int expectedCount)
        {
        return HasNamespaceCountPrivate(source, expectedCount);
    }

    public static bool HasNamespaceCount(this HttpResponseMessage source, int expectedCount)
        {
        return HasNamespaceCountPrivate(source, expectedCount);
    }

    public static bool HasNamespaceCount(this HttpContent source, int expectedCount)
        {
        return HasNamespaceCountPrivate(source, expectedCount);
    }

    public static bool HasNamespaceCount(this DirectoryInfo source, int expectedCount)
        {
        return HasNamespaceCountPrivate(source, expectedCount);
    }

    public static bool HasNamespaceCount(this JsonDocument source, int expectedCount)
        {
        return HasNamespaceCountPrivate(source, expectedCount);
    }

    public static bool HasNamespaceCount(this object source, int expectedCount)
        {
        return HasNamespaceCountPrivate(source, expectedCount);
    }

    private static bool HasNamespaceCountPrivate(object? __xmlSource, int expectedCount)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); if (expectedCount < 0) throw new ArgumentOutOfRangeException(nameof(expectedCount)); var names = XmlExtensionRuntime.AllElements(source).Select(__LocalFunction0).Concat(XmlExtensionRuntime.AllElements(source).SelectMany(__LocalFunction1)).Where(__LocalFunction4).Distinct(StringComparer.Ordinal); return names.Count() == expectedCount;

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
            Boolean __LocalFunction4(String n)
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
            throw new InvalidOperationException("A required argument for HasNamespaceCount was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasNamespaceCount is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasNamespaceCount.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasNamespaceCount.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during HasNamespaceCount.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasNamespaceCount completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasNamespaceCount.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasNamespaceCount could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasNamespaceCount could not complete the requested XML operation.", exception);
        }
    }
}