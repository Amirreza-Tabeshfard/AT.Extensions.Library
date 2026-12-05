using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromWebRequestExtensions
    {
    public static XDocument LoadFromWebRequest(this object source)
        {
        return LoadFromWebRequestPrivate(source);
    }

    public static XDocument LoadFromWebRequest(this XDocument source)
        {
        return LoadFromWebRequestPrivate(source);
    }

    public static XDocument LoadFromWebRequest(this XElement source)
        {
        return LoadFromWebRequestPrivate(source);
    }

    public static XDocument LoadFromWebRequest(this XNode source)
        {
        return LoadFromWebRequestPrivate(source);
    }

    public static XDocument LoadFromWebRequest(this XContainer source)
        {
        return LoadFromWebRequestPrivate(source);
    }

    public static XDocument LoadFromWebRequest(this XmlDocument source)
        {
        return LoadFromWebRequestPrivate(source);
    }

    public static XDocument LoadFromWebRequest(this XmlElement source)
        {
        return LoadFromWebRequestPrivate(source);
    }

    public static XDocument LoadFromWebRequest(this XmlNode source)
        {
        return LoadFromWebRequestPrivate(source);
    }

    public static XDocument LoadFromWebRequest(this string source)
        {
        return LoadFromWebRequestPrivate(source);
    }

    public static XDocument LoadFromWebRequest(this StringBuilder source)
        {
        return LoadFromWebRequestPrivate(source);
    }

    public static XDocument LoadFromWebRequest(this char[] source)
        {
        return LoadFromWebRequestPrivate(source);
    }

    public static XDocument LoadFromWebRequest(this byte[] source)
        {
        return LoadFromWebRequestPrivate(source);
    }

    public static XDocument LoadFromWebRequest(this Stream source)
        {
        return LoadFromWebRequestPrivate(source);
    }

    public static XDocument LoadFromWebRequest(this MemoryStream source)
        {
        return LoadFromWebRequestPrivate(source);
    }

    public static XDocument LoadFromWebRequest(this TextReader source)
        {
        return LoadFromWebRequestPrivate(source);
    }

    public static XDocument LoadFromWebRequest(this FileInfo source)
        {
        return LoadFromWebRequestPrivate(source);
    }

    public static XDocument LoadFromWebRequest(this DirectoryInfo source)
        {
        return LoadFromWebRequestPrivate(source);
    }

    public static XDocument LoadFromWebRequest(this Uri source)
        {
        return LoadFromWebRequestPrivate(source);
    }

    public static XDocument LoadFromWebRequest(this HttpResponseMessage source)
        {
        return LoadFromWebRequestPrivate(source);
    }

    public static XDocument LoadFromWebRequest(this HttpContent source)
        {
        return LoadFromWebRequestPrivate(source);
    }

    public static XDocument LoadFromWebRequest(this JsonDocument source)
        {
        return LoadFromWebRequestPrivate(source);
    }

    public static XDocument LoadFromWebRequest(this IEnumerable<XElement> source)
        {
        return LoadFromWebRequestPrivate(source);
    }

    private static XDocument LoadFromWebRequestPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromWebRequest was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromWebRequest is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromWebRequest.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromWebRequest.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromWebRequest.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromWebRequest completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromWebRequest.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromWebRequest could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromWebRequest could not complete the requested XML operation.", exception);
        }
    }
}