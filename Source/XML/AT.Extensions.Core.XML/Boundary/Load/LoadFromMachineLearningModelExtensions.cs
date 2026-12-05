using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromMachineLearningModelExtensions
    {
    public static XDocument LoadFromMachineLearningModel(this object source)
        {
        return LoadFromMachineLearningModelPrivate(source);
    }

    public static XDocument LoadFromMachineLearningModel(this XDocument source)
        {
        return LoadFromMachineLearningModelPrivate(source);
    }

    public static XDocument LoadFromMachineLearningModel(this XElement source)
        {
        return LoadFromMachineLearningModelPrivate(source);
    }

    public static XDocument LoadFromMachineLearningModel(this XNode source)
        {
        return LoadFromMachineLearningModelPrivate(source);
    }

    public static XDocument LoadFromMachineLearningModel(this XContainer source)
        {
        return LoadFromMachineLearningModelPrivate(source);
    }

    public static XDocument LoadFromMachineLearningModel(this XmlDocument source)
        {
        return LoadFromMachineLearningModelPrivate(source);
    }

    public static XDocument LoadFromMachineLearningModel(this XmlElement source)
        {
        return LoadFromMachineLearningModelPrivate(source);
    }

    public static XDocument LoadFromMachineLearningModel(this XmlNode source)
        {
        return LoadFromMachineLearningModelPrivate(source);
    }

    public static XDocument LoadFromMachineLearningModel(this string source)
        {
        return LoadFromMachineLearningModelPrivate(source);
    }

    public static XDocument LoadFromMachineLearningModel(this StringBuilder source)
        {
        return LoadFromMachineLearningModelPrivate(source);
    }

    public static XDocument LoadFromMachineLearningModel(this char[] source)
        {
        return LoadFromMachineLearningModelPrivate(source);
    }

    public static XDocument LoadFromMachineLearningModel(this byte[] source)
        {
        return LoadFromMachineLearningModelPrivate(source);
    }

    public static XDocument LoadFromMachineLearningModel(this Stream source)
        {
        return LoadFromMachineLearningModelPrivate(source);
    }

    public static XDocument LoadFromMachineLearningModel(this MemoryStream source)
        {
        return LoadFromMachineLearningModelPrivate(source);
    }

    public static XDocument LoadFromMachineLearningModel(this TextReader source)
        {
        return LoadFromMachineLearningModelPrivate(source);
    }

    public static XDocument LoadFromMachineLearningModel(this FileInfo source)
        {
        return LoadFromMachineLearningModelPrivate(source);
    }

    public static XDocument LoadFromMachineLearningModel(this DirectoryInfo source)
        {
        return LoadFromMachineLearningModelPrivate(source);
    }

    public static XDocument LoadFromMachineLearningModel(this Uri source)
        {
        return LoadFromMachineLearningModelPrivate(source);
    }

    public static XDocument LoadFromMachineLearningModel(this HttpResponseMessage source)
        {
        return LoadFromMachineLearningModelPrivate(source);
    }

    public static XDocument LoadFromMachineLearningModel(this HttpContent source)
        {
        return LoadFromMachineLearningModelPrivate(source);
    }

    public static XDocument LoadFromMachineLearningModel(this JsonDocument source)
        {
        return LoadFromMachineLearningModelPrivate(source);
    }

    public static XDocument LoadFromMachineLearningModel(this IEnumerable<XElement> source)
        {
        return LoadFromMachineLearningModelPrivate(source);
    }

    private static XDocument LoadFromMachineLearningModelPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromMachineLearningModel was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromMachineLearningModel is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromMachineLearningModel.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromMachineLearningModel.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromMachineLearningModel.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromMachineLearningModel completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromMachineLearningModel.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromMachineLearningModel could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromMachineLearningModel could not complete the requested XML operation.", exception);
        }
    }
}