using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Has;

public static class HasElementCountExtensions
    {
    public static bool HasElementCount(this XDocument source, int expectedCount)
        {
        return HasElementCountPrivate(source, expectedCount);
    }

    public static bool HasElementCount(this XElement source, int expectedCount)
        {
        return HasElementCountPrivate(source, expectedCount);
    }

    public static bool HasElementCount(this XNode source, int expectedCount)
        {
        return HasElementCountPrivate(source, expectedCount);
    }

    public static bool HasElementCount(this XContainer source, int expectedCount)
        {
        return HasElementCountPrivate(source, expectedCount);
    }

    public static bool HasElementCount(this XmlDocument source, int expectedCount)
        {
        return HasElementCountPrivate(source, expectedCount);
    }

    public static bool HasElementCount(this XmlElement source, int expectedCount)
        {
        return HasElementCountPrivate(source, expectedCount);
    }

    public static bool HasElementCount(this XmlNode source, int expectedCount)
        {
        return HasElementCountPrivate(source, expectedCount);
    }

    public static bool HasElementCount(this string source, int expectedCount)
        {
        return HasElementCountPrivate(source, expectedCount);
    }

    public static bool HasElementCount(this StringBuilder source, int expectedCount)
        {
        return HasElementCountPrivate(source, expectedCount);
    }

    public static bool HasElementCount(this char[] source, int expectedCount)
        {
        return HasElementCountPrivate(source, expectedCount);
    }

    public static bool HasElementCount(this byte[] source, int expectedCount)
        {
        return HasElementCountPrivate(source, expectedCount);
    }

    public static bool HasElementCount(this Stream source, int expectedCount)
        {
        return HasElementCountPrivate(source, expectedCount);
    }

    public static bool HasElementCount(this MemoryStream source, int expectedCount)
        {
        return HasElementCountPrivate(source, expectedCount);
    }

    public static bool HasElementCount(this TextReader source, int expectedCount)
        {
        return HasElementCountPrivate(source, expectedCount);
    }

    public static bool HasElementCount(this FileInfo source, int expectedCount)
        {
        return HasElementCountPrivate(source, expectedCount);
    }

    public static bool HasElementCount(this Uri source, int expectedCount)
        {
        return HasElementCountPrivate(source, expectedCount);
    }

    public static bool HasElementCount(this HttpResponseMessage source, int expectedCount)
        {
        return HasElementCountPrivate(source, expectedCount);
    }

    public static bool HasElementCount(this HttpContent source, int expectedCount)
        {
        return HasElementCountPrivate(source, expectedCount);
    }

    public static bool HasElementCount(this DirectoryInfo source, int expectedCount)
        {
        return HasElementCountPrivate(source, expectedCount);
    }

    public static bool HasElementCount(this JsonDocument source, int expectedCount)
        {
        return HasElementCountPrivate(source, expectedCount);
    }

    public static bool HasElementCount(this object source, int expectedCount)
        {
        return HasElementCountPrivate(source, expectedCount);
    }

    private static bool HasElementCountPrivate(object? __xmlSource, int expectedCount)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); if (expectedCount < 0) throw new ArgumentOutOfRangeException(nameof(expectedCount)); return XmlExtensionRuntime.AllElements(source).Count() == expectedCount;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for HasElementCount was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasElementCount is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasElementCount.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasElementCount.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during HasElementCount.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasElementCount completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasElementCount.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasElementCount could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasElementCount could not complete the requested XML operation.", exception);
        }
    }
}