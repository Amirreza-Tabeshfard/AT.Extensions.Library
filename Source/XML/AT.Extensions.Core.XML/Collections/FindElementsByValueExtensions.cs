using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class FindElementsByValueExtensions
    {
    public static XElement? FindElementsByValue(this XDocument source)
        {
        return FindElementsByValuePrivate(source);
    }

    public static XElement? FindElementsByValue(this XElement source)
        {
        return FindElementsByValuePrivate(source);
    }

    public static XElement? FindElementsByValue(this XNode source)
        {
        return FindElementsByValuePrivate(source);
    }

    public static XElement? FindElementsByValue(this XContainer source)
        {
        return FindElementsByValuePrivate(source);
    }

    public static XElement? FindElementsByValue(this XmlDocument source)
        {
        return FindElementsByValuePrivate(source);
    }

    public static XElement? FindElementsByValue(this XmlElement source)
        {
        return FindElementsByValuePrivate(source);
    }

    public static XElement? FindElementsByValue(this XmlNode source)
        {
        return FindElementsByValuePrivate(source);
    }

    public static XElement? FindElementsByValue(this string source)
        {
        return FindElementsByValuePrivate(source);
    }

    public static XElement? FindElementsByValue(this StringBuilder source)
        {
        return FindElementsByValuePrivate(source);
    }

    public static XElement? FindElementsByValue(this char[] source)
        {
        return FindElementsByValuePrivate(source);
    }

    public static XElement? FindElementsByValue(this byte[] source)
        {
        return FindElementsByValuePrivate(source);
    }

    public static XElement? FindElementsByValue(this Stream source)
        {
        return FindElementsByValuePrivate(source);
    }

    public static XElement? FindElementsByValue(this MemoryStream source)
        {
        return FindElementsByValuePrivate(source);
    }

    public static XElement? FindElementsByValue(this TextReader source)
        {
        return FindElementsByValuePrivate(source);
    }

    public static XElement? FindElementsByValue(this FileInfo source)
        {
        return FindElementsByValuePrivate(source);
    }

    public static XElement? FindElementsByValue(this Uri source)
        {
        return FindElementsByValuePrivate(source);
    }

    public static XElement? FindElementsByValue(this HttpResponseMessage source)
        {
        return FindElementsByValuePrivate(source);
    }

    public static XElement? FindElementsByValue(this HttpContent source)
        {
        return FindElementsByValuePrivate(source);
    }

    public static XElement? FindElementsByValue(this DirectoryInfo source)
        {
        return FindElementsByValuePrivate(source);
    }

    public static XElement? FindElementsByValue(this JsonDocument source)
        {
        return FindElementsByValuePrivate(source);
    }

    public static XElement? FindElementsByValue(this object source)
        {
        return FindElementsByValuePrivate(source);
    }

    private static XElement? FindElementsByValuePrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).FirstOrDefault();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for FindElementsByValue was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to FindElementsByValue is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for FindElementsByValue.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for FindElementsByValue.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during FindElementsByValue.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before FindElementsByValue completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by FindElementsByValue.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation FindElementsByValue could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("FindElementsByValue could not complete the requested XML operation.", exception);
        }
    }
}