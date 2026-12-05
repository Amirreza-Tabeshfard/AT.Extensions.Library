using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Has;

public static class HasDescendantCountExtensions
    {
    public static bool HasDescendantCount(this XDocument source, int expectedCount)
        {
        return HasDescendantCountPrivate(source, expectedCount);
    }

    public static bool HasDescendantCount(this XElement source, int expectedCount)
        {
        return HasDescendantCountPrivate(source, expectedCount);
    }

    public static bool HasDescendantCount(this XNode source, int expectedCount)
        {
        return HasDescendantCountPrivate(source, expectedCount);
    }

    public static bool HasDescendantCount(this XContainer source, int expectedCount)
        {
        return HasDescendantCountPrivate(source, expectedCount);
    }

    public static bool HasDescendantCount(this XmlDocument source, int expectedCount)
        {
        return HasDescendantCountPrivate(source, expectedCount);
    }

    public static bool HasDescendantCount(this XmlElement source, int expectedCount)
        {
        return HasDescendantCountPrivate(source, expectedCount);
    }

    public static bool HasDescendantCount(this XmlNode source, int expectedCount)
        {
        return HasDescendantCountPrivate(source, expectedCount);
    }

    public static bool HasDescendantCount(this string source, int expectedCount)
        {
        return HasDescendantCountPrivate(source, expectedCount);
    }

    public static bool HasDescendantCount(this StringBuilder source, int expectedCount)
        {
        return HasDescendantCountPrivate(source, expectedCount);
    }

    public static bool HasDescendantCount(this char[] source, int expectedCount)
        {
        return HasDescendantCountPrivate(source, expectedCount);
    }

    public static bool HasDescendantCount(this byte[] source, int expectedCount)
        {
        return HasDescendantCountPrivate(source, expectedCount);
    }

    public static bool HasDescendantCount(this Stream source, int expectedCount)
        {
        return HasDescendantCountPrivate(source, expectedCount);
    }

    public static bool HasDescendantCount(this MemoryStream source, int expectedCount)
        {
        return HasDescendantCountPrivate(source, expectedCount);
    }

    public static bool HasDescendantCount(this TextReader source, int expectedCount)
        {
        return HasDescendantCountPrivate(source, expectedCount);
    }

    public static bool HasDescendantCount(this FileInfo source, int expectedCount)
        {
        return HasDescendantCountPrivate(source, expectedCount);
    }

    public static bool HasDescendantCount(this Uri source, int expectedCount)
        {
        return HasDescendantCountPrivate(source, expectedCount);
    }

    public static bool HasDescendantCount(this HttpResponseMessage source, int expectedCount)
        {
        return HasDescendantCountPrivate(source, expectedCount);
    }

    public static bool HasDescendantCount(this HttpContent source, int expectedCount)
        {
        return HasDescendantCountPrivate(source, expectedCount);
    }

    public static bool HasDescendantCount(this DirectoryInfo source, int expectedCount)
        {
        return HasDescendantCountPrivate(source, expectedCount);
    }

    public static bool HasDescendantCount(this JsonDocument source, int expectedCount)
        {
        return HasDescendantCountPrivate(source, expectedCount);
    }

    public static bool HasDescendantCount(this object source, int expectedCount)
        {
        return HasDescendantCountPrivate(source, expectedCount);
    }

    private static bool HasDescendantCountPrivate(object? __xmlSource, int expectedCount)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); if (expectedCount < 0) throw new ArgumentOutOfRangeException(nameof(expectedCount)); return source.Descendants().Count() == expectedCount;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for HasDescendantCount was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasDescendantCount is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasDescendantCount.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasDescendantCount.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during HasDescendantCount.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasDescendantCount completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasDescendantCount.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasDescendantCount could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasDescendantCount could not complete the requested XML operation.", exception);
        }
    }
}