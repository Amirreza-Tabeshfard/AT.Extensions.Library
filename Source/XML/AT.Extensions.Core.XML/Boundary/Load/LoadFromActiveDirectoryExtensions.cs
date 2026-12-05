using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromActiveDirectoryExtensions
    {
    public static XDocument LoadFromActiveDirectory(this object source)
        {
        return LoadFromActiveDirectoryPrivate(source);
    }

    public static XDocument LoadFromActiveDirectory(this XDocument source)
        {
        return LoadFromActiveDirectoryPrivate(source);
    }

    public static XDocument LoadFromActiveDirectory(this XElement source)
        {
        return LoadFromActiveDirectoryPrivate(source);
    }

    public static XDocument LoadFromActiveDirectory(this XNode source)
        {
        return LoadFromActiveDirectoryPrivate(source);
    }

    public static XDocument LoadFromActiveDirectory(this XContainer source)
        {
        return LoadFromActiveDirectoryPrivate(source);
    }

    public static XDocument LoadFromActiveDirectory(this XmlDocument source)
        {
        return LoadFromActiveDirectoryPrivate(source);
    }

    public static XDocument LoadFromActiveDirectory(this XmlElement source)
        {
        return LoadFromActiveDirectoryPrivate(source);
    }

    public static XDocument LoadFromActiveDirectory(this XmlNode source)
        {
        return LoadFromActiveDirectoryPrivate(source);
    }

    public static XDocument LoadFromActiveDirectory(this string source)
        {
        return LoadFromActiveDirectoryPrivate(source);
    }

    public static XDocument LoadFromActiveDirectory(this StringBuilder source)
        {
        return LoadFromActiveDirectoryPrivate(source);
    }

    public static XDocument LoadFromActiveDirectory(this char[] source)
        {
        return LoadFromActiveDirectoryPrivate(source);
    }

    public static XDocument LoadFromActiveDirectory(this byte[] source)
        {
        return LoadFromActiveDirectoryPrivate(source);
    }

    public static XDocument LoadFromActiveDirectory(this Stream source)
        {
        return LoadFromActiveDirectoryPrivate(source);
    }

    public static XDocument LoadFromActiveDirectory(this MemoryStream source)
        {
        return LoadFromActiveDirectoryPrivate(source);
    }

    public static XDocument LoadFromActiveDirectory(this TextReader source)
        {
        return LoadFromActiveDirectoryPrivate(source);
    }

    public static XDocument LoadFromActiveDirectory(this FileInfo source)
        {
        return LoadFromActiveDirectoryPrivate(source);
    }

    public static XDocument LoadFromActiveDirectory(this DirectoryInfo source)
        {
        return LoadFromActiveDirectoryPrivate(source);
    }

    public static XDocument LoadFromActiveDirectory(this Uri source)
        {
        return LoadFromActiveDirectoryPrivate(source);
    }

    public static XDocument LoadFromActiveDirectory(this HttpResponseMessage source)
        {
        return LoadFromActiveDirectoryPrivate(source);
    }

    public static XDocument LoadFromActiveDirectory(this HttpContent source)
        {
        return LoadFromActiveDirectoryPrivate(source);
    }

    public static XDocument LoadFromActiveDirectory(this JsonDocument source)
        {
        return LoadFromActiveDirectoryPrivate(source);
    }

    public static XDocument LoadFromActiveDirectory(this IEnumerable<XElement> source)
        {
        return LoadFromActiveDirectoryPrivate(source);
    }

    private static XDocument LoadFromActiveDirectoryPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromActiveDirectory was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromActiveDirectory is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromActiveDirectory.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromActiveDirectory.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromActiveDirectory.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromActiveDirectory completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromActiveDirectory.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromActiveDirectory could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromActiveDirectory could not complete the requested XML operation.", exception);
        }
    }
}