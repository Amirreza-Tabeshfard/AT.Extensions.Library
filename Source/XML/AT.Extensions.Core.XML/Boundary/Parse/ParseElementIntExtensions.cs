using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Parse;

public static class ParseElementIntExtensions
    {
    public static int? ParseElementInt(this XDocument source, string elementName)
        {
        return ParseElementIntPrivate(source, elementName);
    }

    public static int? ParseElementInt(this XElement source, string elementName)
        {
        return ParseElementIntPrivate(source, elementName);
    }

    public static int? ParseElementInt(this XNode source, string elementName)
        {
        return ParseElementIntPrivate(source, elementName);
    }

    public static int? ParseElementInt(this XContainer source, string elementName)
        {
        return ParseElementIntPrivate(source, elementName);
    }

    public static int? ParseElementInt(this XmlDocument source, string elementName)
        {
        return ParseElementIntPrivate(source, elementName);
    }

    public static int? ParseElementInt(this XmlElement source, string elementName)
        {
        return ParseElementIntPrivate(source, elementName);
    }

    public static int? ParseElementInt(this XmlNode source, string elementName)
        {
        return ParseElementIntPrivate(source, elementName);
    }

    public static int? ParseElementInt(this string source, string elementName)
        {
        return ParseElementIntPrivate(source, elementName);
    }

    public static int? ParseElementInt(this StringBuilder source, string elementName)
        {
        return ParseElementIntPrivate(source, elementName);
    }

    public static int? ParseElementInt(this char[] source, string elementName)
        {
        return ParseElementIntPrivate(source, elementName);
    }

    public static int? ParseElementInt(this byte[] source, string elementName)
        {
        return ParseElementIntPrivate(source, elementName);
    }

    public static int? ParseElementInt(this Stream source, string elementName)
        {
        return ParseElementIntPrivate(source, elementName);
    }

    public static int? ParseElementInt(this MemoryStream source, string elementName)
        {
        return ParseElementIntPrivate(source, elementName);
    }

    public static int? ParseElementInt(this TextReader source, string elementName)
        {
        return ParseElementIntPrivate(source, elementName);
    }

    public static int? ParseElementInt(this FileInfo source, string elementName)
        {
        return ParseElementIntPrivate(source, elementName);
    }

    public static int? ParseElementInt(this Uri source, string elementName)
        {
        return ParseElementIntPrivate(source, elementName);
    }

    public static int? ParseElementInt(this HttpResponseMessage source, string elementName)
        {
        return ParseElementIntPrivate(source, elementName);
    }

    public static int? ParseElementInt(this HttpContent source, string elementName)
        {
        return ParseElementIntPrivate(source, elementName);
    }

    public static int? ParseElementInt(this DirectoryInfo source, string elementName)
        {
        return ParseElementIntPrivate(source, elementName);
    }

    public static int? ParseElementInt(this JsonDocument source, string elementName)
        {
        return ParseElementIntPrivate(source, elementName);
    }

    public static int? ParseElementInt(this object source, string elementName)
        {
        return ParseElementIntPrivate(source, elementName);
    }

    private static int? ParseElementIntPrivate(object? __xmlSource, string elementName)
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
            return int.TryParse(source.DescendantsAndSelf().FirstOrDefault(__LocalFunction0)?.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed) ? parsed : null;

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
            throw new InvalidOperationException("A required argument for ParseElementInt was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ParseElementInt is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ParseElementInt.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ParseElementInt.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ParseElementInt.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ParseElementInt completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ParseElementInt.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ParseElementInt could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ParseElementInt could not complete the requested XML operation.", exception);
        }
    }
}