using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Creation.Create;

public static class CreateElementFromObjectExtensions
    {
    public static XElement CreateElementFromObject(this object value, string elementName = "value")
        {
        return CreateElementFromObjectPrivate(value, elementName);
    }

    public static XElement CreateElementFromObject(this XDocument value, string elementName = "value")
        {
        return CreateElementFromObjectPrivate(value, elementName);
    }

    public static XElement CreateElementFromObject(this XElement value, string elementName = "value")
        {
        return CreateElementFromObjectPrivate(value, elementName);
    }

    public static XElement CreateElementFromObject(this XNode value, string elementName = "value")
        {
        return CreateElementFromObjectPrivate(value, elementName);
    }

    public static XElement CreateElementFromObject(this XContainer value, string elementName = "value")
        {
        return CreateElementFromObjectPrivate(value, elementName);
    }

    public static XElement CreateElementFromObject(this XmlDocument value, string elementName = "value")
        {
        return CreateElementFromObjectPrivate(value, elementName);
    }

    public static XElement CreateElementFromObject(this XmlElement value, string elementName = "value")
        {
        return CreateElementFromObjectPrivate(value, elementName);
    }

    public static XElement CreateElementFromObject(this XmlNode value, string elementName = "value")
        {
        return CreateElementFromObjectPrivate(value, elementName);
    }

    public static XElement CreateElementFromObject(this string value, string elementName = "value")
        {
        return CreateElementFromObjectPrivate(value, elementName);
    }

    public static XElement CreateElementFromObject(this StringBuilder value, string elementName = "value")
        {
        return CreateElementFromObjectPrivate(value, elementName);
    }

    public static XElement CreateElementFromObject(this char[] value, string elementName = "value")
        {
        return CreateElementFromObjectPrivate(value, elementName);
    }

    public static XElement CreateElementFromObject(this byte[] value, string elementName = "value")
        {
        return CreateElementFromObjectPrivate(value, elementName);
    }

    public static XElement CreateElementFromObject(this Stream value, string elementName = "value")
        {
        return CreateElementFromObjectPrivate(value, elementName);
    }

    public static XElement CreateElementFromObject(this MemoryStream value, string elementName = "value")
        {
        return CreateElementFromObjectPrivate(value, elementName);
    }

    public static XElement CreateElementFromObject(this TextReader value, string elementName = "value")
        {
        return CreateElementFromObjectPrivate(value, elementName);
    }

    public static XElement CreateElementFromObject(this FileInfo value, string elementName = "value")
        {
        return CreateElementFromObjectPrivate(value, elementName);
    }

    public static XElement CreateElementFromObject(this DirectoryInfo value, string elementName = "value")
        {
        return CreateElementFromObjectPrivate(value, elementName);
    }

    public static XElement CreateElementFromObject(this Uri value, string elementName = "value")
        {
        return CreateElementFromObjectPrivate(value, elementName);
    }

    public static XElement CreateElementFromObject(this HttpResponseMessage value, string elementName = "value")
        {
        return CreateElementFromObjectPrivate(value, elementName);
    }

    public static XElement CreateElementFromObject(this HttpContent value, string elementName = "value")
        {
        return CreateElementFromObjectPrivate(value, elementName);
    }

    public static XElement CreateElementFromObject(this JsonDocument value, string elementName = "value")
        {
        return CreateElementFromObjectPrivate(value, elementName);
    }

    public static XElement CreateElementFromObject(this IEnumerable<XElement> value, string elementName = "value")
        {
        return CreateElementFromObjectPrivate(value, elementName);
    }

    private static XElement CreateElementFromObjectPrivate(object? __xmlSource, string elementName)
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
            throw new InvalidOperationException("A required argument for CreateElementFromObject was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to CreateElementFromObject is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for CreateElementFromObject.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for CreateElementFromObject.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during CreateElementFromObject.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before CreateElementFromObject completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by CreateElementFromObject.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation CreateElementFromObject could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("CreateElementFromObject could not complete the requested XML operation.", exception);
        }
    }
}