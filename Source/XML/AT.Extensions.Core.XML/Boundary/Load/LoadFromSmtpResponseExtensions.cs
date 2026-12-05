using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromSmtpResponseExtensions
    {
    public static XDocument LoadFromSmtpResponse(this object source)
        {
        return LoadFromSmtpResponsePrivate(source);
    }

    public static XDocument LoadFromSmtpResponse(this XDocument source)
        {
        return LoadFromSmtpResponsePrivate(source);
    }

    public static XDocument LoadFromSmtpResponse(this XElement source)
        {
        return LoadFromSmtpResponsePrivate(source);
    }

    public static XDocument LoadFromSmtpResponse(this XNode source)
        {
        return LoadFromSmtpResponsePrivate(source);
    }

    public static XDocument LoadFromSmtpResponse(this XContainer source)
        {
        return LoadFromSmtpResponsePrivate(source);
    }

    public static XDocument LoadFromSmtpResponse(this XmlDocument source)
        {
        return LoadFromSmtpResponsePrivate(source);
    }

    public static XDocument LoadFromSmtpResponse(this XmlElement source)
        {
        return LoadFromSmtpResponsePrivate(source);
    }

    public static XDocument LoadFromSmtpResponse(this XmlNode source)
        {
        return LoadFromSmtpResponsePrivate(source);
    }

    public static XDocument LoadFromSmtpResponse(this string source)
        {
        return LoadFromSmtpResponsePrivate(source);
    }

    public static XDocument LoadFromSmtpResponse(this StringBuilder source)
        {
        return LoadFromSmtpResponsePrivate(source);
    }

    public static XDocument LoadFromSmtpResponse(this char[] source)
        {
        return LoadFromSmtpResponsePrivate(source);
    }

    public static XDocument LoadFromSmtpResponse(this byte[] source)
        {
        return LoadFromSmtpResponsePrivate(source);
    }

    public static XDocument LoadFromSmtpResponse(this Stream source)
        {
        return LoadFromSmtpResponsePrivate(source);
    }

    public static XDocument LoadFromSmtpResponse(this MemoryStream source)
        {
        return LoadFromSmtpResponsePrivate(source);
    }

    public static XDocument LoadFromSmtpResponse(this TextReader source)
        {
        return LoadFromSmtpResponsePrivate(source);
    }

    public static XDocument LoadFromSmtpResponse(this FileInfo source)
        {
        return LoadFromSmtpResponsePrivate(source);
    }

    public static XDocument LoadFromSmtpResponse(this DirectoryInfo source)
        {
        return LoadFromSmtpResponsePrivate(source);
    }

    public static XDocument LoadFromSmtpResponse(this Uri source)
        {
        return LoadFromSmtpResponsePrivate(source);
    }

    public static XDocument LoadFromSmtpResponse(this HttpResponseMessage source)
        {
        return LoadFromSmtpResponsePrivate(source);
    }

    public static XDocument LoadFromSmtpResponse(this HttpContent source)
        {
        return LoadFromSmtpResponsePrivate(source);
    }

    public static XDocument LoadFromSmtpResponse(this JsonDocument source)
        {
        return LoadFromSmtpResponsePrivate(source);
    }

    public static XDocument LoadFromSmtpResponse(this IEnumerable<XElement> source)
        {
        return LoadFromSmtpResponsePrivate(source);
    }

    private static XDocument LoadFromSmtpResponsePrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromSmtpResponse was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromSmtpResponse is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromSmtpResponse.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromSmtpResponse.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromSmtpResponse.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromSmtpResponse completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromSmtpResponse.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromSmtpResponse could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromSmtpResponse could not complete the requested XML operation.", exception);
        }
    }
}