using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromOAuthResponseExtensions
    {
    public static XDocument LoadFromOAuthResponse(this object source)
        {
        return LoadFromOAuthResponsePrivate(source);
    }

    public static XDocument LoadFromOAuthResponse(this XDocument source)
        {
        return LoadFromOAuthResponsePrivate(source);
    }

    public static XDocument LoadFromOAuthResponse(this XElement source)
        {
        return LoadFromOAuthResponsePrivate(source);
    }

    public static XDocument LoadFromOAuthResponse(this XNode source)
        {
        return LoadFromOAuthResponsePrivate(source);
    }

    public static XDocument LoadFromOAuthResponse(this XContainer source)
        {
        return LoadFromOAuthResponsePrivate(source);
    }

    public static XDocument LoadFromOAuthResponse(this XmlDocument source)
        {
        return LoadFromOAuthResponsePrivate(source);
    }

    public static XDocument LoadFromOAuthResponse(this XmlElement source)
        {
        return LoadFromOAuthResponsePrivate(source);
    }

    public static XDocument LoadFromOAuthResponse(this XmlNode source)
        {
        return LoadFromOAuthResponsePrivate(source);
    }

    public static XDocument LoadFromOAuthResponse(this string source)
        {
        return LoadFromOAuthResponsePrivate(source);
    }

    public static XDocument LoadFromOAuthResponse(this StringBuilder source)
        {
        return LoadFromOAuthResponsePrivate(source);
    }

    public static XDocument LoadFromOAuthResponse(this char[] source)
        {
        return LoadFromOAuthResponsePrivate(source);
    }

    public static XDocument LoadFromOAuthResponse(this byte[] source)
        {
        return LoadFromOAuthResponsePrivate(source);
    }

    public static XDocument LoadFromOAuthResponse(this Stream source)
        {
        return LoadFromOAuthResponsePrivate(source);
    }

    public static XDocument LoadFromOAuthResponse(this MemoryStream source)
        {
        return LoadFromOAuthResponsePrivate(source);
    }

    public static XDocument LoadFromOAuthResponse(this TextReader source)
        {
        return LoadFromOAuthResponsePrivate(source);
    }

    public static XDocument LoadFromOAuthResponse(this FileInfo source)
        {
        return LoadFromOAuthResponsePrivate(source);
    }

    public static XDocument LoadFromOAuthResponse(this DirectoryInfo source)
        {
        return LoadFromOAuthResponsePrivate(source);
    }

    public static XDocument LoadFromOAuthResponse(this Uri source)
        {
        return LoadFromOAuthResponsePrivate(source);
    }

    public static XDocument LoadFromOAuthResponse(this HttpResponseMessage source)
        {
        return LoadFromOAuthResponsePrivate(source);
    }

    public static XDocument LoadFromOAuthResponse(this HttpContent source)
        {
        return LoadFromOAuthResponsePrivate(source);
    }

    public static XDocument LoadFromOAuthResponse(this JsonDocument source)
        {
        return LoadFromOAuthResponsePrivate(source);
    }

    public static XDocument LoadFromOAuthResponse(this IEnumerable<XElement> source)
        {
        return LoadFromOAuthResponsePrivate(source);
    }

    private static XDocument LoadFromOAuthResponsePrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromOAuthResponse was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromOAuthResponse is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromOAuthResponse.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromOAuthResponse.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromOAuthResponse.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromOAuthResponse completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromOAuthResponse.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromOAuthResponse could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromOAuthResponse could not complete the requested XML operation.", exception);
        }
    }
}