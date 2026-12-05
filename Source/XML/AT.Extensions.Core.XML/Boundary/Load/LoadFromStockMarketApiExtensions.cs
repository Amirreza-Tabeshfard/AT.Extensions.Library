using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromStockMarketApiExtensions
    {
    public static XDocument LoadFromStockMarketApi(this object source)
        {
        return LoadFromStockMarketApiPrivate(source);
    }

    public static XDocument LoadFromStockMarketApi(this XDocument source)
        {
        return LoadFromStockMarketApiPrivate(source);
    }

    public static XDocument LoadFromStockMarketApi(this XElement source)
        {
        return LoadFromStockMarketApiPrivate(source);
    }

    public static XDocument LoadFromStockMarketApi(this XNode source)
        {
        return LoadFromStockMarketApiPrivate(source);
    }

    public static XDocument LoadFromStockMarketApi(this XContainer source)
        {
        return LoadFromStockMarketApiPrivate(source);
    }

    public static XDocument LoadFromStockMarketApi(this XmlDocument source)
        {
        return LoadFromStockMarketApiPrivate(source);
    }

    public static XDocument LoadFromStockMarketApi(this XmlElement source)
        {
        return LoadFromStockMarketApiPrivate(source);
    }

    public static XDocument LoadFromStockMarketApi(this XmlNode source)
        {
        return LoadFromStockMarketApiPrivate(source);
    }

    public static XDocument LoadFromStockMarketApi(this string source)
        {
        return LoadFromStockMarketApiPrivate(source);
    }

    public static XDocument LoadFromStockMarketApi(this StringBuilder source)
        {
        return LoadFromStockMarketApiPrivate(source);
    }

    public static XDocument LoadFromStockMarketApi(this char[] source)
        {
        return LoadFromStockMarketApiPrivate(source);
    }

    public static XDocument LoadFromStockMarketApi(this byte[] source)
        {
        return LoadFromStockMarketApiPrivate(source);
    }

    public static XDocument LoadFromStockMarketApi(this Stream source)
        {
        return LoadFromStockMarketApiPrivate(source);
    }

    public static XDocument LoadFromStockMarketApi(this MemoryStream source)
        {
        return LoadFromStockMarketApiPrivate(source);
    }

    public static XDocument LoadFromStockMarketApi(this TextReader source)
        {
        return LoadFromStockMarketApiPrivate(source);
    }

    public static XDocument LoadFromStockMarketApi(this FileInfo source)
        {
        return LoadFromStockMarketApiPrivate(source);
    }

    public static XDocument LoadFromStockMarketApi(this DirectoryInfo source)
        {
        return LoadFromStockMarketApiPrivate(source);
    }

    public static XDocument LoadFromStockMarketApi(this Uri source)
        {
        return LoadFromStockMarketApiPrivate(source);
    }

    public static XDocument LoadFromStockMarketApi(this HttpResponseMessage source)
        {
        return LoadFromStockMarketApiPrivate(source);
    }

    public static XDocument LoadFromStockMarketApi(this HttpContent source)
        {
        return LoadFromStockMarketApiPrivate(source);
    }

    public static XDocument LoadFromStockMarketApi(this JsonDocument source)
        {
        return LoadFromStockMarketApiPrivate(source);
    }

    public static XDocument LoadFromStockMarketApi(this IEnumerable<XElement> source)
        {
        return LoadFromStockMarketApiPrivate(source);
    }

    private static XDocument LoadFromStockMarketApiPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromStockMarketApi was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromStockMarketApi is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromStockMarketApi.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromStockMarketApi.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromStockMarketApi.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromStockMarketApi completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromStockMarketApi.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromStockMarketApi could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromStockMarketApi could not complete the requested XML operation.", exception);
        }
    }
}