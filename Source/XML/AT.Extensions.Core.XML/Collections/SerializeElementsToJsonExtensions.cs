using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class SerializeElementsToJsonExtensions
    {
    public static string SerializeElementsToJson(this XDocument source)
        {
        return SerializeElementsToJsonPrivate(source);
    }

    public static string SerializeElementsToJson(this XElement source)
        {
        return SerializeElementsToJsonPrivate(source);
    }

    public static string SerializeElementsToJson(this XNode source)
        {
        return SerializeElementsToJsonPrivate(source);
    }

    public static string SerializeElementsToJson(this XContainer source)
        {
        return SerializeElementsToJsonPrivate(source);
    }

    public static string SerializeElementsToJson(this XmlDocument source)
        {
        return SerializeElementsToJsonPrivate(source);
    }

    public static string SerializeElementsToJson(this XmlElement source)
        {
        return SerializeElementsToJsonPrivate(source);
    }

    public static string SerializeElementsToJson(this XmlNode source)
        {
        return SerializeElementsToJsonPrivate(source);
    }

    public static string SerializeElementsToJson(this string source)
        {
        return SerializeElementsToJsonPrivate(source);
    }

    public static string SerializeElementsToJson(this StringBuilder source)
        {
        return SerializeElementsToJsonPrivate(source);
    }

    public static string SerializeElementsToJson(this char[] source)
        {
        return SerializeElementsToJsonPrivate(source);
    }

    public static string SerializeElementsToJson(this byte[] source)
        {
        return SerializeElementsToJsonPrivate(source);
    }

    public static string SerializeElementsToJson(this Stream source)
        {
        return SerializeElementsToJsonPrivate(source);
    }

    public static string SerializeElementsToJson(this MemoryStream source)
        {
        return SerializeElementsToJsonPrivate(source);
    }

    public static string SerializeElementsToJson(this TextReader source)
        {
        return SerializeElementsToJsonPrivate(source);
    }

    public static string SerializeElementsToJson(this FileInfo source)
        {
        return SerializeElementsToJsonPrivate(source);
    }

    public static string SerializeElementsToJson(this Uri source)
        {
        return SerializeElementsToJsonPrivate(source);
    }

    public static string SerializeElementsToJson(this HttpResponseMessage source)
        {
        return SerializeElementsToJsonPrivate(source);
    }

    public static string SerializeElementsToJson(this HttpContent source)
        {
        return SerializeElementsToJsonPrivate(source);
    }

    public static string SerializeElementsToJson(this DirectoryInfo source)
        {
        return SerializeElementsToJsonPrivate(source);
    }

    public static string SerializeElementsToJson(this JsonDocument source)
        {
        return SerializeElementsToJsonPrivate(source);
    }

    public static string SerializeElementsToJson(this object source)
        {
        return SerializeElementsToJsonPrivate(source);
    }

    private static string SerializeElementsToJsonPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var serializedElements = new List<Dictionary<String, Object?>>();
            foreach (var element in XmlExtensionRuntime.AllElements(source))
                    {
                var serializedAttributes = new Dictionary<String, String>();
                    foreach (var attribute in element.Attributes())
                serializedAttributes[attribute.Name.LocalName] = attribute.Value;

                var serializedElement = new Dictionary<String, Object?>
                        {
                    ["Name"] = element.Name.LocalName,
                    ["Value"] = element.Value,
                ["Attributes"] = serializedAttributes
                };
            serializedElements.Add(serializedElement);
            }
            return JsonSerializer.Serialize(serializedElements);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for SerializeElementsToJson was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to SerializeElementsToJson is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for SerializeElementsToJson.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for SerializeElementsToJson.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during SerializeElementsToJson.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before SerializeElementsToJson completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by SerializeElementsToJson.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation SerializeElementsToJson could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("SerializeElementsToJson could not complete the requested XML operation.", exception);
        }
    }
}