using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromIotDeviceExtensions
    {
    public static XDocument LoadFromIotDevice(this object source)
        {
        return LoadFromIotDevicePrivate(source);
    }

    public static XDocument LoadFromIotDevice(this XDocument source)
        {
        return LoadFromIotDevicePrivate(source);
    }

    public static XDocument LoadFromIotDevice(this XElement source)
        {
        return LoadFromIotDevicePrivate(source);
    }

    public static XDocument LoadFromIotDevice(this XNode source)
        {
        return LoadFromIotDevicePrivate(source);
    }

    public static XDocument LoadFromIotDevice(this XContainer source)
        {
        return LoadFromIotDevicePrivate(source);
    }

    public static XDocument LoadFromIotDevice(this XmlDocument source)
        {
        return LoadFromIotDevicePrivate(source);
    }

    public static XDocument LoadFromIotDevice(this XmlElement source)
        {
        return LoadFromIotDevicePrivate(source);
    }

    public static XDocument LoadFromIotDevice(this XmlNode source)
        {
        return LoadFromIotDevicePrivate(source);
    }

    public static XDocument LoadFromIotDevice(this string source)
        {
        return LoadFromIotDevicePrivate(source);
    }

    public static XDocument LoadFromIotDevice(this StringBuilder source)
        {
        return LoadFromIotDevicePrivate(source);
    }

    public static XDocument LoadFromIotDevice(this char[] source)
        {
        return LoadFromIotDevicePrivate(source);
    }

    public static XDocument LoadFromIotDevice(this byte[] source)
        {
        return LoadFromIotDevicePrivate(source);
    }

    public static XDocument LoadFromIotDevice(this Stream source)
        {
        return LoadFromIotDevicePrivate(source);
    }

    public static XDocument LoadFromIotDevice(this MemoryStream source)
        {
        return LoadFromIotDevicePrivate(source);
    }

    public static XDocument LoadFromIotDevice(this TextReader source)
        {
        return LoadFromIotDevicePrivate(source);
    }

    public static XDocument LoadFromIotDevice(this FileInfo source)
        {
        return LoadFromIotDevicePrivate(source);
    }

    public static XDocument LoadFromIotDevice(this DirectoryInfo source)
        {
        return LoadFromIotDevicePrivate(source);
    }

    public static XDocument LoadFromIotDevice(this Uri source)
        {
        return LoadFromIotDevicePrivate(source);
    }

    public static XDocument LoadFromIotDevice(this HttpResponseMessage source)
        {
        return LoadFromIotDevicePrivate(source);
    }

    public static XDocument LoadFromIotDevice(this HttpContent source)
        {
        return LoadFromIotDevicePrivate(source);
    }

    public static XDocument LoadFromIotDevice(this JsonDocument source)
        {
        return LoadFromIotDevicePrivate(source);
    }

    public static XDocument LoadFromIotDevice(this IEnumerable<XElement> source)
        {
        return LoadFromIotDevicePrivate(source);
    }

    private static XDocument LoadFromIotDevicePrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromIotDevice was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromIotDevice is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromIotDevice.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromIotDevice.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromIotDevice.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromIotDevice completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromIotDevice.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromIotDevice could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromIotDevice could not complete the requested XML operation.", exception);
        }
    }
}