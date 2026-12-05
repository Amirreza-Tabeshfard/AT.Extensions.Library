using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromGoogleDriveExtensions
    {
    public static XDocument LoadFromGoogleDrive(this object source)
        {
        return LoadFromGoogleDrivePrivate(source);
    }

    public static XDocument LoadFromGoogleDrive(this XDocument source)
        {
        return LoadFromGoogleDrivePrivate(source);
    }

    public static XDocument LoadFromGoogleDrive(this XElement source)
        {
        return LoadFromGoogleDrivePrivate(source);
    }

    public static XDocument LoadFromGoogleDrive(this XNode source)
        {
        return LoadFromGoogleDrivePrivate(source);
    }

    public static XDocument LoadFromGoogleDrive(this XContainer source)
        {
        return LoadFromGoogleDrivePrivate(source);
    }

    public static XDocument LoadFromGoogleDrive(this XmlDocument source)
        {
        return LoadFromGoogleDrivePrivate(source);
    }

    public static XDocument LoadFromGoogleDrive(this XmlElement source)
        {
        return LoadFromGoogleDrivePrivate(source);
    }

    public static XDocument LoadFromGoogleDrive(this XmlNode source)
        {
        return LoadFromGoogleDrivePrivate(source);
    }

    public static XDocument LoadFromGoogleDrive(this string source)
        {
        return LoadFromGoogleDrivePrivate(source);
    }

    public static XDocument LoadFromGoogleDrive(this StringBuilder source)
        {
        return LoadFromGoogleDrivePrivate(source);
    }

    public static XDocument LoadFromGoogleDrive(this char[] source)
        {
        return LoadFromGoogleDrivePrivate(source);
    }

    public static XDocument LoadFromGoogleDrive(this byte[] source)
        {
        return LoadFromGoogleDrivePrivate(source);
    }

    public static XDocument LoadFromGoogleDrive(this Stream source)
        {
        return LoadFromGoogleDrivePrivate(source);
    }

    public static XDocument LoadFromGoogleDrive(this MemoryStream source)
        {
        return LoadFromGoogleDrivePrivate(source);
    }

    public static XDocument LoadFromGoogleDrive(this TextReader source)
        {
        return LoadFromGoogleDrivePrivate(source);
    }

    public static XDocument LoadFromGoogleDrive(this FileInfo source)
        {
        return LoadFromGoogleDrivePrivate(source);
    }

    public static XDocument LoadFromGoogleDrive(this DirectoryInfo source)
        {
        return LoadFromGoogleDrivePrivate(source);
    }

    public static XDocument LoadFromGoogleDrive(this Uri source)
        {
        return LoadFromGoogleDrivePrivate(source);
    }

    public static XDocument LoadFromGoogleDrive(this HttpResponseMessage source)
        {
        return LoadFromGoogleDrivePrivate(source);
    }

    public static XDocument LoadFromGoogleDrive(this HttpContent source)
        {
        return LoadFromGoogleDrivePrivate(source);
    }

    public static XDocument LoadFromGoogleDrive(this JsonDocument source)
        {
        return LoadFromGoogleDrivePrivate(source);
    }

    public static XDocument LoadFromGoogleDrive(this IEnumerable<XElement> source)
        {
        return LoadFromGoogleDrivePrivate(source);
    }

    private static XDocument LoadFromGoogleDrivePrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromGoogleDrive was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromGoogleDrive is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromGoogleDrive.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromGoogleDrive.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromGoogleDrive.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromGoogleDrive completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromGoogleDrive.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromGoogleDrive could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromGoogleDrive could not complete the requested XML operation.", exception);
        }
    }
}