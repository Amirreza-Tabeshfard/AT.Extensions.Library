using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromXElementExtensions
    {
    public static XDocument LoadFromXElement(this object source)
        {
        return LoadFromXElementPrivate(source);
    }

    public static XDocument LoadFromXElement(this XDocument source)
        {
        return LoadFromXElementPrivate(source);
    }

    public static XDocument LoadFromXElement(this XElement source)
        {
        return LoadFromXElementPrivate(source);
    }

    public static XDocument LoadFromXElement(this XNode source)
        {
        return LoadFromXElementPrivate(source);
    }

    public static XDocument LoadFromXElement(this XContainer source)
        {
        return LoadFromXElementPrivate(source);
    }

    public static XDocument LoadFromXElement(this XmlDocument source)
        {
        return LoadFromXElementPrivate(source);
    }

    public static XDocument LoadFromXElement(this XmlElement source)
        {
        return LoadFromXElementPrivate(source);
    }

    public static XDocument LoadFromXElement(this XmlNode source)
        {
        return LoadFromXElementPrivate(source);
    }

    public static XDocument LoadFromXElement(this string source)
        {
        return LoadFromXElementPrivate(source);
    }

    public static XDocument LoadFromXElement(this StringBuilder source)
        {
        return LoadFromXElementPrivate(source);
    }

    public static XDocument LoadFromXElement(this char[] source)
        {
        return LoadFromXElementPrivate(source);
    }

    public static XDocument LoadFromXElement(this byte[] source)
        {
        return LoadFromXElementPrivate(source);
    }

    public static XDocument LoadFromXElement(this Stream source)
        {
        return LoadFromXElementPrivate(source);
    }

    public static XDocument LoadFromXElement(this MemoryStream source)
        {
        return LoadFromXElementPrivate(source);
    }

    public static XDocument LoadFromXElement(this TextReader source)
        {
        return LoadFromXElementPrivate(source);
    }

    public static XDocument LoadFromXElement(this FileInfo source)
        {
        return LoadFromXElementPrivate(source);
    }

    public static XDocument LoadFromXElement(this DirectoryInfo source)
        {
        return LoadFromXElementPrivate(source);
    }

    public static XDocument LoadFromXElement(this Uri source)
        {
        return LoadFromXElementPrivate(source);
    }

    public static XDocument LoadFromXElement(this HttpResponseMessage source)
        {
        return LoadFromXElementPrivate(source);
    }

    public static XDocument LoadFromXElement(this HttpContent source)
        {
        return LoadFromXElementPrivate(source);
    }

    public static XDocument LoadFromXElement(this JsonDocument source)
        {
        return LoadFromXElementPrivate(source);
    }

    public static XDocument LoadFromXElement(this IEnumerable<XElement> source)
        {
        return LoadFromXElementPrivate(source);
    }

    private static XDocument LoadFromXElementPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.ToDocument(source);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for LoadFromXElement was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromXElement is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromXElement.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromXElement.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromXElement.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromXElement completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromXElement.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromXElement could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromXElement could not complete the requested XML operation.", exception);
        }
    }
}