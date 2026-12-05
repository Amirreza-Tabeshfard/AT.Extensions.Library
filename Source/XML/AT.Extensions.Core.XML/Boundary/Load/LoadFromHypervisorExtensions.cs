using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromHypervisorExtensions
    {
    public static XDocument LoadFromHypervisor(this object source)
        {
        return LoadFromHypervisorPrivate(source);
    }

    public static XDocument LoadFromHypervisor(this XDocument source)
        {
        return LoadFromHypervisorPrivate(source);
    }

    public static XDocument LoadFromHypervisor(this XElement source)
        {
        return LoadFromHypervisorPrivate(source);
    }

    public static XDocument LoadFromHypervisor(this XNode source)
        {
        return LoadFromHypervisorPrivate(source);
    }

    public static XDocument LoadFromHypervisor(this XContainer source)
        {
        return LoadFromHypervisorPrivate(source);
    }

    public static XDocument LoadFromHypervisor(this XmlDocument source)
        {
        return LoadFromHypervisorPrivate(source);
    }

    public static XDocument LoadFromHypervisor(this XmlElement source)
        {
        return LoadFromHypervisorPrivate(source);
    }

    public static XDocument LoadFromHypervisor(this XmlNode source)
        {
        return LoadFromHypervisorPrivate(source);
    }

    public static XDocument LoadFromHypervisor(this string source)
        {
        return LoadFromHypervisorPrivate(source);
    }

    public static XDocument LoadFromHypervisor(this StringBuilder source)
        {
        return LoadFromHypervisorPrivate(source);
    }

    public static XDocument LoadFromHypervisor(this char[] source)
        {
        return LoadFromHypervisorPrivate(source);
    }

    public static XDocument LoadFromHypervisor(this byte[] source)
        {
        return LoadFromHypervisorPrivate(source);
    }

    public static XDocument LoadFromHypervisor(this Stream source)
        {
        return LoadFromHypervisorPrivate(source);
    }

    public static XDocument LoadFromHypervisor(this MemoryStream source)
        {
        return LoadFromHypervisorPrivate(source);
    }

    public static XDocument LoadFromHypervisor(this TextReader source)
        {
        return LoadFromHypervisorPrivate(source);
    }

    public static XDocument LoadFromHypervisor(this FileInfo source)
        {
        return LoadFromHypervisorPrivate(source);
    }

    public static XDocument LoadFromHypervisor(this DirectoryInfo source)
        {
        return LoadFromHypervisorPrivate(source);
    }

    public static XDocument LoadFromHypervisor(this Uri source)
        {
        return LoadFromHypervisorPrivate(source);
    }

    public static XDocument LoadFromHypervisor(this HttpResponseMessage source)
        {
        return LoadFromHypervisorPrivate(source);
    }

    public static XDocument LoadFromHypervisor(this HttpContent source)
        {
        return LoadFromHypervisorPrivate(source);
    }

    public static XDocument LoadFromHypervisor(this JsonDocument source)
        {
        return LoadFromHypervisorPrivate(source);
    }

    public static XDocument LoadFromHypervisor(this IEnumerable<XElement> source)
        {
        return LoadFromHypervisorPrivate(source);
    }

    private static XDocument LoadFromHypervisorPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromHypervisor was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromHypervisor is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromHypervisor.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromHypervisor.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromHypervisor.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromHypervisor completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromHypervisor.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromHypervisor could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromHypervisor could not complete the requested XML operation.", exception);
        }
    }
}