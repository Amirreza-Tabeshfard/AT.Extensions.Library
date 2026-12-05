using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromOneDriveExtensions
    {
    public static XDocument LoadFromOneDrive(this object source)
        {
        return LoadFromOneDrivePrivate(source);
    }

    public static XDocument LoadFromOneDrive(this XDocument source)
        {
        return LoadFromOneDrivePrivate(source);
    }

    public static XDocument LoadFromOneDrive(this XElement source)
        {
        return LoadFromOneDrivePrivate(source);
    }

    public static XDocument LoadFromOneDrive(this XNode source)
        {
        return LoadFromOneDrivePrivate(source);
    }

    public static XDocument LoadFromOneDrive(this XContainer source)
        {
        return LoadFromOneDrivePrivate(source);
    }

    public static XDocument LoadFromOneDrive(this XmlDocument source)
        {
        return LoadFromOneDrivePrivate(source);
    }

    public static XDocument LoadFromOneDrive(this XmlElement source)
        {
        return LoadFromOneDrivePrivate(source);
    }

    public static XDocument LoadFromOneDrive(this XmlNode source)
        {
        return LoadFromOneDrivePrivate(source);
    }

    public static XDocument LoadFromOneDrive(this string source)
        {
        return LoadFromOneDrivePrivate(source);
    }

    public static XDocument LoadFromOneDrive(this StringBuilder source)
        {
        return LoadFromOneDrivePrivate(source);
    }

    public static XDocument LoadFromOneDrive(this char[] source)
        {
        return LoadFromOneDrivePrivate(source);
    }

    public static XDocument LoadFromOneDrive(this byte[] source)
        {
        return LoadFromOneDrivePrivate(source);
    }

    public static XDocument LoadFromOneDrive(this Stream source)
        {
        return LoadFromOneDrivePrivate(source);
    }

    public static XDocument LoadFromOneDrive(this MemoryStream source)
        {
        return LoadFromOneDrivePrivate(source);
    }

    public static XDocument LoadFromOneDrive(this TextReader source)
        {
        return LoadFromOneDrivePrivate(source);
    }

    public static XDocument LoadFromOneDrive(this FileInfo source)
        {
        return LoadFromOneDrivePrivate(source);
    }

    public static XDocument LoadFromOneDrive(this DirectoryInfo source)
        {
        return LoadFromOneDrivePrivate(source);
    }

    public static XDocument LoadFromOneDrive(this Uri source)
        {
        return LoadFromOneDrivePrivate(source);
    }

    public static XDocument LoadFromOneDrive(this HttpResponseMessage source)
        {
        return LoadFromOneDrivePrivate(source);
    }

    public static XDocument LoadFromOneDrive(this HttpContent source)
        {
        return LoadFromOneDrivePrivate(source);
    }

    public static XDocument LoadFromOneDrive(this JsonDocument source)
        {
        return LoadFromOneDrivePrivate(source);
    }

    public static XDocument LoadFromOneDrive(this IEnumerable<XElement> source)
        {
        return LoadFromOneDrivePrivate(source);
    }

    private static XDocument LoadFromOneDrivePrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromOneDrive was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromOneDrive is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromOneDrive.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromOneDrive.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromOneDrive.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromOneDrive completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromOneDrive.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromOneDrive could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromOneDrive could not complete the requested XML operation.", exception);
        }
    }
}