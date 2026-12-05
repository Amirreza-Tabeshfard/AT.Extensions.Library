using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromSerialPortExtensions
    {
    public static XDocument LoadFromSerialPort(this object source)
        {
        return LoadFromSerialPortPrivate(source);
    }

    public static XDocument LoadFromSerialPort(this XDocument source)
        {
        return LoadFromSerialPortPrivate(source);
    }

    public static XDocument LoadFromSerialPort(this XElement source)
        {
        return LoadFromSerialPortPrivate(source);
    }

    public static XDocument LoadFromSerialPort(this XNode source)
        {
        return LoadFromSerialPortPrivate(source);
    }

    public static XDocument LoadFromSerialPort(this XContainer source)
        {
        return LoadFromSerialPortPrivate(source);
    }

    public static XDocument LoadFromSerialPort(this XmlDocument source)
        {
        return LoadFromSerialPortPrivate(source);
    }

    public static XDocument LoadFromSerialPort(this XmlElement source)
        {
        return LoadFromSerialPortPrivate(source);
    }

    public static XDocument LoadFromSerialPort(this XmlNode source)
        {
        return LoadFromSerialPortPrivate(source);
    }

    public static XDocument LoadFromSerialPort(this string source)
        {
        return LoadFromSerialPortPrivate(source);
    }

    public static XDocument LoadFromSerialPort(this StringBuilder source)
        {
        return LoadFromSerialPortPrivate(source);
    }

    public static XDocument LoadFromSerialPort(this char[] source)
        {
        return LoadFromSerialPortPrivate(source);
    }

    public static XDocument LoadFromSerialPort(this byte[] source)
        {
        return LoadFromSerialPortPrivate(source);
    }

    public static XDocument LoadFromSerialPort(this Stream source)
        {
        return LoadFromSerialPortPrivate(source);
    }

    public static XDocument LoadFromSerialPort(this MemoryStream source)
        {
        return LoadFromSerialPortPrivate(source);
    }

    public static XDocument LoadFromSerialPort(this TextReader source)
        {
        return LoadFromSerialPortPrivate(source);
    }

    public static XDocument LoadFromSerialPort(this FileInfo source)
        {
        return LoadFromSerialPortPrivate(source);
    }

    public static XDocument LoadFromSerialPort(this DirectoryInfo source)
        {
        return LoadFromSerialPortPrivate(source);
    }

    public static XDocument LoadFromSerialPort(this Uri source)
        {
        return LoadFromSerialPortPrivate(source);
    }

    public static XDocument LoadFromSerialPort(this HttpResponseMessage source)
        {
        return LoadFromSerialPortPrivate(source);
    }

    public static XDocument LoadFromSerialPort(this HttpContent source)
        {
        return LoadFromSerialPortPrivate(source);
    }

    public static XDocument LoadFromSerialPort(this JsonDocument source)
        {
        return LoadFromSerialPortPrivate(source);
    }

    public static XDocument LoadFromSerialPort(this IEnumerable<XElement> source)
        {
        return LoadFromSerialPortPrivate(source);
    }

    private static XDocument LoadFromSerialPortPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromSerialPort was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromSerialPort is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromSerialPort.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromSerialPort.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromSerialPort.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromSerialPort completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromSerialPort.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromSerialPort could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromSerialPort could not complete the requested XML operation.", exception);
        }
    }
}