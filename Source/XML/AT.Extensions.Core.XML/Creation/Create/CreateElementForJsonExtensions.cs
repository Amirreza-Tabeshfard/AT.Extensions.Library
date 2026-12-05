using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Creation.Create;

public static class CreateElementForJsonExtensions
    {
    public static XElement CreateElementForJson(this object value, string elementName = "value")
        {
        return CreateElementForJsonPrivate(value, elementName);
    }

    public static XElement CreateElementForJson(this XDocument value, string elementName = "value")
        {
        return CreateElementForJsonPrivate(value, elementName);
    }

    public static XElement CreateElementForJson(this XElement value, string elementName = "value")
        {
        return CreateElementForJsonPrivate(value, elementName);
    }

    public static XElement CreateElementForJson(this XNode value, string elementName = "value")
        {
        return CreateElementForJsonPrivate(value, elementName);
    }

    public static XElement CreateElementForJson(this XContainer value, string elementName = "value")
        {
        return CreateElementForJsonPrivate(value, elementName);
    }

    public static XElement CreateElementForJson(this XmlDocument value, string elementName = "value")
        {
        return CreateElementForJsonPrivate(value, elementName);
    }

    public static XElement CreateElementForJson(this XmlElement value, string elementName = "value")
        {
        return CreateElementForJsonPrivate(value, elementName);
    }

    public static XElement CreateElementForJson(this XmlNode value, string elementName = "value")
        {
        return CreateElementForJsonPrivate(value, elementName);
    }

    public static XElement CreateElementForJson(this string value, string elementName = "value")
        {
        return CreateElementForJsonPrivate(value, elementName);
    }

    public static XElement CreateElementForJson(this StringBuilder value, string elementName = "value")
        {
        return CreateElementForJsonPrivate(value, elementName);
    }

    public static XElement CreateElementForJson(this char[] value, string elementName = "value")
        {
        return CreateElementForJsonPrivate(value, elementName);
    }

    public static XElement CreateElementForJson(this byte[] value, string elementName = "value")
        {
        return CreateElementForJsonPrivate(value, elementName);
    }

    public static XElement CreateElementForJson(this Stream value, string elementName = "value")
        {
        return CreateElementForJsonPrivate(value, elementName);
    }

    public static XElement CreateElementForJson(this MemoryStream value, string elementName = "value")
        {
        return CreateElementForJsonPrivate(value, elementName);
    }

    public static XElement CreateElementForJson(this TextReader value, string elementName = "value")
        {
        return CreateElementForJsonPrivate(value, elementName);
    }

    public static XElement CreateElementForJson(this FileInfo value, string elementName = "value")
        {
        return CreateElementForJsonPrivate(value, elementName);
    }

    public static XElement CreateElementForJson(this DirectoryInfo value, string elementName = "value")
        {
        return CreateElementForJsonPrivate(value, elementName);
    }

    public static XElement CreateElementForJson(this Uri value, string elementName = "value")
        {
        return CreateElementForJsonPrivate(value, elementName);
    }

    public static XElement CreateElementForJson(this HttpResponseMessage value, string elementName = "value")
        {
        return CreateElementForJsonPrivate(value, elementName);
    }

    public static XElement CreateElementForJson(this HttpContent value, string elementName = "value")
        {
        return CreateElementForJsonPrivate(value, elementName);
    }

    public static XElement CreateElementForJson(this JsonDocument value, string elementName = "value")
        {
        return CreateElementForJsonPrivate(value, elementName);
    }

    public static XElement CreateElementForJson(this IEnumerable<XElement> value, string elementName = "value")
        {
        return CreateElementForJsonPrivate(value, elementName);
    }

    private static XElement CreateElementForJsonPrivate(object? __xmlSource, string elementName)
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
            throw new InvalidOperationException("A required argument for CreateElementForJson was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to CreateElementForJson is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for CreateElementForJson.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for CreateElementForJson.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during CreateElementForJson.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before CreateElementForJson completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by CreateElementForJson.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation CreateElementForJson could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("CreateElementForJson could not complete the requested XML operation.", exception);
        }
    }
}