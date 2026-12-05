using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateXmlHasDoctypeExtensions
    {
    public static bool ValidateXmlHasDoctype(this object source)
        {
        return ValidateXmlHasDoctypePrivate(source);
    }

    public static bool ValidateXmlHasDoctype(this XDocument source)
        {
        return ValidateXmlHasDoctypePrivate(source);
    }

    public static bool ValidateXmlHasDoctype(this XElement source)
        {
        return ValidateXmlHasDoctypePrivate(source);
    }

    public static bool ValidateXmlHasDoctype(this XNode source)
        {
        return ValidateXmlHasDoctypePrivate(source);
    }

    public static bool ValidateXmlHasDoctype(this XContainer source)
        {
        return ValidateXmlHasDoctypePrivate(source);
    }

    public static bool ValidateXmlHasDoctype(this XmlDocument source)
        {
        return ValidateXmlHasDoctypePrivate(source);
    }

    public static bool ValidateXmlHasDoctype(this XmlElement source)
        {
        return ValidateXmlHasDoctypePrivate(source);
    }

    public static bool ValidateXmlHasDoctype(this XmlNode source)
        {
        return ValidateXmlHasDoctypePrivate(source);
    }

    public static bool ValidateXmlHasDoctype(this string source)
        {
        return ValidateXmlHasDoctypePrivate(source);
    }

    public static bool ValidateXmlHasDoctype(this StringBuilder source)
        {
        return ValidateXmlHasDoctypePrivate(source);
    }

    public static bool ValidateXmlHasDoctype(this char[] source)
        {
        return ValidateXmlHasDoctypePrivate(source);
    }

    public static bool ValidateXmlHasDoctype(this byte[] source)
        {
        return ValidateXmlHasDoctypePrivate(source);
    }

    public static bool ValidateXmlHasDoctype(this Stream source)
        {
        return ValidateXmlHasDoctypePrivate(source);
    }

    public static bool ValidateXmlHasDoctype(this MemoryStream source)
        {
        return ValidateXmlHasDoctypePrivate(source);
    }

    public static bool ValidateXmlHasDoctype(this TextReader source)
        {
        return ValidateXmlHasDoctypePrivate(source);
    }

    public static bool ValidateXmlHasDoctype(this FileInfo source)
        {
        return ValidateXmlHasDoctypePrivate(source);
    }

    public static bool ValidateXmlHasDoctype(this DirectoryInfo source)
        {
        return ValidateXmlHasDoctypePrivate(source);
    }

    public static bool ValidateXmlHasDoctype(this Uri source)
        {
        return ValidateXmlHasDoctypePrivate(source);
    }

    public static bool ValidateXmlHasDoctype(this HttpResponseMessage source)
        {
        return ValidateXmlHasDoctypePrivate(source);
    }

    public static bool ValidateXmlHasDoctype(this HttpContent source)
        {
        return ValidateXmlHasDoctypePrivate(source);
    }

    public static bool ValidateXmlHasDoctype(this JsonDocument source)
        {
        return ValidateXmlHasDoctypePrivate(source);
    }

    public static bool ValidateXmlHasDoctype(this IEnumerable<XElement> source)
        {
        return ValidateXmlHasDoctypePrivate(source);
    }

    private static bool ValidateXmlHasDoctypePrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            var document = XmlExtensionRuntime.ToDocument(source);
            return document.DocumentType is not null;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateXmlHasDoctype was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateXmlHasDoctype is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateXmlHasDoctype.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateXmlHasDoctype.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateXmlHasDoctype.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateXmlHasDoctype completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateXmlHasDoctype.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateXmlHasDoctype could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateXmlHasDoctype could not complete the requested XML operation.", exception);
        }
    }
}