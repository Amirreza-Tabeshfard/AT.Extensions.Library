using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Creation.Create;

public static class CreateElementForApiResponseExtensions
    {
    public static XElement CreateElementForApiResponse(this object value, string elementName = "response")
        {
        return CreateElementForApiResponsePrivate(value, elementName);
    }

    public static XElement CreateElementForApiResponse(this XDocument value, string elementName = "response")
        {
        return CreateElementForApiResponsePrivate(value, elementName);
    }

    public static XElement CreateElementForApiResponse(this XElement value, string elementName = "response")
        {
        return CreateElementForApiResponsePrivate(value, elementName);
    }

    public static XElement CreateElementForApiResponse(this XNode value, string elementName = "response")
        {
        return CreateElementForApiResponsePrivate(value, elementName);
    }

    public static XElement CreateElementForApiResponse(this XContainer value, string elementName = "response")
        {
        return CreateElementForApiResponsePrivate(value, elementName);
    }

    public static XElement CreateElementForApiResponse(this XmlDocument value, string elementName = "response")
        {
        return CreateElementForApiResponsePrivate(value, elementName);
    }

    public static XElement CreateElementForApiResponse(this XmlElement value, string elementName = "response")
        {
        return CreateElementForApiResponsePrivate(value, elementName);
    }

    public static XElement CreateElementForApiResponse(this XmlNode value, string elementName = "response")
        {
        return CreateElementForApiResponsePrivate(value, elementName);
    }

    public static XElement CreateElementForApiResponse(this string value, string elementName = "response")
        {
        return CreateElementForApiResponsePrivate(value, elementName);
    }

    public static XElement CreateElementForApiResponse(this StringBuilder value, string elementName = "response")
        {
        return CreateElementForApiResponsePrivate(value, elementName);
    }

    public static XElement CreateElementForApiResponse(this char[] value, string elementName = "response")
        {
        return CreateElementForApiResponsePrivate(value, elementName);
    }

    public static XElement CreateElementForApiResponse(this byte[] value, string elementName = "response")
        {
        return CreateElementForApiResponsePrivate(value, elementName);
    }

    public static XElement CreateElementForApiResponse(this Stream value, string elementName = "response")
        {
        return CreateElementForApiResponsePrivate(value, elementName);
    }

    public static XElement CreateElementForApiResponse(this MemoryStream value, string elementName = "response")
        {
        return CreateElementForApiResponsePrivate(value, elementName);
    }

    public static XElement CreateElementForApiResponse(this TextReader value, string elementName = "response")
        {
        return CreateElementForApiResponsePrivate(value, elementName);
    }

    public static XElement CreateElementForApiResponse(this FileInfo value, string elementName = "response")
        {
        return CreateElementForApiResponsePrivate(value, elementName);
    }

    public static XElement CreateElementForApiResponse(this DirectoryInfo value, string elementName = "response")
        {
        return CreateElementForApiResponsePrivate(value, elementName);
    }

    public static XElement CreateElementForApiResponse(this Uri value, string elementName = "response")
        {
        return CreateElementForApiResponsePrivate(value, elementName);
    }

    public static XElement CreateElementForApiResponse(this HttpResponseMessage value, string elementName = "response")
        {
        return CreateElementForApiResponsePrivate(value, elementName);
    }

    public static XElement CreateElementForApiResponse(this HttpContent value, string elementName = "response")
        {
        return CreateElementForApiResponsePrivate(value, elementName);
    }

    public static XElement CreateElementForApiResponse(this JsonDocument value, string elementName = "response")
        {
        return CreateElementForApiResponsePrivate(value, elementName);
    }

    public static XElement CreateElementForApiResponse(this IEnumerable<XElement> value, string elementName = "response")
        {
        return CreateElementForApiResponsePrivate(value, elementName);
    }

    private static XElement CreateElementForApiResponsePrivate(object? __xmlSource, string elementName)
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
            throw new InvalidOperationException("A required argument for CreateElementForApiResponse was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to CreateElementForApiResponse is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for CreateElementForApiResponse.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for CreateElementForApiResponse.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during CreateElementForApiResponse.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before CreateElementForApiResponse completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by CreateElementForApiResponse.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation CreateElementForApiResponse could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("CreateElementForApiResponse could not complete the requested XML operation.", exception);
        }
    }
}