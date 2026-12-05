using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromGraphQlExtensions
    {
    public static XDocument LoadFromGraphQl(this object source)
        {
        return LoadFromGraphQlPrivate(source);
    }

    public static XDocument LoadFromGraphQl(this XDocument source)
        {
        return LoadFromGraphQlPrivate(source);
    }

    public static XDocument LoadFromGraphQl(this XElement source)
        {
        return LoadFromGraphQlPrivate(source);
    }

    public static XDocument LoadFromGraphQl(this XNode source)
        {
        return LoadFromGraphQlPrivate(source);
    }

    public static XDocument LoadFromGraphQl(this XContainer source)
        {
        return LoadFromGraphQlPrivate(source);
    }

    public static XDocument LoadFromGraphQl(this XmlDocument source)
        {
        return LoadFromGraphQlPrivate(source);
    }

    public static XDocument LoadFromGraphQl(this XmlElement source)
        {
        return LoadFromGraphQlPrivate(source);
    }

    public static XDocument LoadFromGraphQl(this XmlNode source)
        {
        return LoadFromGraphQlPrivate(source);
    }

    public static XDocument LoadFromGraphQl(this string source)
        {
        return LoadFromGraphQlPrivate(source);
    }

    public static XDocument LoadFromGraphQl(this StringBuilder source)
        {
        return LoadFromGraphQlPrivate(source);
    }

    public static XDocument LoadFromGraphQl(this char[] source)
        {
        return LoadFromGraphQlPrivate(source);
    }

    public static XDocument LoadFromGraphQl(this byte[] source)
        {
        return LoadFromGraphQlPrivate(source);
    }

    public static XDocument LoadFromGraphQl(this Stream source)
        {
        return LoadFromGraphQlPrivate(source);
    }

    public static XDocument LoadFromGraphQl(this MemoryStream source)
        {
        return LoadFromGraphQlPrivate(source);
    }

    public static XDocument LoadFromGraphQl(this TextReader source)
        {
        return LoadFromGraphQlPrivate(source);
    }

    public static XDocument LoadFromGraphQl(this FileInfo source)
        {
        return LoadFromGraphQlPrivate(source);
    }

    public static XDocument LoadFromGraphQl(this DirectoryInfo source)
        {
        return LoadFromGraphQlPrivate(source);
    }

    public static XDocument LoadFromGraphQl(this Uri source)
        {
        return LoadFromGraphQlPrivate(source);
    }

    public static XDocument LoadFromGraphQl(this HttpResponseMessage source)
        {
        return LoadFromGraphQlPrivate(source);
    }

    public static XDocument LoadFromGraphQl(this HttpContent source)
        {
        return LoadFromGraphQlPrivate(source);
    }

    public static XDocument LoadFromGraphQl(this JsonDocument source)
        {
        return LoadFromGraphQlPrivate(source);
    }

    public static XDocument LoadFromGraphQl(this IEnumerable<XElement> source)
        {
        return LoadFromGraphQlPrivate(source);
    }

    private static XDocument LoadFromGraphQlPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromGraphQl was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromGraphQl is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromGraphQl.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromGraphQl.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromGraphQl.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromGraphQl completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromGraphQl.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromGraphQl could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromGraphQl could not complete the requested XML operation.", exception);
        }
    }
}