using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromVpnConfigurationExtensions
    {
    public static XDocument LoadFromVpnConfiguration(this object source)
        {
        return LoadFromVpnConfigurationPrivate(source);
    }

    public static XDocument LoadFromVpnConfiguration(this XDocument source)
        {
        return LoadFromVpnConfigurationPrivate(source);
    }

    public static XDocument LoadFromVpnConfiguration(this XElement source)
        {
        return LoadFromVpnConfigurationPrivate(source);
    }

    public static XDocument LoadFromVpnConfiguration(this XNode source)
        {
        return LoadFromVpnConfigurationPrivate(source);
    }

    public static XDocument LoadFromVpnConfiguration(this XContainer source)
        {
        return LoadFromVpnConfigurationPrivate(source);
    }

    public static XDocument LoadFromVpnConfiguration(this XmlDocument source)
        {
        return LoadFromVpnConfigurationPrivate(source);
    }

    public static XDocument LoadFromVpnConfiguration(this XmlElement source)
        {
        return LoadFromVpnConfigurationPrivate(source);
    }

    public static XDocument LoadFromVpnConfiguration(this XmlNode source)
        {
        return LoadFromVpnConfigurationPrivate(source);
    }

    public static XDocument LoadFromVpnConfiguration(this string source)
        {
        return LoadFromVpnConfigurationPrivate(source);
    }

    public static XDocument LoadFromVpnConfiguration(this StringBuilder source)
        {
        return LoadFromVpnConfigurationPrivate(source);
    }

    public static XDocument LoadFromVpnConfiguration(this char[] source)
        {
        return LoadFromVpnConfigurationPrivate(source);
    }

    public static XDocument LoadFromVpnConfiguration(this byte[] source)
        {
        return LoadFromVpnConfigurationPrivate(source);
    }

    public static XDocument LoadFromVpnConfiguration(this Stream source)
        {
        return LoadFromVpnConfigurationPrivate(source);
    }

    public static XDocument LoadFromVpnConfiguration(this MemoryStream source)
        {
        return LoadFromVpnConfigurationPrivate(source);
    }

    public static XDocument LoadFromVpnConfiguration(this TextReader source)
        {
        return LoadFromVpnConfigurationPrivate(source);
    }

    public static XDocument LoadFromVpnConfiguration(this FileInfo source)
        {
        return LoadFromVpnConfigurationPrivate(source);
    }

    public static XDocument LoadFromVpnConfiguration(this DirectoryInfo source)
        {
        return LoadFromVpnConfigurationPrivate(source);
    }

    public static XDocument LoadFromVpnConfiguration(this Uri source)
        {
        return LoadFromVpnConfigurationPrivate(source);
    }

    public static XDocument LoadFromVpnConfiguration(this HttpResponseMessage source)
        {
        return LoadFromVpnConfigurationPrivate(source);
    }

    public static XDocument LoadFromVpnConfiguration(this HttpContent source)
        {
        return LoadFromVpnConfigurationPrivate(source);
    }

    public static XDocument LoadFromVpnConfiguration(this JsonDocument source)
        {
        return LoadFromVpnConfigurationPrivate(source);
    }

    public static XDocument LoadFromVpnConfiguration(this IEnumerable<XElement> source)
        {
        return LoadFromVpnConfigurationPrivate(source);
    }

    private static XDocument LoadFromVpnConfigurationPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromVpnConfiguration was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromVpnConfiguration is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromVpnConfiguration.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromVpnConfiguration.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromVpnConfiguration.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromVpnConfiguration completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromVpnConfiguration.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromVpnConfiguration could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromVpnConfiguration could not complete the requested XML operation.", exception);
        }
    }
}