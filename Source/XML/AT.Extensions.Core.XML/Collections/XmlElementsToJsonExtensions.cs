using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class XmlElementsToJsonExtensions
    {
    public static string XmlElementsToJson(this XDocument source)
        {
        return XmlElementsToJsonPrivate(source);
    }

    public static string XmlElementsToJson(this XElement source)
        {
        return XmlElementsToJsonPrivate(source);
    }

    public static string XmlElementsToJson(this XNode source)
        {
        return XmlElementsToJsonPrivate(source);
    }

    public static string XmlElementsToJson(this XContainer source)
        {
        return XmlElementsToJsonPrivate(source);
    }

    public static string XmlElementsToJson(this XmlDocument source)
        {
        return XmlElementsToJsonPrivate(source);
    }

    public static string XmlElementsToJson(this XmlElement source)
        {
        return XmlElementsToJsonPrivate(source);
    }

    public static string XmlElementsToJson(this XmlNode source)
        {
        return XmlElementsToJsonPrivate(source);
    }

    public static string XmlElementsToJson(this string source)
        {
        return XmlElementsToJsonPrivate(source);
    }

    public static string XmlElementsToJson(this StringBuilder source)
        {
        return XmlElementsToJsonPrivate(source);
    }

    public static string XmlElementsToJson(this char[] source)
        {
        return XmlElementsToJsonPrivate(source);
    }

    public static string XmlElementsToJson(this byte[] source)
        {
        return XmlElementsToJsonPrivate(source);
    }

    public static string XmlElementsToJson(this Stream source)
        {
        return XmlElementsToJsonPrivate(source);
    }

    public static string XmlElementsToJson(this MemoryStream source)
        {
        return XmlElementsToJsonPrivate(source);
    }

    public static string XmlElementsToJson(this TextReader source)
        {
        return XmlElementsToJsonPrivate(source);
    }

    public static string XmlElementsToJson(this FileInfo source)
        {
        return XmlElementsToJsonPrivate(source);
    }

    public static string XmlElementsToJson(this Uri source)
        {
        return XmlElementsToJsonPrivate(source);
    }

    public static string XmlElementsToJson(this HttpResponseMessage source)
        {
        return XmlElementsToJsonPrivate(source);
    }

    public static string XmlElementsToJson(this HttpContent source)
        {
        return XmlElementsToJsonPrivate(source);
    }

    public static string XmlElementsToJson(this DirectoryInfo source)
        {
        return XmlElementsToJsonPrivate(source);
    }

    public static string XmlElementsToJson(this JsonDocument source)
        {
        return XmlElementsToJsonPrivate(source);
    }

    public static string XmlElementsToJson(this object source)
        {
        return XmlElementsToJsonPrivate(source);
    }

    private static string XmlElementsToJsonPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for XmlElementsToJson was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to XmlElementsToJson is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for XmlElementsToJson.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for XmlElementsToJson.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during XmlElementsToJson.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before XmlElementsToJson completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by XmlElementsToJson.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation XmlElementsToJson could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("XmlElementsToJson could not complete the requested XML operation.", exception);
        }
    }
}