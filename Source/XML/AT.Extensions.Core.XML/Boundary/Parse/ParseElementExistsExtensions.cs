using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Parse;

public static class ParseElementExistsExtensions
    {
    public static bool ParseElementExists(this XDocument source, string elementName)
        {
        return ParseElementExistsPrivate(source, elementName);
    }

    public static bool ParseElementExists(this XElement source, string elementName)
        {
        return ParseElementExistsPrivate(source, elementName);
    }

    public static bool ParseElementExists(this XNode source, string elementName)
        {
        return ParseElementExistsPrivate(source, elementName);
    }

    public static bool ParseElementExists(this XContainer source, string elementName)
        {
        return ParseElementExistsPrivate(source, elementName);
    }

    public static bool ParseElementExists(this XmlDocument source, string elementName)
        {
        return ParseElementExistsPrivate(source, elementName);
    }

    public static bool ParseElementExists(this XmlElement source, string elementName)
        {
        return ParseElementExistsPrivate(source, elementName);
    }

    public static bool ParseElementExists(this XmlNode source, string elementName)
        {
        return ParseElementExistsPrivate(source, elementName);
    }

    public static bool ParseElementExists(this string source, string elementName)
        {
        return ParseElementExistsPrivate(source, elementName);
    }

    public static bool ParseElementExists(this StringBuilder source, string elementName)
        {
        return ParseElementExistsPrivate(source, elementName);
    }

    public static bool ParseElementExists(this char[] source, string elementName)
        {
        return ParseElementExistsPrivate(source, elementName);
    }

    public static bool ParseElementExists(this byte[] source, string elementName)
        {
        return ParseElementExistsPrivate(source, elementName);
    }

    public static bool ParseElementExists(this Stream source, string elementName)
        {
        return ParseElementExistsPrivate(source, elementName);
    }

    public static bool ParseElementExists(this MemoryStream source, string elementName)
        {
        return ParseElementExistsPrivate(source, elementName);
    }

    public static bool ParseElementExists(this TextReader source, string elementName)
        {
        return ParseElementExistsPrivate(source, elementName);
    }

    public static bool ParseElementExists(this FileInfo source, string elementName)
        {
        return ParseElementExistsPrivate(source, elementName);
    }

    public static bool ParseElementExists(this Uri source, string elementName)
        {
        return ParseElementExistsPrivate(source, elementName);
    }

    public static bool ParseElementExists(this HttpResponseMessage source, string elementName)
        {
        return ParseElementExistsPrivate(source, elementName);
    }

    public static bool ParseElementExists(this HttpContent source, string elementName)
        {
        return ParseElementExistsPrivate(source, elementName);
    }

    public static bool ParseElementExists(this DirectoryInfo source, string elementName)
        {
        return ParseElementExistsPrivate(source, elementName);
    }

    public static bool ParseElementExists(this JsonDocument source, string elementName)
        {
        return ParseElementExistsPrivate(source, elementName);
    }

    public static bool ParseElementExists(this object source, string elementName)
        {
        return ParseElementExistsPrivate(source, elementName);
    }

    private static bool ParseElementExistsPrivate(object? __xmlSource, string elementName)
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
            return source.DescendantsAndSelf().FirstOrDefault(__LocalFunction0) is not null;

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
            throw new InvalidOperationException("A required argument for ParseElementExists was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ParseElementExists is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ParseElementExists.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ParseElementExists.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ParseElementExists.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ParseElementExists completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ParseElementExists.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ParseElementExists could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ParseElementExists could not complete the requested XML operation.", exception);
        }
    }
}