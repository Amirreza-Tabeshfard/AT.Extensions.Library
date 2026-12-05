using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyElementContainsValidTextExtensions
    {
    public static bool VerifyElementContainsValidText(this XDocument source, string expectedValue)
        {
        return VerifyElementContainsValidTextPrivate(source, expectedValue);
    }

    public static bool VerifyElementContainsValidText(this XElement source, string expectedValue)
        {
        return VerifyElementContainsValidTextPrivate(source, expectedValue);
    }

    public static bool VerifyElementContainsValidText(this XNode source, string expectedValue)
        {
        return VerifyElementContainsValidTextPrivate(source, expectedValue);
    }

    public static bool VerifyElementContainsValidText(this XContainer source, string expectedValue)
        {
        return VerifyElementContainsValidTextPrivate(source, expectedValue);
    }

    public static bool VerifyElementContainsValidText(this XmlDocument source, string expectedValue)
        {
        return VerifyElementContainsValidTextPrivate(source, expectedValue);
    }

    public static bool VerifyElementContainsValidText(this XmlElement source, string expectedValue)
        {
        return VerifyElementContainsValidTextPrivate(source, expectedValue);
    }

    public static bool VerifyElementContainsValidText(this XmlNode source, string expectedValue)
        {
        return VerifyElementContainsValidTextPrivate(source, expectedValue);
    }

    public static bool VerifyElementContainsValidText(this string source, string expectedValue)
        {
        return VerifyElementContainsValidTextPrivate(source, expectedValue);
    }

    public static bool VerifyElementContainsValidText(this StringBuilder source, string expectedValue)
        {
        return VerifyElementContainsValidTextPrivate(source, expectedValue);
    }

    public static bool VerifyElementContainsValidText(this char[] source, string expectedValue)
        {
        return VerifyElementContainsValidTextPrivate(source, expectedValue);
    }

    public static bool VerifyElementContainsValidText(this byte[] source, string expectedValue)
        {
        return VerifyElementContainsValidTextPrivate(source, expectedValue);
    }

    public static bool VerifyElementContainsValidText(this Stream source, string expectedValue)
        {
        return VerifyElementContainsValidTextPrivate(source, expectedValue);
    }

    public static bool VerifyElementContainsValidText(this MemoryStream source, string expectedValue)
        {
        return VerifyElementContainsValidTextPrivate(source, expectedValue);
    }

    public static bool VerifyElementContainsValidText(this TextReader source, string expectedValue)
        {
        return VerifyElementContainsValidTextPrivate(source, expectedValue);
    }

    public static bool VerifyElementContainsValidText(this FileInfo source, string expectedValue)
        {
        return VerifyElementContainsValidTextPrivate(source, expectedValue);
    }

    public static bool VerifyElementContainsValidText(this Uri source, string expectedValue)
        {
        return VerifyElementContainsValidTextPrivate(source, expectedValue);
    }

    public static bool VerifyElementContainsValidText(this HttpResponseMessage source, string expectedValue)
        {
        return VerifyElementContainsValidTextPrivate(source, expectedValue);
    }

    public static bool VerifyElementContainsValidText(this HttpContent source, string expectedValue)
        {
        return VerifyElementContainsValidTextPrivate(source, expectedValue);
    }

    public static bool VerifyElementContainsValidText(this DirectoryInfo source, string expectedValue)
        {
        return VerifyElementContainsValidTextPrivate(source, expectedValue);
    }

    public static bool VerifyElementContainsValidText(this JsonDocument source, string expectedValue)
        {
        return VerifyElementContainsValidTextPrivate(source, expectedValue);
    }

    public static bool VerifyElementContainsValidText(this object source, string expectedValue)
        {
        return VerifyElementContainsValidTextPrivate(source, expectedValue);
    }

    private static bool VerifyElementContainsValidTextPrivate(object? __xmlSource, string expectedValue)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            return !string.IsNullOrWhiteSpace(value);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyElementContainsValidText was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyElementContainsValidText is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyElementContainsValidText.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyElementContainsValidText.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyElementContainsValidText.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyElementContainsValidText completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyElementContainsValidText.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyElementContainsValidText could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyElementContainsValidText could not complete the requested XML operation.", exception);
        }
    }
}