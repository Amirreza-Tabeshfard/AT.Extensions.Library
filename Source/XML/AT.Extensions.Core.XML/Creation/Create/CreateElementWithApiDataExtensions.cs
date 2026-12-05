using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Creation.Create;

public static class CreateElementWithApiDataExtensions
    {
    public static XElement CreateElementWithApiData(this object value, string elementName = "data")
        {
        return CreateElementWithApiDataPrivate(value, elementName);
    }

    public static XElement CreateElementWithApiData(this XDocument value, string elementName = "data")
        {
        return CreateElementWithApiDataPrivate(value, elementName);
    }

    public static XElement CreateElementWithApiData(this XElement value, string elementName = "data")
        {
        return CreateElementWithApiDataPrivate(value, elementName);
    }

    public static XElement CreateElementWithApiData(this XNode value, string elementName = "data")
        {
        return CreateElementWithApiDataPrivate(value, elementName);
    }

    public static XElement CreateElementWithApiData(this XContainer value, string elementName = "data")
        {
        return CreateElementWithApiDataPrivate(value, elementName);
    }

    public static XElement CreateElementWithApiData(this XmlDocument value, string elementName = "data")
        {
        return CreateElementWithApiDataPrivate(value, elementName);
    }

    public static XElement CreateElementWithApiData(this XmlElement value, string elementName = "data")
        {
        return CreateElementWithApiDataPrivate(value, elementName);
    }

    public static XElement CreateElementWithApiData(this XmlNode value, string elementName = "data")
        {
        return CreateElementWithApiDataPrivate(value, elementName);
    }

    public static XElement CreateElementWithApiData(this string value, string elementName = "data")
        {
        return CreateElementWithApiDataPrivate(value, elementName);
    }

    public static XElement CreateElementWithApiData(this StringBuilder value, string elementName = "data")
        {
        return CreateElementWithApiDataPrivate(value, elementName);
    }

    public static XElement CreateElementWithApiData(this char[] value, string elementName = "data")
        {
        return CreateElementWithApiDataPrivate(value, elementName);
    }

    public static XElement CreateElementWithApiData(this byte[] value, string elementName = "data")
        {
        return CreateElementWithApiDataPrivate(value, elementName);
    }

    public static XElement CreateElementWithApiData(this Stream value, string elementName = "data")
        {
        return CreateElementWithApiDataPrivate(value, elementName);
    }

    public static XElement CreateElementWithApiData(this MemoryStream value, string elementName = "data")
        {
        return CreateElementWithApiDataPrivate(value, elementName);
    }

    public static XElement CreateElementWithApiData(this TextReader value, string elementName = "data")
        {
        return CreateElementWithApiDataPrivate(value, elementName);
    }

    public static XElement CreateElementWithApiData(this FileInfo value, string elementName = "data")
        {
        return CreateElementWithApiDataPrivate(value, elementName);
    }

    public static XElement CreateElementWithApiData(this DirectoryInfo value, string elementName = "data")
        {
        return CreateElementWithApiDataPrivate(value, elementName);
    }

    public static XElement CreateElementWithApiData(this Uri value, string elementName = "data")
        {
        return CreateElementWithApiDataPrivate(value, elementName);
    }

    public static XElement CreateElementWithApiData(this HttpResponseMessage value, string elementName = "data")
        {
        return CreateElementWithApiDataPrivate(value, elementName);
    }

    public static XElement CreateElementWithApiData(this HttpContent value, string elementName = "data")
        {
        return CreateElementWithApiDataPrivate(value, elementName);
    }

    public static XElement CreateElementWithApiData(this JsonDocument value, string elementName = "data")
        {
        return CreateElementWithApiDataPrivate(value, elementName);
    }

    public static XElement CreateElementWithApiData(this IEnumerable<XElement> value, string elementName = "data")
        {
        return CreateElementWithApiDataPrivate(value, elementName);
    }

    private static XElement CreateElementWithApiDataPrivate(object? __xmlSource, string elementName)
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
            throw new InvalidOperationException("A required argument for CreateElementWithApiData was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to CreateElementWithApiData is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for CreateElementWithApiData.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for CreateElementWithApiData.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during CreateElementWithApiData.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before CreateElementWithApiData completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by CreateElementWithApiData.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation CreateElementWithApiData could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("CreateElementWithApiData could not complete the requested XML operation.", exception);
        }
    }
}