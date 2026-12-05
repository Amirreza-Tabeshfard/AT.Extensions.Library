using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Parse;

public static class ParseElementValueAsEnumExtensions
    {
    public static XElement? ParseElementValueAsEnum(this XDocument source, string elementName)
        {
        return ParseElementValueAsEnumPrivate(source, elementName);
    }

    public static XElement? ParseElementValueAsEnum(this XElement source, string elementName)
        {
        return ParseElementValueAsEnumPrivate(source, elementName);
    }

    public static XElement? ParseElementValueAsEnum(this XNode source, string elementName)
        {
        return ParseElementValueAsEnumPrivate(source, elementName);
    }

    public static XElement? ParseElementValueAsEnum(this XContainer source, string elementName)
        {
        return ParseElementValueAsEnumPrivate(source, elementName);
    }

    public static XElement? ParseElementValueAsEnum(this XmlDocument source, string elementName)
        {
        return ParseElementValueAsEnumPrivate(source, elementName);
    }

    public static XElement? ParseElementValueAsEnum(this XmlElement source, string elementName)
        {
        return ParseElementValueAsEnumPrivate(source, elementName);
    }

    public static XElement? ParseElementValueAsEnum(this XmlNode source, string elementName)
        {
        return ParseElementValueAsEnumPrivate(source, elementName);
    }

    public static XElement? ParseElementValueAsEnum(this string source, string elementName)
        {
        return ParseElementValueAsEnumPrivate(source, elementName);
    }

    public static XElement? ParseElementValueAsEnum(this StringBuilder source, string elementName)
        {
        return ParseElementValueAsEnumPrivate(source, elementName);
    }

    public static XElement? ParseElementValueAsEnum(this char[] source, string elementName)
        {
        return ParseElementValueAsEnumPrivate(source, elementName);
    }

    public static XElement? ParseElementValueAsEnum(this byte[] source, string elementName)
        {
        return ParseElementValueAsEnumPrivate(source, elementName);
    }

    public static XElement? ParseElementValueAsEnum(this Stream source, string elementName)
        {
        return ParseElementValueAsEnumPrivate(source, elementName);
    }

    public static XElement? ParseElementValueAsEnum(this MemoryStream source, string elementName)
        {
        return ParseElementValueAsEnumPrivate(source, elementName);
    }

    public static XElement? ParseElementValueAsEnum(this TextReader source, string elementName)
        {
        return ParseElementValueAsEnumPrivate(source, elementName);
    }

    public static XElement? ParseElementValueAsEnum(this FileInfo source, string elementName)
        {
        return ParseElementValueAsEnumPrivate(source, elementName);
    }

    public static XElement? ParseElementValueAsEnum(this Uri source, string elementName)
        {
        return ParseElementValueAsEnumPrivate(source, elementName);
    }

    public static XElement? ParseElementValueAsEnum(this HttpResponseMessage source, string elementName)
        {
        return ParseElementValueAsEnumPrivate(source, elementName);
    }

    public static XElement? ParseElementValueAsEnum(this HttpContent source, string elementName)
        {
        return ParseElementValueAsEnumPrivate(source, elementName);
    }

    public static XElement? ParseElementValueAsEnum(this DirectoryInfo source, string elementName)
        {
        return ParseElementValueAsEnumPrivate(source, elementName);
    }

    public static XElement? ParseElementValueAsEnum(this JsonDocument source, string elementName)
        {
        return ParseElementValueAsEnumPrivate(source, elementName);
    }

    public static XElement? ParseElementValueAsEnum(this object source, string elementName)
        {
        return ParseElementValueAsEnumPrivate(source, elementName);
    }

    private static XElement? ParseElementValueAsEnumPrivate(object? __xmlSource, string elementName)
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
            return source.DescendantsAndSelf().FirstOrDefault(__LocalFunction0) is null ? null : new XElement(source.DescendantsAndSelf().FirstOrDefault(__LocalFunction1));

            Boolean __LocalFunction0(XElement e)
                {
            return string.Equals(e.Name.LocalName, elementName, StringComparison.OrdinalIgnoreCase);
            }
            Boolean __LocalFunction1(XElement e)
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
            throw new InvalidOperationException("A required argument for ParseElementValueAsEnum was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ParseElementValueAsEnum is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ParseElementValueAsEnum.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ParseElementValueAsEnum.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ParseElementValueAsEnum.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ParseElementValueAsEnum completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ParseElementValueAsEnum.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ParseElementValueAsEnum could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ParseElementValueAsEnum could not complete the requested XML operation.", exception);
        }
    }
}