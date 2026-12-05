using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Parse;

public static class ParseElementFromJsonExtensions
    {
    public static JsonDocument ParseElementFromJson(this XDocument source, string elementName)
        {
        return ParseElementFromJsonPrivate(source, elementName);
    }

    public static JsonDocument ParseElementFromJson(this XElement source, string elementName)
        {
        return ParseElementFromJsonPrivate(source, elementName);
    }

    public static JsonDocument ParseElementFromJson(this XNode source, string elementName)
        {
        return ParseElementFromJsonPrivate(source, elementName);
    }

    public static JsonDocument ParseElementFromJson(this XContainer source, string elementName)
        {
        return ParseElementFromJsonPrivate(source, elementName);
    }

    public static JsonDocument ParseElementFromJson(this XmlDocument source, string elementName)
        {
        return ParseElementFromJsonPrivate(source, elementName);
    }

    public static JsonDocument ParseElementFromJson(this XmlElement source, string elementName)
        {
        return ParseElementFromJsonPrivate(source, elementName);
    }

    public static JsonDocument ParseElementFromJson(this XmlNode source, string elementName)
        {
        return ParseElementFromJsonPrivate(source, elementName);
    }

    public static JsonDocument ParseElementFromJson(this string source, string elementName)
        {
        return ParseElementFromJsonPrivate(source, elementName);
    }

    public static JsonDocument ParseElementFromJson(this StringBuilder source, string elementName)
        {
        return ParseElementFromJsonPrivate(source, elementName);
    }

    public static JsonDocument ParseElementFromJson(this char[] source, string elementName)
        {
        return ParseElementFromJsonPrivate(source, elementName);
    }

    public static JsonDocument ParseElementFromJson(this byte[] source, string elementName)
        {
        return ParseElementFromJsonPrivate(source, elementName);
    }

    public static JsonDocument ParseElementFromJson(this Stream source, string elementName)
        {
        return ParseElementFromJsonPrivate(source, elementName);
    }

    public static JsonDocument ParseElementFromJson(this MemoryStream source, string elementName)
        {
        return ParseElementFromJsonPrivate(source, elementName);
    }

    public static JsonDocument ParseElementFromJson(this TextReader source, string elementName)
        {
        return ParseElementFromJsonPrivate(source, elementName);
    }

    public static JsonDocument ParseElementFromJson(this FileInfo source, string elementName)
        {
        return ParseElementFromJsonPrivate(source, elementName);
    }

    public static JsonDocument ParseElementFromJson(this Uri source, string elementName)
        {
        return ParseElementFromJsonPrivate(source, elementName);
    }

    public static JsonDocument ParseElementFromJson(this HttpResponseMessage source, string elementName)
        {
        return ParseElementFromJsonPrivate(source, elementName);
    }

    public static JsonDocument ParseElementFromJson(this HttpContent source, string elementName)
        {
        return ParseElementFromJsonPrivate(source, elementName);
    }

    public static JsonDocument ParseElementFromJson(this DirectoryInfo source, string elementName)
        {
        return ParseElementFromJsonPrivate(source, elementName);
    }

    public static JsonDocument ParseElementFromJson(this JsonDocument source, string elementName)
        {
        return ParseElementFromJsonPrivate(source, elementName);
    }

    public static JsonDocument ParseElementFromJson(this object source, string elementName)
        {
        return ParseElementFromJsonPrivate(source, elementName);
    }

    private static JsonDocument ParseElementFromJsonPrivate(object? __xmlSource, string elementName)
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
            ArgumentNullException.ThrowIfNull(source);
            return JsonDocument.Parse(source.DescendantsAndSelf().FirstOrDefault(__LocalFunction0)?.Value ?? "{}");

            Boolean __LocalFunction0(XElement e)
                {
            return string.Equals(e.Name.LocalName, elementName, StringComparison.OrdinalIgnoreCase);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ParseElementFromJson was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ParseElementFromJson is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ParseElementFromJson.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ParseElementFromJson.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ParseElementFromJson.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ParseElementFromJson completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ParseElementFromJson.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ParseElementFromJson could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ParseElementFromJson could not complete the requested XML operation.", exception);
        }
    }
}