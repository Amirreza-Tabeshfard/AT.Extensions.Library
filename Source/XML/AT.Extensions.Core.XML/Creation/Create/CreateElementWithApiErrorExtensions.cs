using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Creation.Create;

public static class CreateElementWithApiErrorExtensions
    {
    public static XElement CreateElementWithApiError(this object value, string elementName = "error")
        {
        return CreateElementWithApiErrorPrivate(value, elementName);
    }

    public static XElement CreateElementWithApiError(this XDocument value, string elementName = "error")
        {
        return CreateElementWithApiErrorPrivate(value, elementName);
    }

    public static XElement CreateElementWithApiError(this XElement value, string elementName = "error")
        {
        return CreateElementWithApiErrorPrivate(value, elementName);
    }

    public static XElement CreateElementWithApiError(this XNode value, string elementName = "error")
        {
        return CreateElementWithApiErrorPrivate(value, elementName);
    }

    public static XElement CreateElementWithApiError(this XContainer value, string elementName = "error")
        {
        return CreateElementWithApiErrorPrivate(value, elementName);
    }

    public static XElement CreateElementWithApiError(this XmlDocument value, string elementName = "error")
        {
        return CreateElementWithApiErrorPrivate(value, elementName);
    }

    public static XElement CreateElementWithApiError(this XmlElement value, string elementName = "error")
        {
        return CreateElementWithApiErrorPrivate(value, elementName);
    }

    public static XElement CreateElementWithApiError(this XmlNode value, string elementName = "error")
        {
        return CreateElementWithApiErrorPrivate(value, elementName);
    }

    public static XElement CreateElementWithApiError(this string value, string elementName = "error")
        {
        return CreateElementWithApiErrorPrivate(value, elementName);
    }

    public static XElement CreateElementWithApiError(this StringBuilder value, string elementName = "error")
        {
        return CreateElementWithApiErrorPrivate(value, elementName);
    }

    public static XElement CreateElementWithApiError(this char[] value, string elementName = "error")
        {
        return CreateElementWithApiErrorPrivate(value, elementName);
    }

    public static XElement CreateElementWithApiError(this byte[] value, string elementName = "error")
        {
        return CreateElementWithApiErrorPrivate(value, elementName);
    }

    public static XElement CreateElementWithApiError(this Stream value, string elementName = "error")
        {
        return CreateElementWithApiErrorPrivate(value, elementName);
    }

    public static XElement CreateElementWithApiError(this MemoryStream value, string elementName = "error")
        {
        return CreateElementWithApiErrorPrivate(value, elementName);
    }

    public static XElement CreateElementWithApiError(this TextReader value, string elementName = "error")
        {
        return CreateElementWithApiErrorPrivate(value, elementName);
    }

    public static XElement CreateElementWithApiError(this FileInfo value, string elementName = "error")
        {
        return CreateElementWithApiErrorPrivate(value, elementName);
    }

    public static XElement CreateElementWithApiError(this DirectoryInfo value, string elementName = "error")
        {
        return CreateElementWithApiErrorPrivate(value, elementName);
    }

    public static XElement CreateElementWithApiError(this Uri value, string elementName = "error")
        {
        return CreateElementWithApiErrorPrivate(value, elementName);
    }

    public static XElement CreateElementWithApiError(this HttpResponseMessage value, string elementName = "error")
        {
        return CreateElementWithApiErrorPrivate(value, elementName);
    }

    public static XElement CreateElementWithApiError(this HttpContent value, string elementName = "error")
        {
        return CreateElementWithApiErrorPrivate(value, elementName);
    }

    public static XElement CreateElementWithApiError(this JsonDocument value, string elementName = "error")
        {
        return CreateElementWithApiErrorPrivate(value, elementName);
    }

    public static XElement CreateElementWithApiError(this IEnumerable<XElement> value, string elementName = "error")
        {
        return CreateElementWithApiErrorPrivate(value, elementName);
    }

    private static XElement CreateElementWithApiErrorPrivate(object? __xmlSource, string elementName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var value = __xmlSource;
            ArgumentNullException.ThrowIfNull(value); if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("A non-empty value is required.", nameof(elementName)); return XmlExtensionRuntime.FromObject(value, elementName);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for CreateElementWithApiError was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to CreateElementWithApiError is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for CreateElementWithApiError.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for CreateElementWithApiError.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during CreateElementWithApiError.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before CreateElementWithApiError completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by CreateElementWithApiError.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation CreateElementWithApiError could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("CreateElementWithApiError could not complete the requested XML operation.", exception);
        }
    }
}