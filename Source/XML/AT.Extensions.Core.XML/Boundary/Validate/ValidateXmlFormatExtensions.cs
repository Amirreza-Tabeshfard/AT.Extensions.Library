using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateXmlFormatExtensions
    {
    public static bool ValidateXmlFormat(this object source)
        {
        return ValidateXmlFormatPrivate(source);
    }

    public static bool ValidateXmlFormat(this XDocument source)
        {
        return ValidateXmlFormatPrivate(source);
    }

    public static bool ValidateXmlFormat(this XElement source)
        {
        return ValidateXmlFormatPrivate(source);
    }

    public static bool ValidateXmlFormat(this XNode source)
        {
        return ValidateXmlFormatPrivate(source);
    }

    public static bool ValidateXmlFormat(this XContainer source)
        {
        return ValidateXmlFormatPrivate(source);
    }

    public static bool ValidateXmlFormat(this XmlDocument source)
        {
        return ValidateXmlFormatPrivate(source);
    }

    public static bool ValidateXmlFormat(this XmlElement source)
        {
        return ValidateXmlFormatPrivate(source);
    }

    public static bool ValidateXmlFormat(this XmlNode source)
        {
        return ValidateXmlFormatPrivate(source);
    }

    public static bool ValidateXmlFormat(this string source)
        {
        return ValidateXmlFormatPrivate(source);
    }

    public static bool ValidateXmlFormat(this StringBuilder source)
        {
        return ValidateXmlFormatPrivate(source);
    }

    public static bool ValidateXmlFormat(this char[] source)
        {
        return ValidateXmlFormatPrivate(source);
    }

    public static bool ValidateXmlFormat(this byte[] source)
        {
        return ValidateXmlFormatPrivate(source);
    }

    public static bool ValidateXmlFormat(this Stream source)
        {
        return ValidateXmlFormatPrivate(source);
    }

    public static bool ValidateXmlFormat(this MemoryStream source)
        {
        return ValidateXmlFormatPrivate(source);
    }

    public static bool ValidateXmlFormat(this TextReader source)
        {
        return ValidateXmlFormatPrivate(source);
    }

    public static bool ValidateXmlFormat(this FileInfo source)
        {
        return ValidateXmlFormatPrivate(source);
    }

    public static bool ValidateXmlFormat(this DirectoryInfo source)
        {
        return ValidateXmlFormatPrivate(source);
    }

    public static bool ValidateXmlFormat(this Uri source)
        {
        return ValidateXmlFormatPrivate(source);
    }

    public static bool ValidateXmlFormat(this HttpResponseMessage source)
        {
        return ValidateXmlFormatPrivate(source);
    }

    public static bool ValidateXmlFormat(this HttpContent source)
        {
        return ValidateXmlFormatPrivate(source);
    }

    public static bool ValidateXmlFormat(this JsonDocument source)
        {
        return ValidateXmlFormatPrivate(source);
    }

    public static bool ValidateXmlFormat(this IEnumerable<XElement> source)
        {
        return ValidateXmlFormatPrivate(source);
    }

    private static bool ValidateXmlFormatPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ValidateXmlFormat was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateXmlFormat is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateXmlFormat.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateXmlFormat.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateXmlFormat.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateXmlFormat completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateXmlFormat.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateXmlFormat could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateXmlFormat could not complete the requested XML operation.", exception);
        }
    }
}