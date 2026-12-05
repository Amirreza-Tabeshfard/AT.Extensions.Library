using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromNeuralNetworkExtensions
    {
    public static XDocument LoadFromNeuralNetwork(this object source)
        {
        return LoadFromNeuralNetworkPrivate(source);
    }

    public static XDocument LoadFromNeuralNetwork(this XDocument source)
        {
        return LoadFromNeuralNetworkPrivate(source);
    }

    public static XDocument LoadFromNeuralNetwork(this XElement source)
        {
        return LoadFromNeuralNetworkPrivate(source);
    }

    public static XDocument LoadFromNeuralNetwork(this XNode source)
        {
        return LoadFromNeuralNetworkPrivate(source);
    }

    public static XDocument LoadFromNeuralNetwork(this XContainer source)
        {
        return LoadFromNeuralNetworkPrivate(source);
    }

    public static XDocument LoadFromNeuralNetwork(this XmlDocument source)
        {
        return LoadFromNeuralNetworkPrivate(source);
    }

    public static XDocument LoadFromNeuralNetwork(this XmlElement source)
        {
        return LoadFromNeuralNetworkPrivate(source);
    }

    public static XDocument LoadFromNeuralNetwork(this XmlNode source)
        {
        return LoadFromNeuralNetworkPrivate(source);
    }

    public static XDocument LoadFromNeuralNetwork(this string source)
        {
        return LoadFromNeuralNetworkPrivate(source);
    }

    public static XDocument LoadFromNeuralNetwork(this StringBuilder source)
        {
        return LoadFromNeuralNetworkPrivate(source);
    }

    public static XDocument LoadFromNeuralNetwork(this char[] source)
        {
        return LoadFromNeuralNetworkPrivate(source);
    }

    public static XDocument LoadFromNeuralNetwork(this byte[] source)
        {
        return LoadFromNeuralNetworkPrivate(source);
    }

    public static XDocument LoadFromNeuralNetwork(this Stream source)
        {
        return LoadFromNeuralNetworkPrivate(source);
    }

    public static XDocument LoadFromNeuralNetwork(this MemoryStream source)
        {
        return LoadFromNeuralNetworkPrivate(source);
    }

    public static XDocument LoadFromNeuralNetwork(this TextReader source)
        {
        return LoadFromNeuralNetworkPrivate(source);
    }

    public static XDocument LoadFromNeuralNetwork(this FileInfo source)
        {
        return LoadFromNeuralNetworkPrivate(source);
    }

    public static XDocument LoadFromNeuralNetwork(this DirectoryInfo source)
        {
        return LoadFromNeuralNetworkPrivate(source);
    }

    public static XDocument LoadFromNeuralNetwork(this Uri source)
        {
        return LoadFromNeuralNetworkPrivate(source);
    }

    public static XDocument LoadFromNeuralNetwork(this HttpResponseMessage source)
        {
        return LoadFromNeuralNetworkPrivate(source);
    }

    public static XDocument LoadFromNeuralNetwork(this HttpContent source)
        {
        return LoadFromNeuralNetworkPrivate(source);
    }

    public static XDocument LoadFromNeuralNetwork(this JsonDocument source)
        {
        return LoadFromNeuralNetworkPrivate(source);
    }

    public static XDocument LoadFromNeuralNetwork(this IEnumerable<XElement> source)
        {
        return LoadFromNeuralNetworkPrivate(source);
    }

    private static XDocument LoadFromNeuralNetworkPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromNeuralNetwork was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromNeuralNetwork is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromNeuralNetwork.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromNeuralNetwork.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromNeuralNetwork.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromNeuralNetwork completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromNeuralNetwork.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromNeuralNetwork could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromNeuralNetwork could not complete the requested XML operation.", exception);
        }
    }
}