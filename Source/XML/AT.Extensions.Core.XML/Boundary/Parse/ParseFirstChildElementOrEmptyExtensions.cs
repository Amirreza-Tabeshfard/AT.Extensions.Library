using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Parse;

public static class ParseFirstChildElementOrEmptyExtensions
    {
    public static XElement? ParseFirstChildElementOrEmpty(this XDocument source)
        {
        return ParseFirstChildElementOrEmptyPrivate(source);
    }

    public static XElement? ParseFirstChildElementOrEmpty(this XElement source)
        {
        return ParseFirstChildElementOrEmptyPrivate(source);
    }

    public static XElement? ParseFirstChildElementOrEmpty(this XNode source)
        {
        return ParseFirstChildElementOrEmptyPrivate(source);
    }

    public static XElement? ParseFirstChildElementOrEmpty(this XContainer source)
        {
        return ParseFirstChildElementOrEmptyPrivate(source);
    }

    public static XElement? ParseFirstChildElementOrEmpty(this XmlDocument source)
        {
        return ParseFirstChildElementOrEmptyPrivate(source);
    }

    public static XElement? ParseFirstChildElementOrEmpty(this XmlElement source)
        {
        return ParseFirstChildElementOrEmptyPrivate(source);
    }

    public static XElement? ParseFirstChildElementOrEmpty(this XmlNode source)
        {
        return ParseFirstChildElementOrEmptyPrivate(source);
    }

    public static XElement? ParseFirstChildElementOrEmpty(this string source)
        {
        return ParseFirstChildElementOrEmptyPrivate(source);
    }

    public static XElement? ParseFirstChildElementOrEmpty(this StringBuilder source)
        {
        return ParseFirstChildElementOrEmptyPrivate(source);
    }

    public static XElement? ParseFirstChildElementOrEmpty(this char[] source)
        {
        return ParseFirstChildElementOrEmptyPrivate(source);
    }

    public static XElement? ParseFirstChildElementOrEmpty(this byte[] source)
        {
        return ParseFirstChildElementOrEmptyPrivate(source);
    }

    public static XElement? ParseFirstChildElementOrEmpty(this Stream source)
        {
        return ParseFirstChildElementOrEmptyPrivate(source);
    }

    public static XElement? ParseFirstChildElementOrEmpty(this MemoryStream source)
        {
        return ParseFirstChildElementOrEmptyPrivate(source);
    }

    public static XElement? ParseFirstChildElementOrEmpty(this TextReader source)
        {
        return ParseFirstChildElementOrEmptyPrivate(source);
    }

    public static XElement? ParseFirstChildElementOrEmpty(this FileInfo source)
        {
        return ParseFirstChildElementOrEmptyPrivate(source);
    }

    public static XElement? ParseFirstChildElementOrEmpty(this Uri source)
        {
        return ParseFirstChildElementOrEmptyPrivate(source);
    }

    public static XElement? ParseFirstChildElementOrEmpty(this HttpResponseMessage source)
        {
        return ParseFirstChildElementOrEmptyPrivate(source);
    }

    public static XElement? ParseFirstChildElementOrEmpty(this HttpContent source)
        {
        return ParseFirstChildElementOrEmptyPrivate(source);
    }

    public static XElement? ParseFirstChildElementOrEmpty(this DirectoryInfo source)
        {
        return ParseFirstChildElementOrEmptyPrivate(source);
    }

    public static XElement? ParseFirstChildElementOrEmpty(this JsonDocument source)
        {
        return ParseFirstChildElementOrEmptyPrivate(source);
    }

    public static XElement? ParseFirstChildElementOrEmpty(this object source)
        {
        return ParseFirstChildElementOrEmptyPrivate(source);
    }

    private static XElement? ParseFirstChildElementOrEmptyPrivate(object? __xmlSource)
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
            return source.Elements().FirstOrDefault() is null ? null : new XElement(source.Elements().FirstOrDefault());

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ParseFirstChildElementOrEmpty was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ParseFirstChildElementOrEmpty is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ParseFirstChildElementOrEmpty.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ParseFirstChildElementOrEmpty.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ParseFirstChildElementOrEmpty.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ParseFirstChildElementOrEmpty completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ParseFirstChildElementOrEmpty.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ParseFirstChildElementOrEmpty could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ParseFirstChildElementOrEmpty could not complete the requested XML operation.", exception);
        }
    }
}