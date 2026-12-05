using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromKubernetesPodExtensions
    {
    public static XDocument LoadFromKubernetesPod(this object source)
        {
        return LoadFromKubernetesPodPrivate(source);
    }

    public static XDocument LoadFromKubernetesPod(this XDocument source)
        {
        return LoadFromKubernetesPodPrivate(source);
    }

    public static XDocument LoadFromKubernetesPod(this XElement source)
        {
        return LoadFromKubernetesPodPrivate(source);
    }

    public static XDocument LoadFromKubernetesPod(this XNode source)
        {
        return LoadFromKubernetesPodPrivate(source);
    }

    public static XDocument LoadFromKubernetesPod(this XContainer source)
        {
        return LoadFromKubernetesPodPrivate(source);
    }

    public static XDocument LoadFromKubernetesPod(this XmlDocument source)
        {
        return LoadFromKubernetesPodPrivate(source);
    }

    public static XDocument LoadFromKubernetesPod(this XmlElement source)
        {
        return LoadFromKubernetesPodPrivate(source);
    }

    public static XDocument LoadFromKubernetesPod(this XmlNode source)
        {
        return LoadFromKubernetesPodPrivate(source);
    }

    public static XDocument LoadFromKubernetesPod(this string source)
        {
        return LoadFromKubernetesPodPrivate(source);
    }

    public static XDocument LoadFromKubernetesPod(this StringBuilder source)
        {
        return LoadFromKubernetesPodPrivate(source);
    }

    public static XDocument LoadFromKubernetesPod(this char[] source)
        {
        return LoadFromKubernetesPodPrivate(source);
    }

    public static XDocument LoadFromKubernetesPod(this byte[] source)
        {
        return LoadFromKubernetesPodPrivate(source);
    }

    public static XDocument LoadFromKubernetesPod(this Stream source)
        {
        return LoadFromKubernetesPodPrivate(source);
    }

    public static XDocument LoadFromKubernetesPod(this MemoryStream source)
        {
        return LoadFromKubernetesPodPrivate(source);
    }

    public static XDocument LoadFromKubernetesPod(this TextReader source)
        {
        return LoadFromKubernetesPodPrivate(source);
    }

    public static XDocument LoadFromKubernetesPod(this FileInfo source)
        {
        return LoadFromKubernetesPodPrivate(source);
    }

    public static XDocument LoadFromKubernetesPod(this DirectoryInfo source)
        {
        return LoadFromKubernetesPodPrivate(source);
    }

    public static XDocument LoadFromKubernetesPod(this Uri source)
        {
        return LoadFromKubernetesPodPrivate(source);
    }

    public static XDocument LoadFromKubernetesPod(this HttpResponseMessage source)
        {
        return LoadFromKubernetesPodPrivate(source);
    }

    public static XDocument LoadFromKubernetesPod(this HttpContent source)
        {
        return LoadFromKubernetesPodPrivate(source);
    }

    public static XDocument LoadFromKubernetesPod(this JsonDocument source)
        {
        return LoadFromKubernetesPodPrivate(source);
    }

    public static XDocument LoadFromKubernetesPod(this IEnumerable<XElement> source)
        {
        return LoadFromKubernetesPodPrivate(source);
    }

    private static XDocument LoadFromKubernetesPodPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromKubernetesPod was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromKubernetesPod is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromKubernetesPod.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromKubernetesPod.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromKubernetesPod.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromKubernetesPod completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromKubernetesPod.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromKubernetesPod could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromKubernetesPod could not complete the requested XML operation.", exception);
        }
    }
}