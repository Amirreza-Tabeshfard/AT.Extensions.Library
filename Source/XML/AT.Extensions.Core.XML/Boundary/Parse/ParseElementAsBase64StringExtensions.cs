using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Parse;

public static class ParseElementAsBase64StringExtensions
    {
    public static byte[] ParseElementAsBase64String(this XDocument source, string elementName)
        {
        return ParseElementAsBase64StringPrivate(source, elementName);
    }

    public static byte[] ParseElementAsBase64String(this XElement source, string elementName)
        {
        return ParseElementAsBase64StringPrivate(source, elementName);
    }

    public static byte[] ParseElementAsBase64String(this XNode source, string elementName)
        {
        return ParseElementAsBase64StringPrivate(source, elementName);
    }

    public static byte[] ParseElementAsBase64String(this XContainer source, string elementName)
        {
        return ParseElementAsBase64StringPrivate(source, elementName);
    }

    public static byte[] ParseElementAsBase64String(this XmlDocument source, string elementName)
        {
        return ParseElementAsBase64StringPrivate(source, elementName);
    }

    public static byte[] ParseElementAsBase64String(this XmlElement source, string elementName)
        {
        return ParseElementAsBase64StringPrivate(source, elementName);
    }

    public static byte[] ParseElementAsBase64String(this XmlNode source, string elementName)
        {
        return ParseElementAsBase64StringPrivate(source, elementName);
    }

    public static byte[] ParseElementAsBase64String(this string source, string elementName)
        {
        return ParseElementAsBase64StringPrivate(source, elementName);
    }

    public static byte[] ParseElementAsBase64String(this StringBuilder source, string elementName)
        {
        return ParseElementAsBase64StringPrivate(source, elementName);
    }

    public static byte[] ParseElementAsBase64String(this char[] source, string elementName)
        {
        return ParseElementAsBase64StringPrivate(source, elementName);
    }

    public static byte[] ParseElementAsBase64String(this byte[] source, string elementName)
        {
        return ParseElementAsBase64StringPrivate(source, elementName);
    }

    public static byte[] ParseElementAsBase64String(this Stream source, string elementName)
        {
        return ParseElementAsBase64StringPrivate(source, elementName);
    }

    public static byte[] ParseElementAsBase64String(this MemoryStream source, string elementName)
        {
        return ParseElementAsBase64StringPrivate(source, elementName);
    }

    public static byte[] ParseElementAsBase64String(this TextReader source, string elementName)
        {
        return ParseElementAsBase64StringPrivate(source, elementName);
    }

    public static byte[] ParseElementAsBase64String(this FileInfo source, string elementName)
        {
        return ParseElementAsBase64StringPrivate(source, elementName);
    }

    public static byte[] ParseElementAsBase64String(this Uri source, string elementName)
        {
        return ParseElementAsBase64StringPrivate(source, elementName);
    }

    public static byte[] ParseElementAsBase64String(this HttpResponseMessage source, string elementName)
        {
        return ParseElementAsBase64StringPrivate(source, elementName);
    }

    public static byte[] ParseElementAsBase64String(this HttpContent source, string elementName)
        {
        return ParseElementAsBase64StringPrivate(source, elementName);
    }

    public static byte[] ParseElementAsBase64String(this DirectoryInfo source, string elementName)
        {
        return ParseElementAsBase64StringPrivate(source, elementName);
    }

    public static byte[] ParseElementAsBase64String(this JsonDocument source, string elementName)
        {
        return ParseElementAsBase64StringPrivate(source, elementName);
    }

    public static byte[] ParseElementAsBase64String(this object source, string elementName)
        {
        return ParseElementAsBase64StringPrivate(source, elementName);
    }

    private static byte[] ParseElementAsBase64StringPrivate(object? __xmlSource, string elementName)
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
            return Convert.FromBase64String(source.DescendantsAndSelf().FirstOrDefault(__LocalFunction0)?.Value ?? string.Empty);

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
            throw new InvalidOperationException("A required argument for ParseElementAsBase64String was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ParseElementAsBase64String is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ParseElementAsBase64String.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ParseElementAsBase64String.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ParseElementAsBase64String.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ParseElementAsBase64String completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ParseElementAsBase64String.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ParseElementAsBase64String could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ParseElementAsBase64String could not complete the requested XML operation.", exception);
        }
    }
}