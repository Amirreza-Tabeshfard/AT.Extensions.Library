using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromPop3ServerExtensions
    {
    public static XDocument LoadFromPop3Server(this object source)
        {
        return LoadFromPop3ServerPrivate(source);
    }

    public static XDocument LoadFromPop3Server(this XDocument source)
        {
        return LoadFromPop3ServerPrivate(source);
    }

    public static XDocument LoadFromPop3Server(this XElement source)
        {
        return LoadFromPop3ServerPrivate(source);
    }

    public static XDocument LoadFromPop3Server(this XNode source)
        {
        return LoadFromPop3ServerPrivate(source);
    }

    public static XDocument LoadFromPop3Server(this XContainer source)
        {
        return LoadFromPop3ServerPrivate(source);
    }

    public static XDocument LoadFromPop3Server(this XmlDocument source)
        {
        return LoadFromPop3ServerPrivate(source);
    }

    public static XDocument LoadFromPop3Server(this XmlElement source)
        {
        return LoadFromPop3ServerPrivate(source);
    }

    public static XDocument LoadFromPop3Server(this XmlNode source)
        {
        return LoadFromPop3ServerPrivate(source);
    }

    public static XDocument LoadFromPop3Server(this string source)
        {
        return LoadFromPop3ServerPrivate(source);
    }

    public static XDocument LoadFromPop3Server(this StringBuilder source)
        {
        return LoadFromPop3ServerPrivate(source);
    }

    public static XDocument LoadFromPop3Server(this char[] source)
        {
        return LoadFromPop3ServerPrivate(source);
    }

    public static XDocument LoadFromPop3Server(this byte[] source)
        {
        return LoadFromPop3ServerPrivate(source);
    }

    public static XDocument LoadFromPop3Server(this Stream source)
        {
        return LoadFromPop3ServerPrivate(source);
    }

    public static XDocument LoadFromPop3Server(this MemoryStream source)
        {
        return LoadFromPop3ServerPrivate(source);
    }

    public static XDocument LoadFromPop3Server(this TextReader source)
        {
        return LoadFromPop3ServerPrivate(source);
    }

    public static XDocument LoadFromPop3Server(this FileInfo source)
        {
        return LoadFromPop3ServerPrivate(source);
    }

    public static XDocument LoadFromPop3Server(this DirectoryInfo source)
        {
        return LoadFromPop3ServerPrivate(source);
    }

    public static XDocument LoadFromPop3Server(this Uri source)
        {
        return LoadFromPop3ServerPrivate(source);
    }

    public static XDocument LoadFromPop3Server(this HttpResponseMessage source)
        {
        return LoadFromPop3ServerPrivate(source);
    }

    public static XDocument LoadFromPop3Server(this HttpContent source)
        {
        return LoadFromPop3ServerPrivate(source);
    }

    public static XDocument LoadFromPop3Server(this JsonDocument source)
        {
        return LoadFromPop3ServerPrivate(source);
    }

    public static XDocument LoadFromPop3Server(this IEnumerable<XElement> source)
        {
        return LoadFromPop3ServerPrivate(source);
    }

    private static XDocument LoadFromPop3ServerPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromPop3Server was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromPop3Server is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromPop3Server.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromPop3Server.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromPop3Server.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromPop3Server completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromPop3Server.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromPop3Server could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromPop3Server could not complete the requested XML operation.", exception);
        }
    }
}