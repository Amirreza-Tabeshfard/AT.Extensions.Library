using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyElementHasSpecificLengthExtensions
    {
    public static bool VerifyElementHasSpecificLength(this XDocument source, int expectedLength)
        {
        return VerifyElementHasSpecificLengthPrivate(source, expectedLength);
    }

    public static bool VerifyElementHasSpecificLength(this XElement source, int expectedLength)
        {
        return VerifyElementHasSpecificLengthPrivate(source, expectedLength);
    }

    public static bool VerifyElementHasSpecificLength(this XNode source, int expectedLength)
        {
        return VerifyElementHasSpecificLengthPrivate(source, expectedLength);
    }

    public static bool VerifyElementHasSpecificLength(this XContainer source, int expectedLength)
        {
        return VerifyElementHasSpecificLengthPrivate(source, expectedLength);
    }

    public static bool VerifyElementHasSpecificLength(this XmlDocument source, int expectedLength)
        {
        return VerifyElementHasSpecificLengthPrivate(source, expectedLength);
    }

    public static bool VerifyElementHasSpecificLength(this XmlElement source, int expectedLength)
        {
        return VerifyElementHasSpecificLengthPrivate(source, expectedLength);
    }

    public static bool VerifyElementHasSpecificLength(this XmlNode source, int expectedLength)
        {
        return VerifyElementHasSpecificLengthPrivate(source, expectedLength);
    }

    public static bool VerifyElementHasSpecificLength(this string source, int expectedLength)
        {
        return VerifyElementHasSpecificLengthPrivate(source, expectedLength);
    }

    public static bool VerifyElementHasSpecificLength(this StringBuilder source, int expectedLength)
        {
        return VerifyElementHasSpecificLengthPrivate(source, expectedLength);
    }

    public static bool VerifyElementHasSpecificLength(this char[] source, int expectedLength)
        {
        return VerifyElementHasSpecificLengthPrivate(source, expectedLength);
    }

    public static bool VerifyElementHasSpecificLength(this byte[] source, int expectedLength)
        {
        return VerifyElementHasSpecificLengthPrivate(source, expectedLength);
    }

    public static bool VerifyElementHasSpecificLength(this Stream source, int expectedLength)
        {
        return VerifyElementHasSpecificLengthPrivate(source, expectedLength);
    }

    public static bool VerifyElementHasSpecificLength(this MemoryStream source, int expectedLength)
        {
        return VerifyElementHasSpecificLengthPrivate(source, expectedLength);
    }

    public static bool VerifyElementHasSpecificLength(this TextReader source, int expectedLength)
        {
        return VerifyElementHasSpecificLengthPrivate(source, expectedLength);
    }

    public static bool VerifyElementHasSpecificLength(this FileInfo source, int expectedLength)
        {
        return VerifyElementHasSpecificLengthPrivate(source, expectedLength);
    }

    public static bool VerifyElementHasSpecificLength(this Uri source, int expectedLength)
        {
        return VerifyElementHasSpecificLengthPrivate(source, expectedLength);
    }

    public static bool VerifyElementHasSpecificLength(this HttpResponseMessage source, int expectedLength)
        {
        return VerifyElementHasSpecificLengthPrivate(source, expectedLength);
    }

    public static bool VerifyElementHasSpecificLength(this HttpContent source, int expectedLength)
        {
        return VerifyElementHasSpecificLengthPrivate(source, expectedLength);
    }

    public static bool VerifyElementHasSpecificLength(this DirectoryInfo source, int expectedLength)
        {
        return VerifyElementHasSpecificLengthPrivate(source, expectedLength);
    }

    public static bool VerifyElementHasSpecificLength(this JsonDocument source, int expectedLength)
        {
        return VerifyElementHasSpecificLengthPrivate(source, expectedLength);
    }

    public static bool VerifyElementHasSpecificLength(this object source, int expectedLength)
        {
        return VerifyElementHasSpecificLengthPrivate(source, expectedLength);
    }

    private static bool VerifyElementHasSpecificLengthPrivate(object? __xmlSource, int expectedLength)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            return value.Length == expectedLength;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyElementHasSpecificLength was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyElementHasSpecificLength is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyElementHasSpecificLength.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyElementHasSpecificLength.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyElementHasSpecificLength.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyElementHasSpecificLength completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyElementHasSpecificLength.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyElementHasSpecificLength could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyElementHasSpecificLength could not complete the requested XML operation.", exception);
        }
    }
}