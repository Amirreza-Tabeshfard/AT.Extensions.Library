using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromTextReaderExtensions
    {
    public static XDocument LoadFromTextReader(this object source)
        {
        return LoadFromTextReaderPrivate(source);
    }

    public static XDocument LoadFromTextReader(this XDocument source)
        {
        return LoadFromTextReaderPrivate(source);
    }

    public static XDocument LoadFromTextReader(this XElement source)
        {
        return LoadFromTextReaderPrivate(source);
    }

    public static XDocument LoadFromTextReader(this XNode source)
        {
        return LoadFromTextReaderPrivate(source);
    }

    public static XDocument LoadFromTextReader(this XContainer source)
        {
        return LoadFromTextReaderPrivate(source);
    }

    public static XDocument LoadFromTextReader(this XmlDocument source)
        {
        return LoadFromTextReaderPrivate(source);
    }

    public static XDocument LoadFromTextReader(this XmlElement source)
        {
        return LoadFromTextReaderPrivate(source);
    }

    public static XDocument LoadFromTextReader(this XmlNode source)
        {
        return LoadFromTextReaderPrivate(source);
    }

    public static XDocument LoadFromTextReader(this string source)
        {
        return LoadFromTextReaderPrivate(source);
    }

    public static XDocument LoadFromTextReader(this StringBuilder source)
        {
        return LoadFromTextReaderPrivate(source);
    }

    public static XDocument LoadFromTextReader(this char[] source)
        {
        return LoadFromTextReaderPrivate(source);
    }

    public static XDocument LoadFromTextReader(this byte[] source)
        {
        return LoadFromTextReaderPrivate(source);
    }

    public static XDocument LoadFromTextReader(this Stream source)
        {
        return LoadFromTextReaderPrivate(source);
    }

    public static XDocument LoadFromTextReader(this MemoryStream source)
        {
        return LoadFromTextReaderPrivate(source);
    }

    public static XDocument LoadFromTextReader(this TextReader source)
        {
        return LoadFromTextReaderPrivate(source);
    }

    public static XDocument LoadFromTextReader(this FileInfo source)
        {
        return LoadFromTextReaderPrivate(source);
    }

    public static XDocument LoadFromTextReader(this DirectoryInfo source)
        {
        return LoadFromTextReaderPrivate(source);
    }

    public static XDocument LoadFromTextReader(this Uri source)
        {
        return LoadFromTextReaderPrivate(source);
    }

    public static XDocument LoadFromTextReader(this HttpResponseMessage source)
        {
        return LoadFromTextReaderPrivate(source);
    }

    public static XDocument LoadFromTextReader(this HttpContent source)
        {
        return LoadFromTextReaderPrivate(source);
    }

    public static XDocument LoadFromTextReader(this JsonDocument source)
        {
        return LoadFromTextReaderPrivate(source);
    }

    public static XDocument LoadFromTextReader(this IEnumerable<XElement> source)
        {
        return LoadFromTextReaderPrivate(source);
    }

    private static XDocument LoadFromTextReaderPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromTextReader was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromTextReader is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromTextReader.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromTextReader.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromTextReader.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromTextReader completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromTextReader.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromTextReader could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromTextReader could not complete the requested XML operation.", exception);
        }
    }
}