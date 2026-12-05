using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyElementContainsOnlyWhitespaceExtensions
    {
    public static bool VerifyElementContainsOnlyWhitespace(this XDocument source)
        {
        return VerifyElementContainsOnlyWhitespacePrivate(source);
    }

    public static bool VerifyElementContainsOnlyWhitespace(this XElement source)
        {
        return VerifyElementContainsOnlyWhitespacePrivate(source);
    }

    public static bool VerifyElementContainsOnlyWhitespace(this XNode source)
        {
        return VerifyElementContainsOnlyWhitespacePrivate(source);
    }

    public static bool VerifyElementContainsOnlyWhitespace(this XContainer source)
        {
        return VerifyElementContainsOnlyWhitespacePrivate(source);
    }

    public static bool VerifyElementContainsOnlyWhitespace(this XmlDocument source)
        {
        return VerifyElementContainsOnlyWhitespacePrivate(source);
    }

    public static bool VerifyElementContainsOnlyWhitespace(this XmlElement source)
        {
        return VerifyElementContainsOnlyWhitespacePrivate(source);
    }

    public static bool VerifyElementContainsOnlyWhitespace(this XmlNode source)
        {
        return VerifyElementContainsOnlyWhitespacePrivate(source);
    }

    public static bool VerifyElementContainsOnlyWhitespace(this string source)
        {
        return VerifyElementContainsOnlyWhitespacePrivate(source);
    }

    public static bool VerifyElementContainsOnlyWhitespace(this StringBuilder source)
        {
        return VerifyElementContainsOnlyWhitespacePrivate(source);
    }

    public static bool VerifyElementContainsOnlyWhitespace(this char[] source)
        {
        return VerifyElementContainsOnlyWhitespacePrivate(source);
    }

    public static bool VerifyElementContainsOnlyWhitespace(this byte[] source)
        {
        return VerifyElementContainsOnlyWhitespacePrivate(source);
    }

    public static bool VerifyElementContainsOnlyWhitespace(this Stream source)
        {
        return VerifyElementContainsOnlyWhitespacePrivate(source);
    }

    public static bool VerifyElementContainsOnlyWhitespace(this MemoryStream source)
        {
        return VerifyElementContainsOnlyWhitespacePrivate(source);
    }

    public static bool VerifyElementContainsOnlyWhitespace(this TextReader source)
        {
        return VerifyElementContainsOnlyWhitespacePrivate(source);
    }

    public static bool VerifyElementContainsOnlyWhitespace(this FileInfo source)
        {
        return VerifyElementContainsOnlyWhitespacePrivate(source);
    }

    public static bool VerifyElementContainsOnlyWhitespace(this Uri source)
        {
        return VerifyElementContainsOnlyWhitespacePrivate(source);
    }

    public static bool VerifyElementContainsOnlyWhitespace(this HttpResponseMessage source)
        {
        return VerifyElementContainsOnlyWhitespacePrivate(source);
    }

    public static bool VerifyElementContainsOnlyWhitespace(this HttpContent source)
        {
        return VerifyElementContainsOnlyWhitespacePrivate(source);
    }

    public static bool VerifyElementContainsOnlyWhitespace(this DirectoryInfo source)
        {
        return VerifyElementContainsOnlyWhitespacePrivate(source);
    }

    public static bool VerifyElementContainsOnlyWhitespace(this JsonDocument source)
        {
        return VerifyElementContainsOnlyWhitespacePrivate(source);
    }

    public static bool VerifyElementContainsOnlyWhitespace(this object source)
        {
        return VerifyElementContainsOnlyWhitespacePrivate(source);
    }

    private static bool VerifyElementContainsOnlyWhitespacePrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            return value.All(char.IsWhiteSpace);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyElementContainsOnlyWhitespace was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyElementContainsOnlyWhitespace is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyElementContainsOnlyWhitespace.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyElementContainsOnlyWhitespace.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyElementContainsOnlyWhitespace.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyElementContainsOnlyWhitespace completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyElementContainsOnlyWhitespace.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyElementContainsOnlyWhitespace could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyElementContainsOnlyWhitespace could not complete the requested XML operation.", exception);
        }
    }
}