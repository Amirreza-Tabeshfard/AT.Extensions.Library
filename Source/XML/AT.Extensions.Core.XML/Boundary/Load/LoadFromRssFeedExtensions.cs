using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromRssFeedExtensions
    {
    public static XDocument LoadFromRssFeed(this object source)
        {
        return LoadFromRssFeedPrivate(source);
    }

    public static XDocument LoadFromRssFeed(this XDocument source)
        {
        return LoadFromRssFeedPrivate(source);
    }

    public static XDocument LoadFromRssFeed(this XElement source)
        {
        return LoadFromRssFeedPrivate(source);
    }

    public static XDocument LoadFromRssFeed(this XNode source)
        {
        return LoadFromRssFeedPrivate(source);
    }

    public static XDocument LoadFromRssFeed(this XContainer source)
        {
        return LoadFromRssFeedPrivate(source);
    }

    public static XDocument LoadFromRssFeed(this XmlDocument source)
        {
        return LoadFromRssFeedPrivate(source);
    }

    public static XDocument LoadFromRssFeed(this XmlElement source)
        {
        return LoadFromRssFeedPrivate(source);
    }

    public static XDocument LoadFromRssFeed(this XmlNode source)
        {
        return LoadFromRssFeedPrivate(source);
    }

    public static XDocument LoadFromRssFeed(this string source)
        {
        return LoadFromRssFeedPrivate(source);
    }

    public static XDocument LoadFromRssFeed(this StringBuilder source)
        {
        return LoadFromRssFeedPrivate(source);
    }

    public static XDocument LoadFromRssFeed(this char[] source)
        {
        return LoadFromRssFeedPrivate(source);
    }

    public static XDocument LoadFromRssFeed(this byte[] source)
        {
        return LoadFromRssFeedPrivate(source);
    }

    public static XDocument LoadFromRssFeed(this Stream source)
        {
        return LoadFromRssFeedPrivate(source);
    }

    public static XDocument LoadFromRssFeed(this MemoryStream source)
        {
        return LoadFromRssFeedPrivate(source);
    }

    public static XDocument LoadFromRssFeed(this TextReader source)
        {
        return LoadFromRssFeedPrivate(source);
    }

    public static XDocument LoadFromRssFeed(this FileInfo source)
        {
        return LoadFromRssFeedPrivate(source);
    }

    public static XDocument LoadFromRssFeed(this DirectoryInfo source)
        {
        return LoadFromRssFeedPrivate(source);
    }

    public static XDocument LoadFromRssFeed(this Uri source)
        {
        return LoadFromRssFeedPrivate(source);
    }

    public static XDocument LoadFromRssFeed(this HttpResponseMessage source)
        {
        return LoadFromRssFeedPrivate(source);
    }

    public static XDocument LoadFromRssFeed(this HttpContent source)
        {
        return LoadFromRssFeedPrivate(source);
    }

    public static XDocument LoadFromRssFeed(this JsonDocument source)
        {
        return LoadFromRssFeedPrivate(source);
    }

    public static XDocument LoadFromRssFeed(this IEnumerable<XElement> source)
        {
        return LoadFromRssFeedPrivate(source);
    }

    private static XDocument LoadFromRssFeedPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromRssFeed was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromRssFeed is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromRssFeed.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromRssFeed.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromRssFeed.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromRssFeed completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromRssFeed.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromRssFeed could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromRssFeed could not complete the requested XML operation.", exception);
        }
    }
}