using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyElementContainsTextExtensions
    {
    public static bool VerifyElementContainsText(this XDocument source, string expectedValue)
        {
        return VerifyElementContainsTextPrivate(source, expectedValue);
    }

    public static bool VerifyElementContainsText(this XElement source, string expectedValue)
        {
        return VerifyElementContainsTextPrivate(source, expectedValue);
    }

    public static bool VerifyElementContainsText(this XNode source, string expectedValue)
        {
        return VerifyElementContainsTextPrivate(source, expectedValue);
    }

    public static bool VerifyElementContainsText(this XContainer source, string expectedValue)
        {
        return VerifyElementContainsTextPrivate(source, expectedValue);
    }

    public static bool VerifyElementContainsText(this XmlDocument source, string expectedValue)
        {
        return VerifyElementContainsTextPrivate(source, expectedValue);
    }

    public static bool VerifyElementContainsText(this XmlElement source, string expectedValue)
        {
        return VerifyElementContainsTextPrivate(source, expectedValue);
    }

    public static bool VerifyElementContainsText(this XmlNode source, string expectedValue)
        {
        return VerifyElementContainsTextPrivate(source, expectedValue);
    }

    public static bool VerifyElementContainsText(this string source, string expectedValue)
        {
        return VerifyElementContainsTextPrivate(source, expectedValue);
    }

    public static bool VerifyElementContainsText(this StringBuilder source, string expectedValue)
        {
        return VerifyElementContainsTextPrivate(source, expectedValue);
    }

    public static bool VerifyElementContainsText(this char[] source, string expectedValue)
        {
        return VerifyElementContainsTextPrivate(source, expectedValue);
    }

    public static bool VerifyElementContainsText(this byte[] source, string expectedValue)
        {
        return VerifyElementContainsTextPrivate(source, expectedValue);
    }

    public static bool VerifyElementContainsText(this Stream source, string expectedValue)
        {
        return VerifyElementContainsTextPrivate(source, expectedValue);
    }

    public static bool VerifyElementContainsText(this MemoryStream source, string expectedValue)
        {
        return VerifyElementContainsTextPrivate(source, expectedValue);
    }

    public static bool VerifyElementContainsText(this TextReader source, string expectedValue)
        {
        return VerifyElementContainsTextPrivate(source, expectedValue);
    }

    public static bool VerifyElementContainsText(this FileInfo source, string expectedValue)
        {
        return VerifyElementContainsTextPrivate(source, expectedValue);
    }

    public static bool VerifyElementContainsText(this Uri source, string expectedValue)
        {
        return VerifyElementContainsTextPrivate(source, expectedValue);
    }

    public static bool VerifyElementContainsText(this HttpResponseMessage source, string expectedValue)
        {
        return VerifyElementContainsTextPrivate(source, expectedValue);
    }

    public static bool VerifyElementContainsText(this HttpContent source, string expectedValue)
        {
        return VerifyElementContainsTextPrivate(source, expectedValue);
    }

    public static bool VerifyElementContainsText(this DirectoryInfo source, string expectedValue)
        {
        return VerifyElementContainsTextPrivate(source, expectedValue);
    }

    public static bool VerifyElementContainsText(this JsonDocument source, string expectedValue)
        {
        return VerifyElementContainsTextPrivate(source, expectedValue);
    }

    public static bool VerifyElementContainsText(this object source, string expectedValue)
        {
        return VerifyElementContainsTextPrivate(source, expectedValue);
    }

    private static bool VerifyElementContainsTextPrivate(object? __xmlSource, string expectedValue)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            return value.Contains(expectedValue, StringComparison.Ordinal);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyElementContainsText was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyElementContainsText is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyElementContainsText.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyElementContainsText.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyElementContainsText.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyElementContainsText completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyElementContainsText.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyElementContainsText could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyElementContainsText could not complete the requested XML operation.", exception);
        }
    }
}