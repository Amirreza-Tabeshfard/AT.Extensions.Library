using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Creation.Create;

public static class CreateElementWithSchemaExtensions
    {
    public static XElement CreateElementWithSchema(this string elementName, string value, XmlSchemaSet schemas)
        {
        return CreateElementWithSchemaPrivate(elementName, value, schemas);
    }

    public static XElement CreateElementWithSchema(this StringBuilder elementName, string value, XmlSchemaSet schemas)
        {
        return CreateElementWithSchemaPrivate(elementName, value, schemas);
    }

    public static XElement CreateElementWithSchema(this char[] elementName, string value, XmlSchemaSet schemas)
        {
        return CreateElementWithSchemaPrivate(elementName, value, schemas);
    }

    public static XElement CreateElementWithSchema(this byte[] elementName, string value, XmlSchemaSet schemas)
        {
        return CreateElementWithSchemaPrivate(elementName, value, schemas);
    }

    public static XElement CreateElementWithSchema(this XDocument elementName, string value, XmlSchemaSet schemas)
        {
        return CreateElementWithSchemaPrivate(elementName, value, schemas);
    }

    public static XElement CreateElementWithSchema(this XElement elementName, string value, XmlSchemaSet schemas)
        {
        return CreateElementWithSchemaPrivate(elementName, value, schemas);
    }

    public static XElement CreateElementWithSchema(this XmlDocument elementName, string value, XmlSchemaSet schemas)
        {
        return CreateElementWithSchemaPrivate(elementName, value, schemas);
    }

    public static XElement CreateElementWithSchema(this XmlNode elementName, string value, XmlSchemaSet schemas)
        {
        return CreateElementWithSchemaPrivate(elementName, value, schemas);
    }

    public static XElement CreateElementWithSchema(this Stream elementName, string value, XmlSchemaSet schemas)
        {
        return CreateElementWithSchemaPrivate(elementName, value, schemas);
    }

    public static XElement CreateElementWithSchema(this MemoryStream elementName, string value, XmlSchemaSet schemas)
        {
        return CreateElementWithSchemaPrivate(elementName, value, schemas);
    }

    public static XElement CreateElementWithSchema(this TextReader elementName, string value, XmlSchemaSet schemas)
        {
        return CreateElementWithSchemaPrivate(elementName, value, schemas);
    }

    public static XElement CreateElementWithSchema(this FileInfo elementName, string value, XmlSchemaSet schemas)
        {
        return CreateElementWithSchemaPrivate(elementName, value, schemas);
    }

    public static XElement CreateElementWithSchema(this Uri elementName, string value, XmlSchemaSet schemas)
        {
        return CreateElementWithSchemaPrivate(elementName, value, schemas);
    }

    public static XElement CreateElementWithSchema(this object elementName, string value, XmlSchemaSet schemas)
        {
        return CreateElementWithSchemaPrivate(elementName, value, schemas);
    }

    private static XElement CreateElementWithSchemaPrivate(object? __xmlSource, string value, XmlSchemaSet schemas)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var elementName = __xmlSource as string;
            if (elementName is null) elementName = XmlExtensionRuntime.ToXmlString(__xmlSource);
            if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("A non-empty value is required.", nameof(elementName));
            ArgumentNullException.ThrowIfNull(schemas);
            var element = new XElement(elementName, value);
            var errors = false;
            void MarkValidationError(Object? sender, ValidationEventArgs args)
                    {
            errors = true;
            }
            new XDocument(new XElement(element)).Validate(schemas, MarkValidationError, true);
            if (errors) throw new XmlSchemaValidationException("The generated element does not conform to the supplied XML schema.");
            return element;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for CreateElementWithSchema was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to CreateElementWithSchema is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for CreateElementWithSchema.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for CreateElementWithSchema.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during CreateElementWithSchema.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before CreateElementWithSchema completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by CreateElementWithSchema.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation CreateElementWithSchema could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("CreateElementWithSchema could not complete the requested XML operation.", exception);
        }
    }
}