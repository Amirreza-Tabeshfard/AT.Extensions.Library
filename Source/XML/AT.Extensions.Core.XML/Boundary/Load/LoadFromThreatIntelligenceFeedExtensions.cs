using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromThreatIntelligenceFeedExtensions
    {
    public static XDocument LoadFromThreatIntelligenceFeed(this object source)
        {
        return LoadFromThreatIntelligenceFeedPrivate(source);
    }

    public static XDocument LoadFromThreatIntelligenceFeed(this XDocument source)
        {
        return LoadFromThreatIntelligenceFeedPrivate(source);
    }

    public static XDocument LoadFromThreatIntelligenceFeed(this XElement source)
        {
        return LoadFromThreatIntelligenceFeedPrivate(source);
    }

    public static XDocument LoadFromThreatIntelligenceFeed(this XNode source)
        {
        return LoadFromThreatIntelligenceFeedPrivate(source);
    }

    public static XDocument LoadFromThreatIntelligenceFeed(this XContainer source)
        {
        return LoadFromThreatIntelligenceFeedPrivate(source);
    }

    public static XDocument LoadFromThreatIntelligenceFeed(this XmlDocument source)
        {
        return LoadFromThreatIntelligenceFeedPrivate(source);
    }

    public static XDocument LoadFromThreatIntelligenceFeed(this XmlElement source)
        {
        return LoadFromThreatIntelligenceFeedPrivate(source);
    }

    public static XDocument LoadFromThreatIntelligenceFeed(this XmlNode source)
        {
        return LoadFromThreatIntelligenceFeedPrivate(source);
    }

    public static XDocument LoadFromThreatIntelligenceFeed(this string source)
        {
        return LoadFromThreatIntelligenceFeedPrivate(source);
    }

    public static XDocument LoadFromThreatIntelligenceFeed(this StringBuilder source)
        {
        return LoadFromThreatIntelligenceFeedPrivate(source);
    }

    public static XDocument LoadFromThreatIntelligenceFeed(this char[] source)
        {
        return LoadFromThreatIntelligenceFeedPrivate(source);
    }

    public static XDocument LoadFromThreatIntelligenceFeed(this byte[] source)
        {
        return LoadFromThreatIntelligenceFeedPrivate(source);
    }

    public static XDocument LoadFromThreatIntelligenceFeed(this Stream source)
        {
        return LoadFromThreatIntelligenceFeedPrivate(source);
    }

    public static XDocument LoadFromThreatIntelligenceFeed(this MemoryStream source)
        {
        return LoadFromThreatIntelligenceFeedPrivate(source);
    }

    public static XDocument LoadFromThreatIntelligenceFeed(this TextReader source)
        {
        return LoadFromThreatIntelligenceFeedPrivate(source);
    }

    public static XDocument LoadFromThreatIntelligenceFeed(this FileInfo source)
        {
        return LoadFromThreatIntelligenceFeedPrivate(source);
    }

    public static XDocument LoadFromThreatIntelligenceFeed(this DirectoryInfo source)
        {
        return LoadFromThreatIntelligenceFeedPrivate(source);
    }

    public static XDocument LoadFromThreatIntelligenceFeed(this Uri source)
        {
        return LoadFromThreatIntelligenceFeedPrivate(source);
    }

    public static XDocument LoadFromThreatIntelligenceFeed(this HttpResponseMessage source)
        {
        return LoadFromThreatIntelligenceFeedPrivate(source);
    }

    public static XDocument LoadFromThreatIntelligenceFeed(this HttpContent source)
        {
        return LoadFromThreatIntelligenceFeedPrivate(source);
    }

    public static XDocument LoadFromThreatIntelligenceFeed(this JsonDocument source)
        {
        return LoadFromThreatIntelligenceFeedPrivate(source);
    }

    public static XDocument LoadFromThreatIntelligenceFeed(this IEnumerable<XElement> source)
        {
        return LoadFromThreatIntelligenceFeedPrivate(source);
    }

    private static XDocument LoadFromThreatIntelligenceFeedPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromThreatIntelligenceFeed was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromThreatIntelligenceFeed is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromThreatIntelligenceFeed.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromThreatIntelligenceFeed.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromThreatIntelligenceFeed.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromThreatIntelligenceFeed completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromThreatIntelligenceFeed.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromThreatIntelligenceFeed could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromThreatIntelligenceFeed could not complete the requested XML operation.", exception);
        }
    }
}