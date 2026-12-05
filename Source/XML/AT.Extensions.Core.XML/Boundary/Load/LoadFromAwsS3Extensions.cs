using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromAwsS3Extensions
    {
    public static XDocument LoadFromAwsS3(this object source)
        {
        return LoadFromAwsS3Private(source);
    }

    public static XDocument LoadFromAwsS3(this XDocument source)
        {
        return LoadFromAwsS3Private(source);
    }

    public static XDocument LoadFromAwsS3(this XElement source)
        {
        return LoadFromAwsS3Private(source);
    }

    public static XDocument LoadFromAwsS3(this XNode source)
        {
        return LoadFromAwsS3Private(source);
    }

    public static XDocument LoadFromAwsS3(this XContainer source)
        {
        return LoadFromAwsS3Private(source);
    }

    public static XDocument LoadFromAwsS3(this XmlDocument source)
        {
        return LoadFromAwsS3Private(source);
    }

    public static XDocument LoadFromAwsS3(this XmlElement source)
        {
        return LoadFromAwsS3Private(source);
    }

    public static XDocument LoadFromAwsS3(this XmlNode source)
        {
        return LoadFromAwsS3Private(source);
    }

    public static XDocument LoadFromAwsS3(this string source)
        {
        return LoadFromAwsS3Private(source);
    }

    public static XDocument LoadFromAwsS3(this StringBuilder source)
        {
        return LoadFromAwsS3Private(source);
    }

    public static XDocument LoadFromAwsS3(this char[] source)
        {
        return LoadFromAwsS3Private(source);
    }

    public static XDocument LoadFromAwsS3(this byte[] source)
        {
        return LoadFromAwsS3Private(source);
    }

    public static XDocument LoadFromAwsS3(this Stream source)
        {
        return LoadFromAwsS3Private(source);
    }

    public static XDocument LoadFromAwsS3(this MemoryStream source)
        {
        return LoadFromAwsS3Private(source);
    }

    public static XDocument LoadFromAwsS3(this TextReader source)
        {
        return LoadFromAwsS3Private(source);
    }

    public static XDocument LoadFromAwsS3(this FileInfo source)
        {
        return LoadFromAwsS3Private(source);
    }

    public static XDocument LoadFromAwsS3(this DirectoryInfo source)
        {
        return LoadFromAwsS3Private(source);
    }

    public static XDocument LoadFromAwsS3(this Uri source)
        {
        return LoadFromAwsS3Private(source);
    }

    public static XDocument LoadFromAwsS3(this HttpResponseMessage source)
        {
        return LoadFromAwsS3Private(source);
    }

    public static XDocument LoadFromAwsS3(this HttpContent source)
        {
        return LoadFromAwsS3Private(source);
    }

    public static XDocument LoadFromAwsS3(this JsonDocument source)
        {
        return LoadFromAwsS3Private(source);
    }

    public static XDocument LoadFromAwsS3(this IEnumerable<XElement> source)
        {
        return LoadFromAwsS3Private(source);
    }

    private static XDocument LoadFromAwsS3Private(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromAwsS3 was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromAwsS3 is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromAwsS3.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromAwsS3.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromAwsS3.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromAwsS3 completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromAwsS3.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromAwsS3 could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromAwsS3 could not complete the requested XML operation.", exception);
        }
    }
}