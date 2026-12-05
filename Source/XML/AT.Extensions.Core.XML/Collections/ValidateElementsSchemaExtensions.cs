using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ValidateElementsSchemaExtensions
    {
    public static IEnumerable<XElement> ValidateElementsSchema(this XDocument source)
        {
        return ValidateElementsSchemaPrivate(source);
    }

    public static IEnumerable<XElement> ValidateElementsSchema(this XElement source)
        {
        return ValidateElementsSchemaPrivate(source);
    }

    public static IEnumerable<XElement> ValidateElementsSchema(this XNode source)
        {
        return ValidateElementsSchemaPrivate(source);
    }

    public static IEnumerable<XElement> ValidateElementsSchema(this XContainer source)
        {
        return ValidateElementsSchemaPrivate(source);
    }

    public static IEnumerable<XElement> ValidateElementsSchema(this XmlDocument source)
        {
        return ValidateElementsSchemaPrivate(source);
    }

    public static IEnumerable<XElement> ValidateElementsSchema(this XmlElement source)
        {
        return ValidateElementsSchemaPrivate(source);
    }

    public static IEnumerable<XElement> ValidateElementsSchema(this XmlNode source)
        {
        return ValidateElementsSchemaPrivate(source);
    }

    public static IEnumerable<XElement> ValidateElementsSchema(this string source)
        {
        return ValidateElementsSchemaPrivate(source);
    }

    public static IEnumerable<XElement> ValidateElementsSchema(this StringBuilder source)
        {
        return ValidateElementsSchemaPrivate(source);
    }

    public static IEnumerable<XElement> ValidateElementsSchema(this char[] source)
        {
        return ValidateElementsSchemaPrivate(source);
    }

    public static IEnumerable<XElement> ValidateElementsSchema(this byte[] source)
        {
        return ValidateElementsSchemaPrivate(source);
    }

    public static IEnumerable<XElement> ValidateElementsSchema(this Stream source)
        {
        return ValidateElementsSchemaPrivate(source);
    }

    public static IEnumerable<XElement> ValidateElementsSchema(this MemoryStream source)
        {
        return ValidateElementsSchemaPrivate(source);
    }

    public static IEnumerable<XElement> ValidateElementsSchema(this TextReader source)
        {
        return ValidateElementsSchemaPrivate(source);
    }

    public static IEnumerable<XElement> ValidateElementsSchema(this FileInfo source)
        {
        return ValidateElementsSchemaPrivate(source);
    }

    public static IEnumerable<XElement> ValidateElementsSchema(this Uri source)
        {
        return ValidateElementsSchemaPrivate(source);
    }

    public static IEnumerable<XElement> ValidateElementsSchema(this HttpResponseMessage source)
        {
        return ValidateElementsSchemaPrivate(source);
    }

    public static IEnumerable<XElement> ValidateElementsSchema(this HttpContent source)
        {
        return ValidateElementsSchemaPrivate(source);
    }

    public static IEnumerable<XElement> ValidateElementsSchema(this DirectoryInfo source)
        {
        return ValidateElementsSchemaPrivate(source);
    }

    public static IEnumerable<XElement> ValidateElementsSchema(this JsonDocument source)
        {
        return ValidateElementsSchemaPrivate(source);
    }

    public static IEnumerable<XElement> ValidateElementsSchema(this object source)
        {
        return ValidateElementsSchemaPrivate(source);
    }

    private static IEnumerable<XElement> ValidateElementsSchemaPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateElementsSchema was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateElementsSchema is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateElementsSchema.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateElementsSchema.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateElementsSchema.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateElementsSchema completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateElementsSchema.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateElementsSchema could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateElementsSchema could not complete the requested XML operation.", exception);
        }
    }
}