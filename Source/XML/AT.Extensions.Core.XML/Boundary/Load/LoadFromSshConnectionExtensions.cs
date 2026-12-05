using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromSshConnectionExtensions
    {
    public static XDocument LoadFromSshConnection(this object source)
        {
        return LoadFromSshConnectionPrivate(source);
    }

    public static XDocument LoadFromSshConnection(this XDocument source)
        {
        return LoadFromSshConnectionPrivate(source);
    }

    public static XDocument LoadFromSshConnection(this XElement source)
        {
        return LoadFromSshConnectionPrivate(source);
    }

    public static XDocument LoadFromSshConnection(this XNode source)
        {
        return LoadFromSshConnectionPrivate(source);
    }

    public static XDocument LoadFromSshConnection(this XContainer source)
        {
        return LoadFromSshConnectionPrivate(source);
    }

    public static XDocument LoadFromSshConnection(this XmlDocument source)
        {
        return LoadFromSshConnectionPrivate(source);
    }

    public static XDocument LoadFromSshConnection(this XmlElement source)
        {
        return LoadFromSshConnectionPrivate(source);
    }

    public static XDocument LoadFromSshConnection(this XmlNode source)
        {
        return LoadFromSshConnectionPrivate(source);
    }

    public static XDocument LoadFromSshConnection(this string source)
        {
        return LoadFromSshConnectionPrivate(source);
    }

    public static XDocument LoadFromSshConnection(this StringBuilder source)
        {
        return LoadFromSshConnectionPrivate(source);
    }

    public static XDocument LoadFromSshConnection(this char[] source)
        {
        return LoadFromSshConnectionPrivate(source);
    }

    public static XDocument LoadFromSshConnection(this byte[] source)
        {
        return LoadFromSshConnectionPrivate(source);
    }

    public static XDocument LoadFromSshConnection(this Stream source)
        {
        return LoadFromSshConnectionPrivate(source);
    }

    public static XDocument LoadFromSshConnection(this MemoryStream source)
        {
        return LoadFromSshConnectionPrivate(source);
    }

    public static XDocument LoadFromSshConnection(this TextReader source)
        {
        return LoadFromSshConnectionPrivate(source);
    }

    public static XDocument LoadFromSshConnection(this FileInfo source)
        {
        return LoadFromSshConnectionPrivate(source);
    }

    public static XDocument LoadFromSshConnection(this DirectoryInfo source)
        {
        return LoadFromSshConnectionPrivate(source);
    }

    public static XDocument LoadFromSshConnection(this Uri source)
        {
        return LoadFromSshConnectionPrivate(source);
    }

    public static XDocument LoadFromSshConnection(this HttpResponseMessage source)
        {
        return LoadFromSshConnectionPrivate(source);
    }

    public static XDocument LoadFromSshConnection(this HttpContent source)
        {
        return LoadFromSshConnectionPrivate(source);
    }

    public static XDocument LoadFromSshConnection(this JsonDocument source)
        {
        return LoadFromSshConnectionPrivate(source);
    }

    public static XDocument LoadFromSshConnection(this IEnumerable<XElement> source)
        {
        return LoadFromSshConnectionPrivate(source);
    }

    private static XDocument LoadFromSshConnectionPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromSshConnection was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromSshConnection is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromSshConnection.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromSshConnection.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromSshConnection.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromSshConnection completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromSshConnection.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromSshConnection could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromSshConnection could not complete the requested XML operation.", exception);
        }
    }
}