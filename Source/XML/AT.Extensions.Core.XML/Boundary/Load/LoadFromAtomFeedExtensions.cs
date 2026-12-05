using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromAtomFeedExtensions
    {
    public static XDocument LoadFromAtomFeed(this object source)
        {
        return LoadFromAtomFeedPrivate(source);
    }

    public static XDocument LoadFromAtomFeed(this XDocument source)
        {
        return LoadFromAtomFeedPrivate(source);
    }

    public static XDocument LoadFromAtomFeed(this XElement source)
        {
        return LoadFromAtomFeedPrivate(source);
    }

    public static XDocument LoadFromAtomFeed(this XNode source)
        {
        return LoadFromAtomFeedPrivate(source);
    }

    public static XDocument LoadFromAtomFeed(this XContainer source)
        {
        return LoadFromAtomFeedPrivate(source);
    }

    public static XDocument LoadFromAtomFeed(this XmlDocument source)
        {
        return LoadFromAtomFeedPrivate(source);
    }

    public static XDocument LoadFromAtomFeed(this XmlElement source)
        {
        return LoadFromAtomFeedPrivate(source);
    }

    public static XDocument LoadFromAtomFeed(this XmlNode source)
        {
        return LoadFromAtomFeedPrivate(source);
    }

    public static XDocument LoadFromAtomFeed(this string source)
        {
        return LoadFromAtomFeedPrivate(source);
    }

    public static XDocument LoadFromAtomFeed(this StringBuilder source)
        {
        return LoadFromAtomFeedPrivate(source);
    }

    public static XDocument LoadFromAtomFeed(this char[] source)
        {
        return LoadFromAtomFeedPrivate(source);
    }

    public static XDocument LoadFromAtomFeed(this byte[] source)
        {
        return LoadFromAtomFeedPrivate(source);
    }

    public static XDocument LoadFromAtomFeed(this Stream source)
        {
        return LoadFromAtomFeedPrivate(source);
    }

    public static XDocument LoadFromAtomFeed(this MemoryStream source)
        {
        return LoadFromAtomFeedPrivate(source);
    }

    public static XDocument LoadFromAtomFeed(this TextReader source)
        {
        return LoadFromAtomFeedPrivate(source);
    }

    public static XDocument LoadFromAtomFeed(this FileInfo source)
        {
        return LoadFromAtomFeedPrivate(source);
    }

    public static XDocument LoadFromAtomFeed(this DirectoryInfo source)
        {
        return LoadFromAtomFeedPrivate(source);
    }

    public static XDocument LoadFromAtomFeed(this Uri source)
        {
        return LoadFromAtomFeedPrivate(source);
    }

    public static XDocument LoadFromAtomFeed(this HttpResponseMessage source)
        {
        return LoadFromAtomFeedPrivate(source);
    }

    public static XDocument LoadFromAtomFeed(this HttpContent source)
        {
        return LoadFromAtomFeedPrivate(source);
    }

    public static XDocument LoadFromAtomFeed(this JsonDocument source)
        {
        return LoadFromAtomFeedPrivate(source);
    }

    public static XDocument LoadFromAtomFeed(this IEnumerable<XElement> source)
        {
        return LoadFromAtomFeedPrivate(source);
    }

    private static XDocument LoadFromAtomFeedPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromAtomFeed was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromAtomFeed is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromAtomFeed.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromAtomFeed.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromAtomFeed.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromAtomFeed completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromAtomFeed.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromAtomFeed could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromAtomFeed could not complete the requested XML operation.", exception);
        }
    }
}