using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromStringExtensions
    {
    public static XDocument LoadFromString(this object source)
        {
        return LoadFromStringPrivate(source);
    }

    public static XDocument LoadFromString(this XDocument source)
        {
        return LoadFromStringPrivate(source);
    }

    public static XDocument LoadFromString(this XElement source)
        {
        return LoadFromStringPrivate(source);
    }

    public static XDocument LoadFromString(this XNode source)
        {
        return LoadFromStringPrivate(source);
    }

    public static XDocument LoadFromString(this XContainer source)
        {
        return LoadFromStringPrivate(source);
    }

    public static XDocument LoadFromString(this XmlDocument source)
        {
        return LoadFromStringPrivate(source);
    }

    public static XDocument LoadFromString(this XmlElement source)
        {
        return LoadFromStringPrivate(source);
    }

    public static XDocument LoadFromString(this XmlNode source)
        {
        return LoadFromStringPrivate(source);
    }

    public static XDocument LoadFromString(this string source)
        {
        return LoadFromStringPrivate(source);
    }

    public static XDocument LoadFromString(this StringBuilder source)
        {
        return LoadFromStringPrivate(source);
    }

    public static XDocument LoadFromString(this char[] source)
        {
        return LoadFromStringPrivate(source);
    }

    public static XDocument LoadFromString(this byte[] source)
        {
        return LoadFromStringPrivate(source);
    }

    public static XDocument LoadFromString(this Stream source)
        {
        return LoadFromStringPrivate(source);
    }

    public static XDocument LoadFromString(this MemoryStream source)
        {
        return LoadFromStringPrivate(source);
    }

    public static XDocument LoadFromString(this TextReader source)
        {
        return LoadFromStringPrivate(source);
    }

    public static XDocument LoadFromString(this FileInfo source)
        {
        return LoadFromStringPrivate(source);
    }

    public static XDocument LoadFromString(this DirectoryInfo source)
        {
        return LoadFromStringPrivate(source);
    }

    public static XDocument LoadFromString(this Uri source)
        {
        return LoadFromStringPrivate(source);
    }

    public static XDocument LoadFromString(this HttpResponseMessage source)
        {
        return LoadFromStringPrivate(source);
    }

    public static XDocument LoadFromString(this HttpContent source)
        {
        return LoadFromStringPrivate(source);
    }

    public static XDocument LoadFromString(this JsonDocument source)
        {
        return LoadFromStringPrivate(source);
    }

    public static XDocument LoadFromString(this IEnumerable<XElement> source)
        {
        return LoadFromStringPrivate(source);
    }

    private static XDocument LoadFromStringPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromString was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromString is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromString.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromString.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromString.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromString completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromString.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromString could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromString could not complete the requested XML operation.", exception);
        }
    }
}