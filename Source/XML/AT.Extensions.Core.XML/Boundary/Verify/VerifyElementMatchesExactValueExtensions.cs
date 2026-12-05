using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyElementMatchesExactValueExtensions
    {
    public static bool VerifyElementMatchesExactValue(this XDocument source, string expectedValue)
        {
        return VerifyElementMatchesExactValuePrivate(source, expectedValue);
    }

    public static bool VerifyElementMatchesExactValue(this XElement source, string expectedValue)
        {
        return VerifyElementMatchesExactValuePrivate(source, expectedValue);
    }

    public static bool VerifyElementMatchesExactValue(this XNode source, string expectedValue)
        {
        return VerifyElementMatchesExactValuePrivate(source, expectedValue);
    }

    public static bool VerifyElementMatchesExactValue(this XContainer source, string expectedValue)
        {
        return VerifyElementMatchesExactValuePrivate(source, expectedValue);
    }

    public static bool VerifyElementMatchesExactValue(this XmlDocument source, string expectedValue)
        {
        return VerifyElementMatchesExactValuePrivate(source, expectedValue);
    }

    public static bool VerifyElementMatchesExactValue(this XmlElement source, string expectedValue)
        {
        return VerifyElementMatchesExactValuePrivate(source, expectedValue);
    }

    public static bool VerifyElementMatchesExactValue(this XmlNode source, string expectedValue)
        {
        return VerifyElementMatchesExactValuePrivate(source, expectedValue);
    }

    public static bool VerifyElementMatchesExactValue(this string source, string expectedValue)
        {
        return VerifyElementMatchesExactValuePrivate(source, expectedValue);
    }

    public static bool VerifyElementMatchesExactValue(this StringBuilder source, string expectedValue)
        {
        return VerifyElementMatchesExactValuePrivate(source, expectedValue);
    }

    public static bool VerifyElementMatchesExactValue(this char[] source, string expectedValue)
        {
        return VerifyElementMatchesExactValuePrivate(source, expectedValue);
    }

    public static bool VerifyElementMatchesExactValue(this byte[] source, string expectedValue)
        {
        return VerifyElementMatchesExactValuePrivate(source, expectedValue);
    }

    public static bool VerifyElementMatchesExactValue(this Stream source, string expectedValue)
        {
        return VerifyElementMatchesExactValuePrivate(source, expectedValue);
    }

    public static bool VerifyElementMatchesExactValue(this MemoryStream source, string expectedValue)
        {
        return VerifyElementMatchesExactValuePrivate(source, expectedValue);
    }

    public static bool VerifyElementMatchesExactValue(this TextReader source, string expectedValue)
        {
        return VerifyElementMatchesExactValuePrivate(source, expectedValue);
    }

    public static bool VerifyElementMatchesExactValue(this FileInfo source, string expectedValue)
        {
        return VerifyElementMatchesExactValuePrivate(source, expectedValue);
    }

    public static bool VerifyElementMatchesExactValue(this Uri source, string expectedValue)
        {
        return VerifyElementMatchesExactValuePrivate(source, expectedValue);
    }

    public static bool VerifyElementMatchesExactValue(this HttpResponseMessage source, string expectedValue)
        {
        return VerifyElementMatchesExactValuePrivate(source, expectedValue);
    }

    public static bool VerifyElementMatchesExactValue(this HttpContent source, string expectedValue)
        {
        return VerifyElementMatchesExactValuePrivate(source, expectedValue);
    }

    public static bool VerifyElementMatchesExactValue(this DirectoryInfo source, string expectedValue)
        {
        return VerifyElementMatchesExactValuePrivate(source, expectedValue);
    }

    public static bool VerifyElementMatchesExactValue(this JsonDocument source, string expectedValue)
        {
        return VerifyElementMatchesExactValuePrivate(source, expectedValue);
    }

    public static bool VerifyElementMatchesExactValue(this object source, string expectedValue)
        {
        return VerifyElementMatchesExactValuePrivate(source, expectedValue);
    }

    private static bool VerifyElementMatchesExactValuePrivate(object? __xmlSource, string expectedValue)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            return string.Equals(value, expectedValue, StringComparison.Ordinal);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyElementMatchesExactValue was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyElementMatchesExactValue is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyElementMatchesExactValue.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyElementMatchesExactValue.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyElementMatchesExactValue.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyElementMatchesExactValue completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyElementMatchesExactValue.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyElementMatchesExactValue could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyElementMatchesExactValue could not complete the requested XML operation.", exception);
        }
    }
}