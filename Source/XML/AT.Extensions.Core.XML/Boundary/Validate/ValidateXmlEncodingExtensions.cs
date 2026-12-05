using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateXmlEncodingExtensions
    {
    public static bool ValidateXmlEncoding(this object source)
        {
        return ValidateXmlEncodingPrivate(source);
    }

    public static bool ValidateXmlEncoding(this XDocument source)
        {
        return ValidateXmlEncodingPrivate(source);
    }

    public static bool ValidateXmlEncoding(this XElement source)
        {
        return ValidateXmlEncodingPrivate(source);
    }

    public static bool ValidateXmlEncoding(this XNode source)
        {
        return ValidateXmlEncodingPrivate(source);
    }

    public static bool ValidateXmlEncoding(this XContainer source)
        {
        return ValidateXmlEncodingPrivate(source);
    }

    public static bool ValidateXmlEncoding(this XmlDocument source)
        {
        return ValidateXmlEncodingPrivate(source);
    }

    public static bool ValidateXmlEncoding(this XmlElement source)
        {
        return ValidateXmlEncodingPrivate(source);
    }

    public static bool ValidateXmlEncoding(this XmlNode source)
        {
        return ValidateXmlEncodingPrivate(source);
    }

    public static bool ValidateXmlEncoding(this string source)
        {
        return ValidateXmlEncodingPrivate(source);
    }

    public static bool ValidateXmlEncoding(this StringBuilder source)
        {
        return ValidateXmlEncodingPrivate(source);
    }

    public static bool ValidateXmlEncoding(this char[] source)
        {
        return ValidateXmlEncodingPrivate(source);
    }

    public static bool ValidateXmlEncoding(this byte[] source)
        {
        return ValidateXmlEncodingPrivate(source);
    }

    public static bool ValidateXmlEncoding(this Stream source)
        {
        return ValidateXmlEncodingPrivate(source);
    }

    public static bool ValidateXmlEncoding(this MemoryStream source)
        {
        return ValidateXmlEncodingPrivate(source);
    }

    public static bool ValidateXmlEncoding(this TextReader source)
        {
        return ValidateXmlEncodingPrivate(source);
    }

    public static bool ValidateXmlEncoding(this FileInfo source)
        {
        return ValidateXmlEncodingPrivate(source);
    }

    public static bool ValidateXmlEncoding(this DirectoryInfo source)
        {
        return ValidateXmlEncodingPrivate(source);
    }

    public static bool ValidateXmlEncoding(this Uri source)
        {
        return ValidateXmlEncodingPrivate(source);
    }

    public static bool ValidateXmlEncoding(this HttpResponseMessage source)
        {
        return ValidateXmlEncodingPrivate(source);
    }

    public static bool ValidateXmlEncoding(this HttpContent source)
        {
        return ValidateXmlEncodingPrivate(source);
    }

    public static bool ValidateXmlEncoding(this JsonDocument source)
        {
        return ValidateXmlEncodingPrivate(source);
    }

    public static bool ValidateXmlEncoding(this IEnumerable<XElement> source)
        {
        return ValidateXmlEncodingPrivate(source);
    }

    private static bool ValidateXmlEncodingPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            var document = XmlExtensionRuntime.ToDocument(source);
            return document.Declaration?.Encoding is null || IsSupportedEncoding(document.Declaration.Encoding);

            static bool IsSupportedEncoding(string name)
                    {
                try { _ = Encoding.GetEncoding(name); return true; }
            catch (ArgumentException) { return false; }
            }

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateXmlEncoding was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateXmlEncoding is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateXmlEncoding.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateXmlEncoding.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateXmlEncoding.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateXmlEncoding completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateXmlEncoding.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateXmlEncoding could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateXmlEncoding could not complete the requested XML operation.", exception);
        }
    }
}