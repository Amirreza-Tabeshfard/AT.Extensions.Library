using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class GetElementChildrenExtensions
    {
    public static XElement? GetElementChildren(this XDocument source)
        {
        return GetElementChildrenPrivate(source);
    }

    public static XElement? GetElementChildren(this XElement source)
        {
        return GetElementChildrenPrivate(source);
    }

    public static XElement? GetElementChildren(this XNode source)
        {
        return GetElementChildrenPrivate(source);
    }

    public static XElement? GetElementChildren(this XContainer source)
        {
        return GetElementChildrenPrivate(source);
    }

    public static XElement? GetElementChildren(this XmlDocument source)
        {
        return GetElementChildrenPrivate(source);
    }

    public static XElement? GetElementChildren(this XmlElement source)
        {
        return GetElementChildrenPrivate(source);
    }

    public static XElement? GetElementChildren(this XmlNode source)
        {
        return GetElementChildrenPrivate(source);
    }

    public static XElement? GetElementChildren(this string source)
        {
        return GetElementChildrenPrivate(source);
    }

    public static XElement? GetElementChildren(this StringBuilder source)
        {
        return GetElementChildrenPrivate(source);
    }

    public static XElement? GetElementChildren(this char[] source)
        {
        return GetElementChildrenPrivate(source);
    }

    public static XElement? GetElementChildren(this byte[] source)
        {
        return GetElementChildrenPrivate(source);
    }

    public static XElement? GetElementChildren(this Stream source)
        {
        return GetElementChildrenPrivate(source);
    }

    public static XElement? GetElementChildren(this MemoryStream source)
        {
        return GetElementChildrenPrivate(source);
    }

    public static XElement? GetElementChildren(this TextReader source)
        {
        return GetElementChildrenPrivate(source);
    }

    public static XElement? GetElementChildren(this FileInfo source)
        {
        return GetElementChildrenPrivate(source);
    }

    public static XElement? GetElementChildren(this Uri source)
        {
        return GetElementChildrenPrivate(source);
    }

    public static XElement? GetElementChildren(this HttpResponseMessage source)
        {
        return GetElementChildrenPrivate(source);
    }

    public static XElement? GetElementChildren(this HttpContent source)
        {
        return GetElementChildrenPrivate(source);
    }

    public static XElement? GetElementChildren(this DirectoryInfo source)
        {
        return GetElementChildrenPrivate(source);
    }

    public static XElement? GetElementChildren(this JsonDocument source)
        {
        return GetElementChildrenPrivate(source);
    }

    public static XElement? GetElementChildren(this object source)
        {
        return GetElementChildrenPrivate(source);
    }

    private static XElement? GetElementChildrenPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for GetElementChildren was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetElementChildren is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetElementChildren.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetElementChildren.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetElementChildren.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetElementChildren completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetElementChildren.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetElementChildren could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetElementChildren could not complete the requested XML operation.", exception);
        }
    }
}