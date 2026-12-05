using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromBluetoothDeviceExtensions
    {
    public static XDocument LoadFromBluetoothDevice(this object source)
        {
        return LoadFromBluetoothDevicePrivate(source);
    }

    public static XDocument LoadFromBluetoothDevice(this XDocument source)
        {
        return LoadFromBluetoothDevicePrivate(source);
    }

    public static XDocument LoadFromBluetoothDevice(this XElement source)
        {
        return LoadFromBluetoothDevicePrivate(source);
    }

    public static XDocument LoadFromBluetoothDevice(this XNode source)
        {
        return LoadFromBluetoothDevicePrivate(source);
    }

    public static XDocument LoadFromBluetoothDevice(this XContainer source)
        {
        return LoadFromBluetoothDevicePrivate(source);
    }

    public static XDocument LoadFromBluetoothDevice(this XmlDocument source)
        {
        return LoadFromBluetoothDevicePrivate(source);
    }

    public static XDocument LoadFromBluetoothDevice(this XmlElement source)
        {
        return LoadFromBluetoothDevicePrivate(source);
    }

    public static XDocument LoadFromBluetoothDevice(this XmlNode source)
        {
        return LoadFromBluetoothDevicePrivate(source);
    }

    public static XDocument LoadFromBluetoothDevice(this string source)
        {
        return LoadFromBluetoothDevicePrivate(source);
    }

    public static XDocument LoadFromBluetoothDevice(this StringBuilder source)
        {
        return LoadFromBluetoothDevicePrivate(source);
    }

    public static XDocument LoadFromBluetoothDevice(this char[] source)
        {
        return LoadFromBluetoothDevicePrivate(source);
    }

    public static XDocument LoadFromBluetoothDevice(this byte[] source)
        {
        return LoadFromBluetoothDevicePrivate(source);
    }

    public static XDocument LoadFromBluetoothDevice(this Stream source)
        {
        return LoadFromBluetoothDevicePrivate(source);
    }

    public static XDocument LoadFromBluetoothDevice(this MemoryStream source)
        {
        return LoadFromBluetoothDevicePrivate(source);
    }

    public static XDocument LoadFromBluetoothDevice(this TextReader source)
        {
        return LoadFromBluetoothDevicePrivate(source);
    }

    public static XDocument LoadFromBluetoothDevice(this FileInfo source)
        {
        return LoadFromBluetoothDevicePrivate(source);
    }

    public static XDocument LoadFromBluetoothDevice(this DirectoryInfo source)
        {
        return LoadFromBluetoothDevicePrivate(source);
    }

    public static XDocument LoadFromBluetoothDevice(this Uri source)
        {
        return LoadFromBluetoothDevicePrivate(source);
    }

    public static XDocument LoadFromBluetoothDevice(this HttpResponseMessage source)
        {
        return LoadFromBluetoothDevicePrivate(source);
    }

    public static XDocument LoadFromBluetoothDevice(this HttpContent source)
        {
        return LoadFromBluetoothDevicePrivate(source);
    }

    public static XDocument LoadFromBluetoothDevice(this JsonDocument source)
        {
        return LoadFromBluetoothDevicePrivate(source);
    }

    public static XDocument LoadFromBluetoothDevice(this IEnumerable<XElement> source)
        {
        return LoadFromBluetoothDevicePrivate(source);
    }

    private static XDocument LoadFromBluetoothDevicePrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromBluetoothDevice was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromBluetoothDevice is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromBluetoothDevice.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromBluetoothDevice.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromBluetoothDevice.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromBluetoothDevice completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromBluetoothDevice.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromBluetoothDevice could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromBluetoothDevice could not complete the requested XML operation.", exception);
        }
    }
}