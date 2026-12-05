using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromImapServerExtensions
    {
    public static XDocument LoadFromImapServer(this object source)
        {
        return LoadFromImapServerPrivate(source);
    }

    public static XDocument LoadFromImapServer(this XDocument source)
        {
        return LoadFromImapServerPrivate(source);
    }

    public static XDocument LoadFromImapServer(this XElement source)
        {
        return LoadFromImapServerPrivate(source);
    }

    public static XDocument LoadFromImapServer(this XNode source)
        {
        return LoadFromImapServerPrivate(source);
    }

    public static XDocument LoadFromImapServer(this XContainer source)
        {
        return LoadFromImapServerPrivate(source);
    }

    public static XDocument LoadFromImapServer(this XmlDocument source)
        {
        return LoadFromImapServerPrivate(source);
    }

    public static XDocument LoadFromImapServer(this XmlElement source)
        {
        return LoadFromImapServerPrivate(source);
    }

    public static XDocument LoadFromImapServer(this XmlNode source)
        {
        return LoadFromImapServerPrivate(source);
    }

    public static XDocument LoadFromImapServer(this string source)
        {
        return LoadFromImapServerPrivate(source);
    }

    public static XDocument LoadFromImapServer(this StringBuilder source)
        {
        return LoadFromImapServerPrivate(source);
    }

    public static XDocument LoadFromImapServer(this char[] source)
        {
        return LoadFromImapServerPrivate(source);
    }

    public static XDocument LoadFromImapServer(this byte[] source)
        {
        return LoadFromImapServerPrivate(source);
    }

    public static XDocument LoadFromImapServer(this Stream source)
        {
        return LoadFromImapServerPrivate(source);
    }

    public static XDocument LoadFromImapServer(this MemoryStream source)
        {
        return LoadFromImapServerPrivate(source);
    }

    public static XDocument LoadFromImapServer(this TextReader source)
        {
        return LoadFromImapServerPrivate(source);
    }

    public static XDocument LoadFromImapServer(this FileInfo source)
        {
        return LoadFromImapServerPrivate(source);
    }

    public static XDocument LoadFromImapServer(this DirectoryInfo source)
        {
        return LoadFromImapServerPrivate(source);
    }

    public static XDocument LoadFromImapServer(this Uri source)
        {
        return LoadFromImapServerPrivate(source);
    }

    public static XDocument LoadFromImapServer(this HttpResponseMessage source)
        {
        return LoadFromImapServerPrivate(source);
    }

    public static XDocument LoadFromImapServer(this HttpContent source)
        {
        return LoadFromImapServerPrivate(source);
    }

    public static XDocument LoadFromImapServer(this JsonDocument source)
        {
        return LoadFromImapServerPrivate(source);
    }

    public static XDocument LoadFromImapServer(this IEnumerable<XElement> source)
        {
        return LoadFromImapServerPrivate(source);
    }

    private static XDocument LoadFromImapServerPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromImapServer was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromImapServer is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromImapServer.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromImapServer.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromImapServer.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromImapServer completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromImapServer.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromImapServer could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromImapServer could not complete the requested XML operation.", exception);
        }
    }
}