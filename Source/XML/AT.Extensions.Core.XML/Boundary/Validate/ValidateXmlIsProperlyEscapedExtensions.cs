using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateXmlIsProperlyEscapedExtensions
    {
    public static bool ValidateXmlIsProperlyEscaped(this object source)
        {
        return ValidateXmlIsProperlyEscapedPrivate(source);
    }

    public static bool ValidateXmlIsProperlyEscaped(this XDocument source)
        {
        return ValidateXmlIsProperlyEscapedPrivate(source);
    }

    public static bool ValidateXmlIsProperlyEscaped(this XElement source)
        {
        return ValidateXmlIsProperlyEscapedPrivate(source);
    }

    public static bool ValidateXmlIsProperlyEscaped(this XNode source)
        {
        return ValidateXmlIsProperlyEscapedPrivate(source);
    }

    public static bool ValidateXmlIsProperlyEscaped(this XContainer source)
        {
        return ValidateXmlIsProperlyEscapedPrivate(source);
    }

    public static bool ValidateXmlIsProperlyEscaped(this XmlDocument source)
        {
        return ValidateXmlIsProperlyEscapedPrivate(source);
    }

    public static bool ValidateXmlIsProperlyEscaped(this XmlElement source)
        {
        return ValidateXmlIsProperlyEscapedPrivate(source);
    }

    public static bool ValidateXmlIsProperlyEscaped(this XmlNode source)
        {
        return ValidateXmlIsProperlyEscapedPrivate(source);
    }

    public static bool ValidateXmlIsProperlyEscaped(this string source)
        {
        return ValidateXmlIsProperlyEscapedPrivate(source);
    }

    public static bool ValidateXmlIsProperlyEscaped(this StringBuilder source)
        {
        return ValidateXmlIsProperlyEscapedPrivate(source);
    }

    public static bool ValidateXmlIsProperlyEscaped(this char[] source)
        {
        return ValidateXmlIsProperlyEscapedPrivate(source);
    }

    public static bool ValidateXmlIsProperlyEscaped(this byte[] source)
        {
        return ValidateXmlIsProperlyEscapedPrivate(source);
    }

    public static bool ValidateXmlIsProperlyEscaped(this Stream source)
        {
        return ValidateXmlIsProperlyEscapedPrivate(source);
    }

    public static bool ValidateXmlIsProperlyEscaped(this MemoryStream source)
        {
        return ValidateXmlIsProperlyEscapedPrivate(source);
    }

    public static bool ValidateXmlIsProperlyEscaped(this TextReader source)
        {
        return ValidateXmlIsProperlyEscapedPrivate(source);
    }

    public static bool ValidateXmlIsProperlyEscaped(this FileInfo source)
        {
        return ValidateXmlIsProperlyEscapedPrivate(source);
    }

    public static bool ValidateXmlIsProperlyEscaped(this DirectoryInfo source)
        {
        return ValidateXmlIsProperlyEscapedPrivate(source);
    }

    public static bool ValidateXmlIsProperlyEscaped(this Uri source)
        {
        return ValidateXmlIsProperlyEscapedPrivate(source);
    }

    public static bool ValidateXmlIsProperlyEscaped(this HttpResponseMessage source)
        {
        return ValidateXmlIsProperlyEscapedPrivate(source);
    }

    public static bool ValidateXmlIsProperlyEscaped(this HttpContent source)
        {
        return ValidateXmlIsProperlyEscapedPrivate(source);
    }

    public static bool ValidateXmlIsProperlyEscaped(this JsonDocument source)
        {
        return ValidateXmlIsProperlyEscapedPrivate(source);
    }

    public static bool ValidateXmlIsProperlyEscaped(this IEnumerable<XElement> source)
        {
        return ValidateXmlIsProperlyEscapedPrivate(source);
    }

    private static bool ValidateXmlIsProperlyEscapedPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            try { _ = XmlExtensionRuntime.ToDocument(source); return true; }
            catch (Exception ex) when (ex is XmlException or InvalidOperationException or ArgumentException) { return false; }

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateXmlIsProperlyEscaped was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateXmlIsProperlyEscaped is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateXmlIsProperlyEscaped.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateXmlIsProperlyEscaped.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateXmlIsProperlyEscaped.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateXmlIsProperlyEscaped completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateXmlIsProperlyEscaped.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateXmlIsProperlyEscaped could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateXmlIsProperlyEscaped could not complete the requested XML operation.", exception);
        }
    }
}