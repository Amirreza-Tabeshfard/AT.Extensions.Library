using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromGameSaveFileExtensions
    {
    public static XDocument LoadFromGameSaveFile(this object source)
        {
        return LoadFromGameSaveFilePrivate(source);
    }

    public static XDocument LoadFromGameSaveFile(this XDocument source)
        {
        return LoadFromGameSaveFilePrivate(source);
    }

    public static XDocument LoadFromGameSaveFile(this XElement source)
        {
        return LoadFromGameSaveFilePrivate(source);
    }

    public static XDocument LoadFromGameSaveFile(this XNode source)
        {
        return LoadFromGameSaveFilePrivate(source);
    }

    public static XDocument LoadFromGameSaveFile(this XContainer source)
        {
        return LoadFromGameSaveFilePrivate(source);
    }

    public static XDocument LoadFromGameSaveFile(this XmlDocument source)
        {
        return LoadFromGameSaveFilePrivate(source);
    }

    public static XDocument LoadFromGameSaveFile(this XmlElement source)
        {
        return LoadFromGameSaveFilePrivate(source);
    }

    public static XDocument LoadFromGameSaveFile(this XmlNode source)
        {
        return LoadFromGameSaveFilePrivate(source);
    }

    public static XDocument LoadFromGameSaveFile(this string source)
        {
        return LoadFromGameSaveFilePrivate(source);
    }

    public static XDocument LoadFromGameSaveFile(this StringBuilder source)
        {
        return LoadFromGameSaveFilePrivate(source);
    }

    public static XDocument LoadFromGameSaveFile(this char[] source)
        {
        return LoadFromGameSaveFilePrivate(source);
    }

    public static XDocument LoadFromGameSaveFile(this byte[] source)
        {
        return LoadFromGameSaveFilePrivate(source);
    }

    public static XDocument LoadFromGameSaveFile(this Stream source)
        {
        return LoadFromGameSaveFilePrivate(source);
    }

    public static XDocument LoadFromGameSaveFile(this MemoryStream source)
        {
        return LoadFromGameSaveFilePrivate(source);
    }

    public static XDocument LoadFromGameSaveFile(this TextReader source)
        {
        return LoadFromGameSaveFilePrivate(source);
    }

    public static XDocument LoadFromGameSaveFile(this FileInfo source)
        {
        return LoadFromGameSaveFilePrivate(source);
    }

    public static XDocument LoadFromGameSaveFile(this DirectoryInfo source)
        {
        return LoadFromGameSaveFilePrivate(source);
    }

    public static XDocument LoadFromGameSaveFile(this Uri source)
        {
        return LoadFromGameSaveFilePrivate(source);
    }

    public static XDocument LoadFromGameSaveFile(this HttpResponseMessage source)
        {
        return LoadFromGameSaveFilePrivate(source);
    }

    public static XDocument LoadFromGameSaveFile(this HttpContent source)
        {
        return LoadFromGameSaveFilePrivate(source);
    }

    public static XDocument LoadFromGameSaveFile(this JsonDocument source)
        {
        return LoadFromGameSaveFilePrivate(source);
    }

    public static XDocument LoadFromGameSaveFile(this IEnumerable<XElement> source)
        {
        return LoadFromGameSaveFilePrivate(source);
    }

    private static XDocument LoadFromGameSaveFilePrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromGameSaveFile was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromGameSaveFile is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromGameSaveFile.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromGameSaveFile.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromGameSaveFile.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromGameSaveFile completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromGameSaveFile.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromGameSaveFile could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromGameSaveFile could not complete the requested XML operation.", exception);
        }
    }
}