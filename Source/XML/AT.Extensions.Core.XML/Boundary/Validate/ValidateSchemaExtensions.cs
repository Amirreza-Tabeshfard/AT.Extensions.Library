using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateSchemaExtensions
    {
    public static bool ValidateSchema(this object source, XmlSchemaSet schemas)
        {
        return ValidateSchemaPrivate(source, schemas);
    }

    public static bool ValidateSchema(this XDocument source, XmlSchemaSet schemas)
        {
        return ValidateSchemaPrivate(source, schemas);
    }

    public static bool ValidateSchema(this XElement source, XmlSchemaSet schemas)
        {
        return ValidateSchemaPrivate(source, schemas);
    }

    public static bool ValidateSchema(this XNode source, XmlSchemaSet schemas)
        {
        return ValidateSchemaPrivate(source, schemas);
    }

    public static bool ValidateSchema(this XContainer source, XmlSchemaSet schemas)
        {
        return ValidateSchemaPrivate(source, schemas);
    }

    public static bool ValidateSchema(this XmlDocument source, XmlSchemaSet schemas)
        {
        return ValidateSchemaPrivate(source, schemas);
    }

    public static bool ValidateSchema(this XmlElement source, XmlSchemaSet schemas)
        {
        return ValidateSchemaPrivate(source, schemas);
    }

    public static bool ValidateSchema(this XmlNode source, XmlSchemaSet schemas)
        {
        return ValidateSchemaPrivate(source, schemas);
    }

    public static bool ValidateSchema(this string source, XmlSchemaSet schemas)
        {
        return ValidateSchemaPrivate(source, schemas);
    }

    public static bool ValidateSchema(this StringBuilder source, XmlSchemaSet schemas)
        {
        return ValidateSchemaPrivate(source, schemas);
    }

    public static bool ValidateSchema(this char[] source, XmlSchemaSet schemas)
        {
        return ValidateSchemaPrivate(source, schemas);
    }

    public static bool ValidateSchema(this byte[] source, XmlSchemaSet schemas)
        {
        return ValidateSchemaPrivate(source, schemas);
    }

    public static bool ValidateSchema(this Stream source, XmlSchemaSet schemas)
        {
        return ValidateSchemaPrivate(source, schemas);
    }

    public static bool ValidateSchema(this MemoryStream source, XmlSchemaSet schemas)
        {
        return ValidateSchemaPrivate(source, schemas);
    }

    public static bool ValidateSchema(this TextReader source, XmlSchemaSet schemas)
        {
        return ValidateSchemaPrivate(source, schemas);
    }

    public static bool ValidateSchema(this FileInfo source, XmlSchemaSet schemas)
        {
        return ValidateSchemaPrivate(source, schemas);
    }

    public static bool ValidateSchema(this DirectoryInfo source, XmlSchemaSet schemas)
        {
        return ValidateSchemaPrivate(source, schemas);
    }

    public static bool ValidateSchema(this Uri source, XmlSchemaSet schemas)
        {
        return ValidateSchemaPrivate(source, schemas);
    }

    public static bool ValidateSchema(this HttpResponseMessage source, XmlSchemaSet schemas)
        {
        return ValidateSchemaPrivate(source, schemas);
    }

    public static bool ValidateSchema(this HttpContent source, XmlSchemaSet schemas)
        {
        return ValidateSchemaPrivate(source, schemas);
    }

    public static bool ValidateSchema(this JsonDocument source, XmlSchemaSet schemas)
        {
        return ValidateSchemaPrivate(source, schemas);
    }

    public static bool ValidateSchema(this IEnumerable<XElement> source, XmlSchemaSet schemas)
        {
        return ValidateSchemaPrivate(source, schemas);
    }

    private static bool ValidateSchemaPrivate(object? __xmlSource, XmlSchemaSet schemas)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            var document = XmlExtensionRuntime.ToDocument(source);
            return XmlExtensionRuntime.ValidateSchema(document, schemas);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateSchema was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateSchema is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateSchema.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateSchema.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateSchema.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateSchema completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateSchema.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateSchema could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateSchema could not complete the requested XML operation.", exception);
        }
    }
}