using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromEventLogExtensions
    {
    public static XDocument LoadFromEventLog(this object source)
        {
        return LoadFromEventLogPrivate(source);
    }

    public static XDocument LoadFromEventLog(this XDocument source)
        {
        return LoadFromEventLogPrivate(source);
    }

    public static XDocument LoadFromEventLog(this XElement source)
        {
        return LoadFromEventLogPrivate(source);
    }

    public static XDocument LoadFromEventLog(this XNode source)
        {
        return LoadFromEventLogPrivate(source);
    }

    public static XDocument LoadFromEventLog(this XContainer source)
        {
        return LoadFromEventLogPrivate(source);
    }

    public static XDocument LoadFromEventLog(this XmlDocument source)
        {
        return LoadFromEventLogPrivate(source);
    }

    public static XDocument LoadFromEventLog(this XmlElement source)
        {
        return LoadFromEventLogPrivate(source);
    }

    public static XDocument LoadFromEventLog(this XmlNode source)
        {
        return LoadFromEventLogPrivate(source);
    }

    public static XDocument LoadFromEventLog(this string source)
        {
        return LoadFromEventLogPrivate(source);
    }

    public static XDocument LoadFromEventLog(this StringBuilder source)
        {
        return LoadFromEventLogPrivate(source);
    }

    public static XDocument LoadFromEventLog(this char[] source)
        {
        return LoadFromEventLogPrivate(source);
    }

    public static XDocument LoadFromEventLog(this byte[] source)
        {
        return LoadFromEventLogPrivate(source);
    }

    public static XDocument LoadFromEventLog(this Stream source)
        {
        return LoadFromEventLogPrivate(source);
    }

    public static XDocument LoadFromEventLog(this MemoryStream source)
        {
        return LoadFromEventLogPrivate(source);
    }

    public static XDocument LoadFromEventLog(this TextReader source)
        {
        return LoadFromEventLogPrivate(source);
    }

    public static XDocument LoadFromEventLog(this FileInfo source)
        {
        return LoadFromEventLogPrivate(source);
    }

    public static XDocument LoadFromEventLog(this DirectoryInfo source)
        {
        return LoadFromEventLogPrivate(source);
    }

    public static XDocument LoadFromEventLog(this Uri source)
        {
        return LoadFromEventLogPrivate(source);
    }

    public static XDocument LoadFromEventLog(this HttpResponseMessage source)
        {
        return LoadFromEventLogPrivate(source);
    }

    public static XDocument LoadFromEventLog(this HttpContent source)
        {
        return LoadFromEventLogPrivate(source);
    }

    public static XDocument LoadFromEventLog(this JsonDocument source)
        {
        return LoadFromEventLogPrivate(source);
    }

    public static XDocument LoadFromEventLog(this IEnumerable<XElement> source)
        {
        return LoadFromEventLogPrivate(source);
    }

    private static XDocument LoadFromEventLogPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromEventLog was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromEventLog is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromEventLog.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromEventLog.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromEventLog.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromEventLog completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromEventLog.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromEventLog could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromEventLog could not complete the requested XML operation.", exception);
        }
    }
}