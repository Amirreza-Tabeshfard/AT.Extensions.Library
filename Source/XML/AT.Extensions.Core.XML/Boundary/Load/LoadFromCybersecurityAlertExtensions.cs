using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromCybersecurityAlertExtensions
    {
    public static XDocument LoadFromCybersecurityAlert(this object source)
        {
        return LoadFromCybersecurityAlertPrivate(source);
    }

    public static XDocument LoadFromCybersecurityAlert(this XDocument source)
        {
        return LoadFromCybersecurityAlertPrivate(source);
    }

    public static XDocument LoadFromCybersecurityAlert(this XElement source)
        {
        return LoadFromCybersecurityAlertPrivate(source);
    }

    public static XDocument LoadFromCybersecurityAlert(this XNode source)
        {
        return LoadFromCybersecurityAlertPrivate(source);
    }

    public static XDocument LoadFromCybersecurityAlert(this XContainer source)
        {
        return LoadFromCybersecurityAlertPrivate(source);
    }

    public static XDocument LoadFromCybersecurityAlert(this XmlDocument source)
        {
        return LoadFromCybersecurityAlertPrivate(source);
    }

    public static XDocument LoadFromCybersecurityAlert(this XmlElement source)
        {
        return LoadFromCybersecurityAlertPrivate(source);
    }

    public static XDocument LoadFromCybersecurityAlert(this XmlNode source)
        {
        return LoadFromCybersecurityAlertPrivate(source);
    }

    public static XDocument LoadFromCybersecurityAlert(this string source)
        {
        return LoadFromCybersecurityAlertPrivate(source);
    }

    public static XDocument LoadFromCybersecurityAlert(this StringBuilder source)
        {
        return LoadFromCybersecurityAlertPrivate(source);
    }

    public static XDocument LoadFromCybersecurityAlert(this char[] source)
        {
        return LoadFromCybersecurityAlertPrivate(source);
    }

    public static XDocument LoadFromCybersecurityAlert(this byte[] source)
        {
        return LoadFromCybersecurityAlertPrivate(source);
    }

    public static XDocument LoadFromCybersecurityAlert(this Stream source)
        {
        return LoadFromCybersecurityAlertPrivate(source);
    }

    public static XDocument LoadFromCybersecurityAlert(this MemoryStream source)
        {
        return LoadFromCybersecurityAlertPrivate(source);
    }

    public static XDocument LoadFromCybersecurityAlert(this TextReader source)
        {
        return LoadFromCybersecurityAlertPrivate(source);
    }

    public static XDocument LoadFromCybersecurityAlert(this FileInfo source)
        {
        return LoadFromCybersecurityAlertPrivate(source);
    }

    public static XDocument LoadFromCybersecurityAlert(this DirectoryInfo source)
        {
        return LoadFromCybersecurityAlertPrivate(source);
    }

    public static XDocument LoadFromCybersecurityAlert(this Uri source)
        {
        return LoadFromCybersecurityAlertPrivate(source);
    }

    public static XDocument LoadFromCybersecurityAlert(this HttpResponseMessage source)
        {
        return LoadFromCybersecurityAlertPrivate(source);
    }

    public static XDocument LoadFromCybersecurityAlert(this HttpContent source)
        {
        return LoadFromCybersecurityAlertPrivate(source);
    }

    public static XDocument LoadFromCybersecurityAlert(this JsonDocument source)
        {
        return LoadFromCybersecurityAlertPrivate(source);
    }

    public static XDocument LoadFromCybersecurityAlert(this IEnumerable<XElement> source)
        {
        return LoadFromCybersecurityAlertPrivate(source);
    }

    private static XDocument LoadFromCybersecurityAlertPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromCybersecurityAlert was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromCybersecurityAlert is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromCybersecurityAlert.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromCybersecurityAlert.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromCybersecurityAlert.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromCybersecurityAlert completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromCybersecurityAlert.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromCybersecurityAlert could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromCybersecurityAlert could not complete the requested XML operation.", exception);
        }
    }
}