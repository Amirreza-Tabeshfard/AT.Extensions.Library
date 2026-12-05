using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromWeatherApiExtensions
    {
    public static XDocument LoadFromWeatherApi(this object source)
        {
        return LoadFromWeatherApiPrivate(source);
    }

    public static XDocument LoadFromWeatherApi(this XDocument source)
        {
        return LoadFromWeatherApiPrivate(source);
    }

    public static XDocument LoadFromWeatherApi(this XElement source)
        {
        return LoadFromWeatherApiPrivate(source);
    }

    public static XDocument LoadFromWeatherApi(this XNode source)
        {
        return LoadFromWeatherApiPrivate(source);
    }

    public static XDocument LoadFromWeatherApi(this XContainer source)
        {
        return LoadFromWeatherApiPrivate(source);
    }

    public static XDocument LoadFromWeatherApi(this XmlDocument source)
        {
        return LoadFromWeatherApiPrivate(source);
    }

    public static XDocument LoadFromWeatherApi(this XmlElement source)
        {
        return LoadFromWeatherApiPrivate(source);
    }

    public static XDocument LoadFromWeatherApi(this XmlNode source)
        {
        return LoadFromWeatherApiPrivate(source);
    }

    public static XDocument LoadFromWeatherApi(this string source)
        {
        return LoadFromWeatherApiPrivate(source);
    }

    public static XDocument LoadFromWeatherApi(this StringBuilder source)
        {
        return LoadFromWeatherApiPrivate(source);
    }

    public static XDocument LoadFromWeatherApi(this char[] source)
        {
        return LoadFromWeatherApiPrivate(source);
    }

    public static XDocument LoadFromWeatherApi(this byte[] source)
        {
        return LoadFromWeatherApiPrivate(source);
    }

    public static XDocument LoadFromWeatherApi(this Stream source)
        {
        return LoadFromWeatherApiPrivate(source);
    }

    public static XDocument LoadFromWeatherApi(this MemoryStream source)
        {
        return LoadFromWeatherApiPrivate(source);
    }

    public static XDocument LoadFromWeatherApi(this TextReader source)
        {
        return LoadFromWeatherApiPrivate(source);
    }

    public static XDocument LoadFromWeatherApi(this FileInfo source)
        {
        return LoadFromWeatherApiPrivate(source);
    }

    public static XDocument LoadFromWeatherApi(this DirectoryInfo source)
        {
        return LoadFromWeatherApiPrivate(source);
    }

    public static XDocument LoadFromWeatherApi(this Uri source)
        {
        return LoadFromWeatherApiPrivate(source);
    }

    public static XDocument LoadFromWeatherApi(this HttpResponseMessage source)
        {
        return LoadFromWeatherApiPrivate(source);
    }

    public static XDocument LoadFromWeatherApi(this HttpContent source)
        {
        return LoadFromWeatherApiPrivate(source);
    }

    public static XDocument LoadFromWeatherApi(this JsonDocument source)
        {
        return LoadFromWeatherApiPrivate(source);
    }

    public static XDocument LoadFromWeatherApi(this IEnumerable<XElement> source)
        {
        return LoadFromWeatherApiPrivate(source);
    }

    private static XDocument LoadFromWeatherApiPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromWeatherApi was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromWeatherApi is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromWeatherApi.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromWeatherApi.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromWeatherApi.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromWeatherApi completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromWeatherApi.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromWeatherApi could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromWeatherApi could not complete the requested XML operation.", exception);
        }
    }
}