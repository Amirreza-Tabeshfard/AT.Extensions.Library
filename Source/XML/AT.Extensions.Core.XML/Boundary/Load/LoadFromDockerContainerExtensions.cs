using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromDockerContainerExtensions
    {
    public static XDocument LoadFromDockerContainer(this object source)
        {
        return LoadFromDockerContainerPrivate(source);
    }

    public static XDocument LoadFromDockerContainer(this XDocument source)
        {
        return LoadFromDockerContainerPrivate(source);
    }

    public static XDocument LoadFromDockerContainer(this XElement source)
        {
        return LoadFromDockerContainerPrivate(source);
    }

    public static XDocument LoadFromDockerContainer(this XNode source)
        {
        return LoadFromDockerContainerPrivate(source);
    }

    public static XDocument LoadFromDockerContainer(this XContainer source)
        {
        return LoadFromDockerContainerPrivate(source);
    }

    public static XDocument LoadFromDockerContainer(this XmlDocument source)
        {
        return LoadFromDockerContainerPrivate(source);
    }

    public static XDocument LoadFromDockerContainer(this XmlElement source)
        {
        return LoadFromDockerContainerPrivate(source);
    }

    public static XDocument LoadFromDockerContainer(this XmlNode source)
        {
        return LoadFromDockerContainerPrivate(source);
    }

    public static XDocument LoadFromDockerContainer(this string source)
        {
        return LoadFromDockerContainerPrivate(source);
    }

    public static XDocument LoadFromDockerContainer(this StringBuilder source)
        {
        return LoadFromDockerContainerPrivate(source);
    }

    public static XDocument LoadFromDockerContainer(this char[] source)
        {
        return LoadFromDockerContainerPrivate(source);
    }

    public static XDocument LoadFromDockerContainer(this byte[] source)
        {
        return LoadFromDockerContainerPrivate(source);
    }

    public static XDocument LoadFromDockerContainer(this Stream source)
        {
        return LoadFromDockerContainerPrivate(source);
    }

    public static XDocument LoadFromDockerContainer(this MemoryStream source)
        {
        return LoadFromDockerContainerPrivate(source);
    }

    public static XDocument LoadFromDockerContainer(this TextReader source)
        {
        return LoadFromDockerContainerPrivate(source);
    }

    public static XDocument LoadFromDockerContainer(this FileInfo source)
        {
        return LoadFromDockerContainerPrivate(source);
    }

    public static XDocument LoadFromDockerContainer(this DirectoryInfo source)
        {
        return LoadFromDockerContainerPrivate(source);
    }

    public static XDocument LoadFromDockerContainer(this Uri source)
        {
        return LoadFromDockerContainerPrivate(source);
    }

    public static XDocument LoadFromDockerContainer(this HttpResponseMessage source)
        {
        return LoadFromDockerContainerPrivate(source);
    }

    public static XDocument LoadFromDockerContainer(this HttpContent source)
        {
        return LoadFromDockerContainerPrivate(source);
    }

    public static XDocument LoadFromDockerContainer(this JsonDocument source)
        {
        return LoadFromDockerContainerPrivate(source);
    }

    public static XDocument LoadFromDockerContainer(this IEnumerable<XElement> source)
        {
        return LoadFromDockerContainerPrivate(source);
    }

    private static XDocument LoadFromDockerContainerPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromDockerContainer was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromDockerContainer is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromDockerContainer.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromDockerContainer.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromDockerContainer.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromDockerContainer completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromDockerContainer.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromDockerContainer could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromDockerContainer could not complete the requested XML operation.", exception);
        }
    }
}