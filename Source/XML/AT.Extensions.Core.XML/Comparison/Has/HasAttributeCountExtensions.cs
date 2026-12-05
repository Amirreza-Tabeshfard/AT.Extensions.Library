using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Has;

public static class HasAttributeCountExtensions
    {
    public static bool HasAttributeCount(this XDocument source, int expectedCount)
        {
        return HasAttributeCountPrivate(source, expectedCount);
    }

    public static bool HasAttributeCount(this XElement source, int expectedCount)
        {
        return HasAttributeCountPrivate(source, expectedCount);
    }

    public static bool HasAttributeCount(this XNode source, int expectedCount)
        {
        return HasAttributeCountPrivate(source, expectedCount);
    }

    public static bool HasAttributeCount(this XContainer source, int expectedCount)
        {
        return HasAttributeCountPrivate(source, expectedCount);
    }

    public static bool HasAttributeCount(this XmlDocument source, int expectedCount)
        {
        return HasAttributeCountPrivate(source, expectedCount);
    }

    public static bool HasAttributeCount(this XmlElement source, int expectedCount)
        {
        return HasAttributeCountPrivate(source, expectedCount);
    }

    public static bool HasAttributeCount(this XmlNode source, int expectedCount)
        {
        return HasAttributeCountPrivate(source, expectedCount);
    }

    public static bool HasAttributeCount(this string source, int expectedCount)
        {
        return HasAttributeCountPrivate(source, expectedCount);
    }

    public static bool HasAttributeCount(this StringBuilder source, int expectedCount)
        {
        return HasAttributeCountPrivate(source, expectedCount);
    }

    public static bool HasAttributeCount(this char[] source, int expectedCount)
        {
        return HasAttributeCountPrivate(source, expectedCount);
    }

    public static bool HasAttributeCount(this byte[] source, int expectedCount)
        {
        return HasAttributeCountPrivate(source, expectedCount);
    }

    public static bool HasAttributeCount(this Stream source, int expectedCount)
        {
        return HasAttributeCountPrivate(source, expectedCount);
    }

    public static bool HasAttributeCount(this MemoryStream source, int expectedCount)
        {
        return HasAttributeCountPrivate(source, expectedCount);
    }

    public static bool HasAttributeCount(this TextReader source, int expectedCount)
        {
        return HasAttributeCountPrivate(source, expectedCount);
    }

    public static bool HasAttributeCount(this FileInfo source, int expectedCount)
        {
        return HasAttributeCountPrivate(source, expectedCount);
    }

    public static bool HasAttributeCount(this Uri source, int expectedCount)
        {
        return HasAttributeCountPrivate(source, expectedCount);
    }

    public static bool HasAttributeCount(this HttpResponseMessage source, int expectedCount)
        {
        return HasAttributeCountPrivate(source, expectedCount);
    }

    public static bool HasAttributeCount(this HttpContent source, int expectedCount)
        {
        return HasAttributeCountPrivate(source, expectedCount);
    }

    public static bool HasAttributeCount(this DirectoryInfo source, int expectedCount)
        {
        return HasAttributeCountPrivate(source, expectedCount);
    }

    public static bool HasAttributeCount(this JsonDocument source, int expectedCount)
        {
        return HasAttributeCountPrivate(source, expectedCount);
    }

    public static bool HasAttributeCount(this object source, int expectedCount)
        {
        return HasAttributeCountPrivate(source, expectedCount);
    }

    private static bool HasAttributeCountPrivate(object? __xmlSource, int expectedCount)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); if (expectedCount < 0) throw new ArgumentOutOfRangeException(nameof(expectedCount)); return XmlExtensionRuntime.AllElements(source).SelectMany(__LocalFunction0).Count(__LocalFunction1) == expectedCount;

            IEnumerable<XAttribute> __LocalFunction0(XElement e)
                {
            return e.Attributes();
            }
            Boolean __LocalFunction1(XAttribute a)
                {
            return !a.IsNamespaceDeclaration;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for HasAttributeCount was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasAttributeCount is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasAttributeCount.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasAttributeCount.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during HasAttributeCount.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasAttributeCount completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasAttributeCount.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasAttributeCount could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasAttributeCount could not complete the requested XML operation.", exception);
        }
    }
}