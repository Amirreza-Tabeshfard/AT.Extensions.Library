using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Creation.Create;

public static class CreateElementIfNotExistExtensions
    {
    public static XElement CreateElementIfNotExist(this XDocument source, string elementName, string? value = null)
        {
        return CreateElementIfNotExistPrivate(source, elementName, value);
    }

    public static XElement CreateElementIfNotExist(this XElement source, string elementName, string? value = null)
        {
        return CreateElementIfNotExistPrivate(source, elementName, value);
    }

    public static XElement CreateElementIfNotExist(this XNode source, string elementName, string? value = null)
        {
        return CreateElementIfNotExistPrivate(source, elementName, value);
    }

    public static XElement CreateElementIfNotExist(this XContainer source, string elementName, string? value = null)
        {
        return CreateElementIfNotExistPrivate(source, elementName, value);
    }

    public static XElement CreateElementIfNotExist(this XmlDocument source, string elementName, string? value = null)
        {
        return CreateElementIfNotExistPrivate(source, elementName, value);
    }

    public static XElement CreateElementIfNotExist(this XmlElement source, string elementName, string? value = null)
        {
        return CreateElementIfNotExistPrivate(source, elementName, value);
    }

    public static XElement CreateElementIfNotExist(this XmlNode source, string elementName, string? value = null)
        {
        return CreateElementIfNotExistPrivate(source, elementName, value);
    }

    public static XElement CreateElementIfNotExist(this string source, string elementName, string? value = null)
        {
        return CreateElementIfNotExistPrivate(source, elementName, value);
    }

    public static XElement CreateElementIfNotExist(this StringBuilder source, string elementName, string? value = null)
        {
        return CreateElementIfNotExistPrivate(source, elementName, value);
    }

    public static XElement CreateElementIfNotExist(this char[] source, string elementName, string? value = null)
        {
        return CreateElementIfNotExistPrivate(source, elementName, value);
    }

    public static XElement CreateElementIfNotExist(this byte[] source, string elementName, string? value = null)
        {
        return CreateElementIfNotExistPrivate(source, elementName, value);
    }

    public static XElement CreateElementIfNotExist(this Stream source, string elementName, string? value = null)
        {
        return CreateElementIfNotExistPrivate(source, elementName, value);
    }

    public static XElement CreateElementIfNotExist(this MemoryStream source, string elementName, string? value = null)
        {
        return CreateElementIfNotExistPrivate(source, elementName, value);
    }

    public static XElement CreateElementIfNotExist(this TextReader source, string elementName, string? value = null)
        {
        return CreateElementIfNotExistPrivate(source, elementName, value);
    }

    public static XElement CreateElementIfNotExist(this FileInfo source, string elementName, string? value = null)
        {
        return CreateElementIfNotExistPrivate(source, elementName, value);
    }

    public static XElement CreateElementIfNotExist(this Uri source, string elementName, string? value = null)
        {
        return CreateElementIfNotExistPrivate(source, elementName, value);
    }

    public static XElement CreateElementIfNotExist(this HttpResponseMessage source, string elementName, string? value = null)
        {
        return CreateElementIfNotExistPrivate(source, elementName, value);
    }

    public static XElement CreateElementIfNotExist(this HttpContent source, string elementName, string? value = null)
        {
        return CreateElementIfNotExistPrivate(source, elementName, value);
    }

    public static XElement CreateElementIfNotExist(this DirectoryInfo source, string elementName, string? value = null)
        {
        return CreateElementIfNotExistPrivate(source, elementName, value);
    }

    public static XElement CreateElementIfNotExist(this JsonDocument source, string elementName, string? value = null)
        {
        return CreateElementIfNotExistPrivate(source, elementName, value);
    }

    public static XElement CreateElementIfNotExist(this object source, string elementName, string? value = null)
        {
        return CreateElementIfNotExistPrivate(source, elementName, value);
    }

    private static XElement CreateElementIfNotExistPrivate(object? __xmlSource, string elementName, string? value)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XElement;
            if (source is null)
                {
                var __document = XmlExtensionRuntime.ToDocument(__xmlSource);
                source = __document.Root;
                if (source is null) throw new InvalidOperationException("The XML input does not contain a root element.");
            }
            ArgumentNullException.ThrowIfNull(source); if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("A non-empty value is required.", nameof(elementName)); var existing = source.Elements().FirstOrDefault(__LocalFunction0); if (existing is not null) return existing; var created = new XElement(source.Name.Namespace + elementName, value); source.Add(created); return created;

            Boolean __LocalFunction0(XElement e)
                {
            return e.Name.LocalName == elementName;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for CreateElementIfNotExist was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to CreateElementIfNotExist is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for CreateElementIfNotExist.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for CreateElementIfNotExist.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during CreateElementIfNotExist.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before CreateElementIfNotExist completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by CreateElementIfNotExist.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation CreateElementIfNotExist could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("CreateElementIfNotExist could not complete the requested XML operation.", exception);
        }
    }
}