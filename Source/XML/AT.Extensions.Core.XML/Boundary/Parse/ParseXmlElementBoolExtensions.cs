using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Parse;

public static class ParseXmlElementBoolExtensions
    {
    public static bool? ParseXmlElementBool(this XDocument source, string elementName)
        {
        return ParseXmlElementBoolPrivate(source, elementName);
    }

    public static bool? ParseXmlElementBool(this XElement source, string elementName)
        {
        return ParseXmlElementBoolPrivate(source, elementName);
    }

    public static bool? ParseXmlElementBool(this XNode source, string elementName)
        {
        return ParseXmlElementBoolPrivate(source, elementName);
    }

    public static bool? ParseXmlElementBool(this XContainer source, string elementName)
        {
        return ParseXmlElementBoolPrivate(source, elementName);
    }

    public static bool? ParseXmlElementBool(this XmlDocument source, string elementName)
        {
        return ParseXmlElementBoolPrivate(source, elementName);
    }

    public static bool? ParseXmlElementBool(this XmlElement source, string elementName)
        {
        return ParseXmlElementBoolPrivate(source, elementName);
    }

    public static bool? ParseXmlElementBool(this XmlNode source, string elementName)
        {
        return ParseXmlElementBoolPrivate(source, elementName);
    }

    public static bool? ParseXmlElementBool(this string source, string elementName)
        {
        return ParseXmlElementBoolPrivate(source, elementName);
    }

    public static bool? ParseXmlElementBool(this StringBuilder source, string elementName)
        {
        return ParseXmlElementBoolPrivate(source, elementName);
    }

    public static bool? ParseXmlElementBool(this char[] source, string elementName)
        {
        return ParseXmlElementBoolPrivate(source, elementName);
    }

    public static bool? ParseXmlElementBool(this byte[] source, string elementName)
        {
        return ParseXmlElementBoolPrivate(source, elementName);
    }

    public static bool? ParseXmlElementBool(this Stream source, string elementName)
        {
        return ParseXmlElementBoolPrivate(source, elementName);
    }

    public static bool? ParseXmlElementBool(this MemoryStream source, string elementName)
        {
        return ParseXmlElementBoolPrivate(source, elementName);
    }

    public static bool? ParseXmlElementBool(this TextReader source, string elementName)
        {
        return ParseXmlElementBoolPrivate(source, elementName);
    }

    public static bool? ParseXmlElementBool(this FileInfo source, string elementName)
        {
        return ParseXmlElementBoolPrivate(source, elementName);
    }

    public static bool? ParseXmlElementBool(this Uri source, string elementName)
        {
        return ParseXmlElementBoolPrivate(source, elementName);
    }

    public static bool? ParseXmlElementBool(this HttpResponseMessage source, string elementName)
        {
        return ParseXmlElementBoolPrivate(source, elementName);
    }

    public static bool? ParseXmlElementBool(this HttpContent source, string elementName)
        {
        return ParseXmlElementBoolPrivate(source, elementName);
    }

    public static bool? ParseXmlElementBool(this DirectoryInfo source, string elementName)
        {
        return ParseXmlElementBoolPrivate(source, elementName);
    }

    public static bool? ParseXmlElementBool(this JsonDocument source, string elementName)
        {
        return ParseXmlElementBoolPrivate(source, elementName);
    }

    public static bool? ParseXmlElementBool(this object source, string elementName)
        {
        return ParseXmlElementBoolPrivate(source, elementName);
    }

    private static bool? ParseXmlElementBoolPrivate(object? __xmlSource, string elementName)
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
            return bool.TryParse(source.DescendantsAndSelf().FirstOrDefault(__LocalFunction0)?.Value, out var parsed) ? parsed : null;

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
            throw new InvalidOperationException("A required argument for ParseXmlElementBool was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ParseXmlElementBool is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ParseXmlElementBool.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ParseXmlElementBool.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ParseXmlElementBool.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ParseXmlElementBool completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ParseXmlElementBool.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ParseXmlElementBool could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ParseXmlElementBool could not complete the requested XML operation.", exception);
        }
    }
}