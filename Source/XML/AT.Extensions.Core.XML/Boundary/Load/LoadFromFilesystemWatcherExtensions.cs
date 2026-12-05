using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromFilesystemWatcherExtensions
    {
    public static XDocument LoadFromFilesystemWatcher(this object source)
        {
        return LoadFromFilesystemWatcherPrivate(source);
    }

    public static XDocument LoadFromFilesystemWatcher(this XDocument source)
        {
        return LoadFromFilesystemWatcherPrivate(source);
    }

    public static XDocument LoadFromFilesystemWatcher(this XElement source)
        {
        return LoadFromFilesystemWatcherPrivate(source);
    }

    public static XDocument LoadFromFilesystemWatcher(this XNode source)
        {
        return LoadFromFilesystemWatcherPrivate(source);
    }

    public static XDocument LoadFromFilesystemWatcher(this XContainer source)
        {
        return LoadFromFilesystemWatcherPrivate(source);
    }

    public static XDocument LoadFromFilesystemWatcher(this XmlDocument source)
        {
        return LoadFromFilesystemWatcherPrivate(source);
    }

    public static XDocument LoadFromFilesystemWatcher(this XmlElement source)
        {
        return LoadFromFilesystemWatcherPrivate(source);
    }

    public static XDocument LoadFromFilesystemWatcher(this XmlNode source)
        {
        return LoadFromFilesystemWatcherPrivate(source);
    }

    public static XDocument LoadFromFilesystemWatcher(this string source)
        {
        return LoadFromFilesystemWatcherPrivate(source);
    }

    public static XDocument LoadFromFilesystemWatcher(this StringBuilder source)
        {
        return LoadFromFilesystemWatcherPrivate(source);
    }

    public static XDocument LoadFromFilesystemWatcher(this char[] source)
        {
        return LoadFromFilesystemWatcherPrivate(source);
    }

    public static XDocument LoadFromFilesystemWatcher(this byte[] source)
        {
        return LoadFromFilesystemWatcherPrivate(source);
    }

    public static XDocument LoadFromFilesystemWatcher(this Stream source)
        {
        return LoadFromFilesystemWatcherPrivate(source);
    }

    public static XDocument LoadFromFilesystemWatcher(this MemoryStream source)
        {
        return LoadFromFilesystemWatcherPrivate(source);
    }

    public static XDocument LoadFromFilesystemWatcher(this TextReader source)
        {
        return LoadFromFilesystemWatcherPrivate(source);
    }

    public static XDocument LoadFromFilesystemWatcher(this FileInfo source)
        {
        return LoadFromFilesystemWatcherPrivate(source);
    }

    public static XDocument LoadFromFilesystemWatcher(this DirectoryInfo source)
        {
        return LoadFromFilesystemWatcherPrivate(source);
    }

    public static XDocument LoadFromFilesystemWatcher(this Uri source)
        {
        return LoadFromFilesystemWatcherPrivate(source);
    }

    public static XDocument LoadFromFilesystemWatcher(this HttpResponseMessage source)
        {
        return LoadFromFilesystemWatcherPrivate(source);
    }

    public static XDocument LoadFromFilesystemWatcher(this HttpContent source)
        {
        return LoadFromFilesystemWatcherPrivate(source);
    }

    public static XDocument LoadFromFilesystemWatcher(this JsonDocument source)
        {
        return LoadFromFilesystemWatcherPrivate(source);
    }

    public static XDocument LoadFromFilesystemWatcher(this IEnumerable<XElement> source)
        {
        return LoadFromFilesystemWatcherPrivate(source);
    }

    private static XDocument LoadFromFilesystemWatcherPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromFilesystemWatcher was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromFilesystemWatcher is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromFilesystemWatcher.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromFilesystemWatcher.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromFilesystemWatcher.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromFilesystemWatcher completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromFilesystemWatcher.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromFilesystemWatcher could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromFilesystemWatcher could not complete the requested XML operation.", exception);
        }
    }
}