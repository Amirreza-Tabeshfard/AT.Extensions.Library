using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromRfidExtensions
    {
    public static XDocument LoadFromRfid(this object source)
        {
        return LoadFromRfidPrivate(source);
    }

    public static XDocument LoadFromRfid(this XDocument source)
        {
        return LoadFromRfidPrivate(source);
    }

    public static XDocument LoadFromRfid(this XElement source)
        {
        return LoadFromRfidPrivate(source);
    }

    public static XDocument LoadFromRfid(this XNode source)
        {
        return LoadFromRfidPrivate(source);
    }

    public static XDocument LoadFromRfid(this XContainer source)
        {
        return LoadFromRfidPrivate(source);
    }

    public static XDocument LoadFromRfid(this XmlDocument source)
        {
        return LoadFromRfidPrivate(source);
    }

    public static XDocument LoadFromRfid(this XmlElement source)
        {
        return LoadFromRfidPrivate(source);
    }

    public static XDocument LoadFromRfid(this XmlNode source)
        {
        return LoadFromRfidPrivate(source);
    }

    public static XDocument LoadFromRfid(this string source)
        {
        return LoadFromRfidPrivate(source);
    }

    public static XDocument LoadFromRfid(this StringBuilder source)
        {
        return LoadFromRfidPrivate(source);
    }

    public static XDocument LoadFromRfid(this char[] source)
        {
        return LoadFromRfidPrivate(source);
    }

    public static XDocument LoadFromRfid(this byte[] source)
        {
        return LoadFromRfidPrivate(source);
    }

    public static XDocument LoadFromRfid(this Stream source)
        {
        return LoadFromRfidPrivate(source);
    }

    public static XDocument LoadFromRfid(this MemoryStream source)
        {
        return LoadFromRfidPrivate(source);
    }

    public static XDocument LoadFromRfid(this TextReader source)
        {
        return LoadFromRfidPrivate(source);
    }

    public static XDocument LoadFromRfid(this FileInfo source)
        {
        return LoadFromRfidPrivate(source);
    }

    public static XDocument LoadFromRfid(this DirectoryInfo source)
        {
        return LoadFromRfidPrivate(source);
    }

    public static XDocument LoadFromRfid(this Uri source)
        {
        return LoadFromRfidPrivate(source);
    }

    public static XDocument LoadFromRfid(this HttpResponseMessage source)
        {
        return LoadFromRfidPrivate(source);
    }

    public static XDocument LoadFromRfid(this HttpContent source)
        {
        return LoadFromRfidPrivate(source);
    }

    public static XDocument LoadFromRfid(this JsonDocument source)
        {
        return LoadFromRfidPrivate(source);
    }

    public static XDocument LoadFromRfid(this IEnumerable<XElement> source)
        {
        return LoadFromRfidPrivate(source);
    }

    private static XDocument LoadFromRfidPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromRfid was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromRfid is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromRfid.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromRfid.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromRfid.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromRfid completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromRfid.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromRfid could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromRfid could not complete the requested XML operation.", exception);
        }
    }
}