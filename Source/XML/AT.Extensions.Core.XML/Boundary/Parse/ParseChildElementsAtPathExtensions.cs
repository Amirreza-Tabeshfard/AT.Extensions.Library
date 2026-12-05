using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Parse;

public static class ParseChildElementsAtPathExtensions
    {
    public static IEnumerable<XElement> ParseChildElementsAtPath(this XDocument source)
        {
        return ParseChildElementsAtPathPrivate(source);
    }

    public static IEnumerable<XElement> ParseChildElementsAtPath(this XElement source)
        {
        return ParseChildElementsAtPathPrivate(source);
    }

    public static IEnumerable<XElement> ParseChildElementsAtPath(this XNode source)
        {
        return ParseChildElementsAtPathPrivate(source);
    }

    public static IEnumerable<XElement> ParseChildElementsAtPath(this XContainer source)
        {
        return ParseChildElementsAtPathPrivate(source);
    }

    public static IEnumerable<XElement> ParseChildElementsAtPath(this XmlDocument source)
        {
        return ParseChildElementsAtPathPrivate(source);
    }

    public static IEnumerable<XElement> ParseChildElementsAtPath(this XmlElement source)
        {
        return ParseChildElementsAtPathPrivate(source);
    }

    public static IEnumerable<XElement> ParseChildElementsAtPath(this XmlNode source)
        {
        return ParseChildElementsAtPathPrivate(source);
    }

    public static IEnumerable<XElement> ParseChildElementsAtPath(this string source)
        {
        return ParseChildElementsAtPathPrivate(source);
    }

    public static IEnumerable<XElement> ParseChildElementsAtPath(this StringBuilder source)
        {
        return ParseChildElementsAtPathPrivate(source);
    }

    public static IEnumerable<XElement> ParseChildElementsAtPath(this char[] source)
        {
        return ParseChildElementsAtPathPrivate(source);
    }

    public static IEnumerable<XElement> ParseChildElementsAtPath(this byte[] source)
        {
        return ParseChildElementsAtPathPrivate(source);
    }

    public static IEnumerable<XElement> ParseChildElementsAtPath(this Stream source)
        {
        return ParseChildElementsAtPathPrivate(source);
    }

    public static IEnumerable<XElement> ParseChildElementsAtPath(this MemoryStream source)
        {
        return ParseChildElementsAtPathPrivate(source);
    }

    public static IEnumerable<XElement> ParseChildElementsAtPath(this TextReader source)
        {
        return ParseChildElementsAtPathPrivate(source);
    }

    public static IEnumerable<XElement> ParseChildElementsAtPath(this FileInfo source)
        {
        return ParseChildElementsAtPathPrivate(source);
    }

    public static IEnumerable<XElement> ParseChildElementsAtPath(this Uri source)
        {
        return ParseChildElementsAtPathPrivate(source);
    }

    public static IEnumerable<XElement> ParseChildElementsAtPath(this HttpResponseMessage source)
        {
        return ParseChildElementsAtPathPrivate(source);
    }

    public static IEnumerable<XElement> ParseChildElementsAtPath(this HttpContent source)
        {
        return ParseChildElementsAtPathPrivate(source);
    }

    public static IEnumerable<XElement> ParseChildElementsAtPath(this DirectoryInfo source)
        {
        return ParseChildElementsAtPathPrivate(source);
    }

    public static IEnumerable<XElement> ParseChildElementsAtPath(this JsonDocument source)
        {
        return ParseChildElementsAtPathPrivate(source);
    }

    public static IEnumerable<XElement> ParseChildElementsAtPath(this object source)
        {
        return ParseChildElementsAtPathPrivate(source);
    }

    private static IEnumerable<XElement> ParseChildElementsAtPathPrivate(object? __xmlSource)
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
            return source.Elements();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ParseChildElementsAtPath was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ParseChildElementsAtPath is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ParseChildElementsAtPath.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ParseChildElementsAtPath.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ParseChildElementsAtPath.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ParseChildElementsAtPath completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ParseChildElementsAtPath.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ParseChildElementsAtPath could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ParseChildElementsAtPath could not complete the requested XML operation.", exception);
        }
    }
}