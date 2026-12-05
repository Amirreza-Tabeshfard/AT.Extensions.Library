using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromJsonExtensions
    {
    public static XDocument LoadFromJson(this object source)
        {
        return LoadFromJsonPrivate(source);
    }

    public static XDocument LoadFromJson(this XDocument source)
        {
        return LoadFromJsonPrivate(source);
    }

    public static XDocument LoadFromJson(this XElement source)
        {
        return LoadFromJsonPrivate(source);
    }

    public static XDocument LoadFromJson(this XNode source)
        {
        return LoadFromJsonPrivate(source);
    }

    public static XDocument LoadFromJson(this XContainer source)
        {
        return LoadFromJsonPrivate(source);
    }

    public static XDocument LoadFromJson(this XmlDocument source)
        {
        return LoadFromJsonPrivate(source);
    }

    public static XDocument LoadFromJson(this XmlElement source)
        {
        return LoadFromJsonPrivate(source);
    }

    public static XDocument LoadFromJson(this XmlNode source)
        {
        return LoadFromJsonPrivate(source);
    }

    public static XDocument LoadFromJson(this string source)
        {
        return LoadFromJsonPrivate(source);
    }

    public static XDocument LoadFromJson(this StringBuilder source)
        {
        return LoadFromJsonPrivate(source);
    }

    public static XDocument LoadFromJson(this char[] source)
        {
        return LoadFromJsonPrivate(source);
    }

    public static XDocument LoadFromJson(this byte[] source)
        {
        return LoadFromJsonPrivate(source);
    }

    public static XDocument LoadFromJson(this Stream source)
        {
        return LoadFromJsonPrivate(source);
    }

    public static XDocument LoadFromJson(this MemoryStream source)
        {
        return LoadFromJsonPrivate(source);
    }

    public static XDocument LoadFromJson(this TextReader source)
        {
        return LoadFromJsonPrivate(source);
    }

    public static XDocument LoadFromJson(this FileInfo source)
        {
        return LoadFromJsonPrivate(source);
    }

    public static XDocument LoadFromJson(this DirectoryInfo source)
        {
        return LoadFromJsonPrivate(source);
    }

    public static XDocument LoadFromJson(this Uri source)
        {
        return LoadFromJsonPrivate(source);
    }

    public static XDocument LoadFromJson(this HttpResponseMessage source)
        {
        return LoadFromJsonPrivate(source);
    }

    public static XDocument LoadFromJson(this HttpContent source)
        {
        return LoadFromJsonPrivate(source);
    }

    public static XDocument LoadFromJson(this JsonDocument source)
        {
        return LoadFromJsonPrivate(source);
    }

    public static XDocument LoadFromJson(this IEnumerable<XElement> source)
        {
        return LoadFromJsonPrivate(source);
    }

    private static XDocument LoadFromJsonPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromJson was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromJson is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromJson.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromJson.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromJson.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromJson completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromJson.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromJson could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromJson could not complete the requested XML operation.", exception);
        }
    }
}