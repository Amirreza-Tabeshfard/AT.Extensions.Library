using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyElementCountExtensions
    {
    public static bool VerifyElementCount(this XDocument source, int expectedCount)
        {
        return VerifyElementCountPrivate(source, expectedCount);
    }

    public static bool VerifyElementCount(this XElement source, int expectedCount)
        {
        return VerifyElementCountPrivate(source, expectedCount);
    }

    public static bool VerifyElementCount(this XNode source, int expectedCount)
        {
        return VerifyElementCountPrivate(source, expectedCount);
    }

    public static bool VerifyElementCount(this XContainer source, int expectedCount)
        {
        return VerifyElementCountPrivate(source, expectedCount);
    }

    public static bool VerifyElementCount(this XmlDocument source, int expectedCount)
        {
        return VerifyElementCountPrivate(source, expectedCount);
    }

    public static bool VerifyElementCount(this XmlElement source, int expectedCount)
        {
        return VerifyElementCountPrivate(source, expectedCount);
    }

    public static bool VerifyElementCount(this XmlNode source, int expectedCount)
        {
        return VerifyElementCountPrivate(source, expectedCount);
    }

    public static bool VerifyElementCount(this string source, int expectedCount)
        {
        return VerifyElementCountPrivate(source, expectedCount);
    }

    public static bool VerifyElementCount(this StringBuilder source, int expectedCount)
        {
        return VerifyElementCountPrivate(source, expectedCount);
    }

    public static bool VerifyElementCount(this char[] source, int expectedCount)
        {
        return VerifyElementCountPrivate(source, expectedCount);
    }

    public static bool VerifyElementCount(this byte[] source, int expectedCount)
        {
        return VerifyElementCountPrivate(source, expectedCount);
    }

    public static bool VerifyElementCount(this Stream source, int expectedCount)
        {
        return VerifyElementCountPrivate(source, expectedCount);
    }

    public static bool VerifyElementCount(this MemoryStream source, int expectedCount)
        {
        return VerifyElementCountPrivate(source, expectedCount);
    }

    public static bool VerifyElementCount(this TextReader source, int expectedCount)
        {
        return VerifyElementCountPrivate(source, expectedCount);
    }

    public static bool VerifyElementCount(this FileInfo source, int expectedCount)
        {
        return VerifyElementCountPrivate(source, expectedCount);
    }

    public static bool VerifyElementCount(this Uri source, int expectedCount)
        {
        return VerifyElementCountPrivate(source, expectedCount);
    }

    public static bool VerifyElementCount(this HttpResponseMessage source, int expectedCount)
        {
        return VerifyElementCountPrivate(source, expectedCount);
    }

    public static bool VerifyElementCount(this HttpContent source, int expectedCount)
        {
        return VerifyElementCountPrivate(source, expectedCount);
    }

    public static bool VerifyElementCount(this DirectoryInfo source, int expectedCount)
        {
        return VerifyElementCountPrivate(source, expectedCount);
    }

    public static bool VerifyElementCount(this JsonDocument source, int expectedCount)
        {
        return VerifyElementCountPrivate(source, expectedCount);
    }

    public static bool VerifyElementCount(this object source, int expectedCount)
        {
        return VerifyElementCountPrivate(source, expectedCount);
    }

    private static bool VerifyElementCountPrivate(object? __xmlSource, int expectedCount)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            return XmlExtensionRuntime.AllElements(source).Count() == expectedCount;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyElementCount was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyElementCount is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyElementCount.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyElementCount.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyElementCount.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyElementCount completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyElementCount.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyElementCount could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyElementCount could not complete the requested XML operation.", exception);
        }
    }
}