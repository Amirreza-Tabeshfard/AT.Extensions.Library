using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromBlockchainExtensions
    {
    public static XDocument LoadFromBlockchain(this object source)
        {
        return LoadFromBlockchainPrivate(source);
    }

    public static XDocument LoadFromBlockchain(this XDocument source)
        {
        return LoadFromBlockchainPrivate(source);
    }

    public static XDocument LoadFromBlockchain(this XElement source)
        {
        return LoadFromBlockchainPrivate(source);
    }

    public static XDocument LoadFromBlockchain(this XNode source)
        {
        return LoadFromBlockchainPrivate(source);
    }

    public static XDocument LoadFromBlockchain(this XContainer source)
        {
        return LoadFromBlockchainPrivate(source);
    }

    public static XDocument LoadFromBlockchain(this XmlDocument source)
        {
        return LoadFromBlockchainPrivate(source);
    }

    public static XDocument LoadFromBlockchain(this XmlElement source)
        {
        return LoadFromBlockchainPrivate(source);
    }

    public static XDocument LoadFromBlockchain(this XmlNode source)
        {
        return LoadFromBlockchainPrivate(source);
    }

    public static XDocument LoadFromBlockchain(this string source)
        {
        return LoadFromBlockchainPrivate(source);
    }

    public static XDocument LoadFromBlockchain(this StringBuilder source)
        {
        return LoadFromBlockchainPrivate(source);
    }

    public static XDocument LoadFromBlockchain(this char[] source)
        {
        return LoadFromBlockchainPrivate(source);
    }

    public static XDocument LoadFromBlockchain(this byte[] source)
        {
        return LoadFromBlockchainPrivate(source);
    }

    public static XDocument LoadFromBlockchain(this Stream source)
        {
        return LoadFromBlockchainPrivate(source);
    }

    public static XDocument LoadFromBlockchain(this MemoryStream source)
        {
        return LoadFromBlockchainPrivate(source);
    }

    public static XDocument LoadFromBlockchain(this TextReader source)
        {
        return LoadFromBlockchainPrivate(source);
    }

    public static XDocument LoadFromBlockchain(this FileInfo source)
        {
        return LoadFromBlockchainPrivate(source);
    }

    public static XDocument LoadFromBlockchain(this DirectoryInfo source)
        {
        return LoadFromBlockchainPrivate(source);
    }

    public static XDocument LoadFromBlockchain(this Uri source)
        {
        return LoadFromBlockchainPrivate(source);
    }

    public static XDocument LoadFromBlockchain(this HttpResponseMessage source)
        {
        return LoadFromBlockchainPrivate(source);
    }

    public static XDocument LoadFromBlockchain(this HttpContent source)
        {
        return LoadFromBlockchainPrivate(source);
    }

    public static XDocument LoadFromBlockchain(this JsonDocument source)
        {
        return LoadFromBlockchainPrivate(source);
    }

    public static XDocument LoadFromBlockchain(this IEnumerable<XElement> source)
        {
        return LoadFromBlockchainPrivate(source);
    }

    private static XDocument LoadFromBlockchainPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromBlockchain was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromBlockchain is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromBlockchain.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromBlockchain.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromBlockchain.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromBlockchain completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromBlockchain.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromBlockchain could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromBlockchain could not complete the requested XML operation.", exception);
        }
    }
}