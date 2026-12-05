using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromSmartContractExtensions
    {
    public static XDocument LoadFromSmartContract(this object source)
        {
        return LoadFromSmartContractPrivate(source);
    }

    public static XDocument LoadFromSmartContract(this XDocument source)
        {
        return LoadFromSmartContractPrivate(source);
    }

    public static XDocument LoadFromSmartContract(this XElement source)
        {
        return LoadFromSmartContractPrivate(source);
    }

    public static XDocument LoadFromSmartContract(this XNode source)
        {
        return LoadFromSmartContractPrivate(source);
    }

    public static XDocument LoadFromSmartContract(this XContainer source)
        {
        return LoadFromSmartContractPrivate(source);
    }

    public static XDocument LoadFromSmartContract(this XmlDocument source)
        {
        return LoadFromSmartContractPrivate(source);
    }

    public static XDocument LoadFromSmartContract(this XmlElement source)
        {
        return LoadFromSmartContractPrivate(source);
    }

    public static XDocument LoadFromSmartContract(this XmlNode source)
        {
        return LoadFromSmartContractPrivate(source);
    }

    public static XDocument LoadFromSmartContract(this string source)
        {
        return LoadFromSmartContractPrivate(source);
    }

    public static XDocument LoadFromSmartContract(this StringBuilder source)
        {
        return LoadFromSmartContractPrivate(source);
    }

    public static XDocument LoadFromSmartContract(this char[] source)
        {
        return LoadFromSmartContractPrivate(source);
    }

    public static XDocument LoadFromSmartContract(this byte[] source)
        {
        return LoadFromSmartContractPrivate(source);
    }

    public static XDocument LoadFromSmartContract(this Stream source)
        {
        return LoadFromSmartContractPrivate(source);
    }

    public static XDocument LoadFromSmartContract(this MemoryStream source)
        {
        return LoadFromSmartContractPrivate(source);
    }

    public static XDocument LoadFromSmartContract(this TextReader source)
        {
        return LoadFromSmartContractPrivate(source);
    }

    public static XDocument LoadFromSmartContract(this FileInfo source)
        {
        return LoadFromSmartContractPrivate(source);
    }

    public static XDocument LoadFromSmartContract(this DirectoryInfo source)
        {
        return LoadFromSmartContractPrivate(source);
    }

    public static XDocument LoadFromSmartContract(this Uri source)
        {
        return LoadFromSmartContractPrivate(source);
    }

    public static XDocument LoadFromSmartContract(this HttpResponseMessage source)
        {
        return LoadFromSmartContractPrivate(source);
    }

    public static XDocument LoadFromSmartContract(this HttpContent source)
        {
        return LoadFromSmartContractPrivate(source);
    }

    public static XDocument LoadFromSmartContract(this JsonDocument source)
        {
        return LoadFromSmartContractPrivate(source);
    }

    public static XDocument LoadFromSmartContract(this IEnumerable<XElement> source)
        {
        return LoadFromSmartContractPrivate(source);
    }

    private static XDocument LoadFromSmartContractPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromSmartContract was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromSmartContract is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromSmartContract.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromSmartContract.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromSmartContract.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromSmartContract completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromSmartContract.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromSmartContract could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromSmartContract could not complete the requested XML operation.", exception);
        }
    }
}