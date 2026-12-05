using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class GenerateElementsFromSchemaExtensions
    {
    public static IEnumerable<XElement> GenerateElementsFromSchema(this XDocument source)
        {
        return GenerateElementsFromSchemaPrivate(source);
    }

    public static IEnumerable<XElement> GenerateElementsFromSchema(this XElement source)
        {
        return GenerateElementsFromSchemaPrivate(source);
    }

    public static IEnumerable<XElement> GenerateElementsFromSchema(this XNode source)
        {
        return GenerateElementsFromSchemaPrivate(source);
    }

    public static IEnumerable<XElement> GenerateElementsFromSchema(this XContainer source)
        {
        return GenerateElementsFromSchemaPrivate(source);
    }

    public static IEnumerable<XElement> GenerateElementsFromSchema(this XmlDocument source)
        {
        return GenerateElementsFromSchemaPrivate(source);
    }

    public static IEnumerable<XElement> GenerateElementsFromSchema(this XmlElement source)
        {
        return GenerateElementsFromSchemaPrivate(source);
    }

    public static IEnumerable<XElement> GenerateElementsFromSchema(this XmlNode source)
        {
        return GenerateElementsFromSchemaPrivate(source);
    }

    public static IEnumerable<XElement> GenerateElementsFromSchema(this string source)
        {
        return GenerateElementsFromSchemaPrivate(source);
    }

    public static IEnumerable<XElement> GenerateElementsFromSchema(this StringBuilder source)
        {
        return GenerateElementsFromSchemaPrivate(source);
    }

    public static IEnumerable<XElement> GenerateElementsFromSchema(this char[] source)
        {
        return GenerateElementsFromSchemaPrivate(source);
    }

    public static IEnumerable<XElement> GenerateElementsFromSchema(this byte[] source)
        {
        return GenerateElementsFromSchemaPrivate(source);
    }

    public static IEnumerable<XElement> GenerateElementsFromSchema(this Stream source)
        {
        return GenerateElementsFromSchemaPrivate(source);
    }

    public static IEnumerable<XElement> GenerateElementsFromSchema(this MemoryStream source)
        {
        return GenerateElementsFromSchemaPrivate(source);
    }

    public static IEnumerable<XElement> GenerateElementsFromSchema(this TextReader source)
        {
        return GenerateElementsFromSchemaPrivate(source);
    }

    public static IEnumerable<XElement> GenerateElementsFromSchema(this FileInfo source)
        {
        return GenerateElementsFromSchemaPrivate(source);
    }

    public static IEnumerable<XElement> GenerateElementsFromSchema(this Uri source)
        {
        return GenerateElementsFromSchemaPrivate(source);
    }

    public static IEnumerable<XElement> GenerateElementsFromSchema(this HttpResponseMessage source)
        {
        return GenerateElementsFromSchemaPrivate(source);
    }

    public static IEnumerable<XElement> GenerateElementsFromSchema(this HttpContent source)
        {
        return GenerateElementsFromSchemaPrivate(source);
    }

    public static IEnumerable<XElement> GenerateElementsFromSchema(this DirectoryInfo source)
        {
        return GenerateElementsFromSchemaPrivate(source);
    }

    public static IEnumerable<XElement> GenerateElementsFromSchema(this JsonDocument source)
        {
        return GenerateElementsFromSchemaPrivate(source);
    }

    public static IEnumerable<XElement> GenerateElementsFromSchema(this object source)
        {
        return GenerateElementsFromSchemaPrivate(source);
    }

    private static IEnumerable<XElement> GenerateElementsFromSchemaPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for GenerateElementsFromSchema was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GenerateElementsFromSchema is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GenerateElementsFromSchema.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GenerateElementsFromSchema.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GenerateElementsFromSchema.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GenerateElementsFromSchema completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GenerateElementsFromSchema.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GenerateElementsFromSchema could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GenerateElementsFromSchema could not complete the requested XML operation.", exception);
        }
    }
}