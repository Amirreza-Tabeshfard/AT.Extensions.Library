using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromAppSettingsExtensions
    {
    public static XDocument LoadFromAppSettings(this object source)
        {
        return LoadFromAppSettingsPrivate(source);
    }

    public static XDocument LoadFromAppSettings(this XDocument source)
        {
        return LoadFromAppSettingsPrivate(source);
    }

    public static XDocument LoadFromAppSettings(this XElement source)
        {
        return LoadFromAppSettingsPrivate(source);
    }

    public static XDocument LoadFromAppSettings(this XNode source)
        {
        return LoadFromAppSettingsPrivate(source);
    }

    public static XDocument LoadFromAppSettings(this XContainer source)
        {
        return LoadFromAppSettingsPrivate(source);
    }

    public static XDocument LoadFromAppSettings(this XmlDocument source)
        {
        return LoadFromAppSettingsPrivate(source);
    }

    public static XDocument LoadFromAppSettings(this XmlElement source)
        {
        return LoadFromAppSettingsPrivate(source);
    }

    public static XDocument LoadFromAppSettings(this XmlNode source)
        {
        return LoadFromAppSettingsPrivate(source);
    }

    public static XDocument LoadFromAppSettings(this string source)
        {
        return LoadFromAppSettingsPrivate(source);
    }

    public static XDocument LoadFromAppSettings(this StringBuilder source)
        {
        return LoadFromAppSettingsPrivate(source);
    }

    public static XDocument LoadFromAppSettings(this char[] source)
        {
        return LoadFromAppSettingsPrivate(source);
    }

    public static XDocument LoadFromAppSettings(this byte[] source)
        {
        return LoadFromAppSettingsPrivate(source);
    }

    public static XDocument LoadFromAppSettings(this Stream source)
        {
        return LoadFromAppSettingsPrivate(source);
    }

    public static XDocument LoadFromAppSettings(this MemoryStream source)
        {
        return LoadFromAppSettingsPrivate(source);
    }

    public static XDocument LoadFromAppSettings(this TextReader source)
        {
        return LoadFromAppSettingsPrivate(source);
    }

    public static XDocument LoadFromAppSettings(this FileInfo source)
        {
        return LoadFromAppSettingsPrivate(source);
    }

    public static XDocument LoadFromAppSettings(this DirectoryInfo source)
        {
        return LoadFromAppSettingsPrivate(source);
    }

    public static XDocument LoadFromAppSettings(this Uri source)
        {
        return LoadFromAppSettingsPrivate(source);
    }

    public static XDocument LoadFromAppSettings(this HttpResponseMessage source)
        {
        return LoadFromAppSettingsPrivate(source);
    }

    public static XDocument LoadFromAppSettings(this HttpContent source)
        {
        return LoadFromAppSettingsPrivate(source);
    }

    public static XDocument LoadFromAppSettings(this JsonDocument source)
        {
        return LoadFromAppSettingsPrivate(source);
    }

    public static XDocument LoadFromAppSettings(this IEnumerable<XElement> source)
        {
        return LoadFromAppSettingsPrivate(source);
    }

    private static XDocument LoadFromAppSettingsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromAppSettings was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromAppSettings is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromAppSettings.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromAppSettings.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromAppSettings.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromAppSettings completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromAppSettings.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromAppSettings could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromAppSettings could not complete the requested XML operation.", exception);
        }
    }
}