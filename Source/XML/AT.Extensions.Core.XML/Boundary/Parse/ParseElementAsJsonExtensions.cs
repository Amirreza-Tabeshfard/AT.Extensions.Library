using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Parse;

public static class ParseElementAsJsonExtensions
    {
    public static JsonDocument ParseElementAsJson(this XDocument source, string elementName)
        {
        return ParseElementAsJsonPrivate(source, elementName);
    }

    public static JsonDocument ParseElementAsJson(this XElement source, string elementName)
        {
        return ParseElementAsJsonPrivate(source, elementName);
    }

    public static JsonDocument ParseElementAsJson(this XNode source, string elementName)
        {
        return ParseElementAsJsonPrivate(source, elementName);
    }

    public static JsonDocument ParseElementAsJson(this XContainer source, string elementName)
        {
        return ParseElementAsJsonPrivate(source, elementName);
    }

    public static JsonDocument ParseElementAsJson(this XmlDocument source, string elementName)
        {
        return ParseElementAsJsonPrivate(source, elementName);
    }

    public static JsonDocument ParseElementAsJson(this XmlElement source, string elementName)
        {
        return ParseElementAsJsonPrivate(source, elementName);
    }

    public static JsonDocument ParseElementAsJson(this XmlNode source, string elementName)
        {
        return ParseElementAsJsonPrivate(source, elementName);
    }

    public static JsonDocument ParseElementAsJson(this string source, string elementName)
        {
        return ParseElementAsJsonPrivate(source, elementName);
    }

    public static JsonDocument ParseElementAsJson(this StringBuilder source, string elementName)
        {
        return ParseElementAsJsonPrivate(source, elementName);
    }

    public static JsonDocument ParseElementAsJson(this char[] source, string elementName)
        {
        return ParseElementAsJsonPrivate(source, elementName);
    }

    public static JsonDocument ParseElementAsJson(this byte[] source, string elementName)
        {
        return ParseElementAsJsonPrivate(source, elementName);
    }

    public static JsonDocument ParseElementAsJson(this Stream source, string elementName)
        {
        return ParseElementAsJsonPrivate(source, elementName);
    }

    public static JsonDocument ParseElementAsJson(this MemoryStream source, string elementName)
        {
        return ParseElementAsJsonPrivate(source, elementName);
    }

    public static JsonDocument ParseElementAsJson(this TextReader source, string elementName)
        {
        return ParseElementAsJsonPrivate(source, elementName);
    }

    public static JsonDocument ParseElementAsJson(this FileInfo source, string elementName)
        {
        return ParseElementAsJsonPrivate(source, elementName);
    }

    public static JsonDocument ParseElementAsJson(this Uri source, string elementName)
        {
        return ParseElementAsJsonPrivate(source, elementName);
    }

    public static JsonDocument ParseElementAsJson(this HttpResponseMessage source, string elementName)
        {
        return ParseElementAsJsonPrivate(source, elementName);
    }

    public static JsonDocument ParseElementAsJson(this HttpContent source, string elementName)
        {
        return ParseElementAsJsonPrivate(source, elementName);
    }

    public static JsonDocument ParseElementAsJson(this DirectoryInfo source, string elementName)
        {
        return ParseElementAsJsonPrivate(source, elementName);
    }

    public static JsonDocument ParseElementAsJson(this JsonDocument source, string elementName)
        {
        return ParseElementAsJsonPrivate(source, elementName);
    }

    public static JsonDocument ParseElementAsJson(this object source, string elementName)
        {
        return ParseElementAsJsonPrivate(source, elementName);
    }

    private static JsonDocument ParseElementAsJsonPrivate(object? __xmlSource, string elementName)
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
            throw new InvalidOperationException("A required argument for ParseElementAsJson was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ParseElementAsJson is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ParseElementAsJson.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ParseElementAsJson.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ParseElementAsJson.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ParseElementAsJson completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ParseElementAsJson.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ParseElementAsJson could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ParseElementAsJson could not complete the requested XML operation.", exception);
        }
    }
}