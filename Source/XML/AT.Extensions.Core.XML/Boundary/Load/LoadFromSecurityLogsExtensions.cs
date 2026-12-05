using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromSecurityLogsExtensions
    {
    public static XDocument LoadFromSecurityLogs(this object source)
        {
        return LoadFromSecurityLogsPrivate(source);
    }

    public static XDocument LoadFromSecurityLogs(this XDocument source)
        {
        return LoadFromSecurityLogsPrivate(source);
    }

    public static XDocument LoadFromSecurityLogs(this XElement source)
        {
        return LoadFromSecurityLogsPrivate(source);
    }

    public static XDocument LoadFromSecurityLogs(this XNode source)
        {
        return LoadFromSecurityLogsPrivate(source);
    }

    public static XDocument LoadFromSecurityLogs(this XContainer source)
        {
        return LoadFromSecurityLogsPrivate(source);
    }

    public static XDocument LoadFromSecurityLogs(this XmlDocument source)
        {
        return LoadFromSecurityLogsPrivate(source);
    }

    public static XDocument LoadFromSecurityLogs(this XmlElement source)
        {
        return LoadFromSecurityLogsPrivate(source);
    }

    public static XDocument LoadFromSecurityLogs(this XmlNode source)
        {
        return LoadFromSecurityLogsPrivate(source);
    }

    public static XDocument LoadFromSecurityLogs(this string source)
        {
        return LoadFromSecurityLogsPrivate(source);
    }

    public static XDocument LoadFromSecurityLogs(this StringBuilder source)
        {
        return LoadFromSecurityLogsPrivate(source);
    }

    public static XDocument LoadFromSecurityLogs(this char[] source)
        {
        return LoadFromSecurityLogsPrivate(source);
    }

    public static XDocument LoadFromSecurityLogs(this byte[] source)
        {
        return LoadFromSecurityLogsPrivate(source);
    }

    public static XDocument LoadFromSecurityLogs(this Stream source)
        {
        return LoadFromSecurityLogsPrivate(source);
    }

    public static XDocument LoadFromSecurityLogs(this MemoryStream source)
        {
        return LoadFromSecurityLogsPrivate(source);
    }

    public static XDocument LoadFromSecurityLogs(this TextReader source)
        {
        return LoadFromSecurityLogsPrivate(source);
    }

    public static XDocument LoadFromSecurityLogs(this FileInfo source)
        {
        return LoadFromSecurityLogsPrivate(source);
    }

    public static XDocument LoadFromSecurityLogs(this DirectoryInfo source)
        {
        return LoadFromSecurityLogsPrivate(source);
    }

    public static XDocument LoadFromSecurityLogs(this Uri source)
        {
        return LoadFromSecurityLogsPrivate(source);
    }

    public static XDocument LoadFromSecurityLogs(this HttpResponseMessage source)
        {
        return LoadFromSecurityLogsPrivate(source);
    }

    public static XDocument LoadFromSecurityLogs(this HttpContent source)
        {
        return LoadFromSecurityLogsPrivate(source);
    }

    public static XDocument LoadFromSecurityLogs(this JsonDocument source)
        {
        return LoadFromSecurityLogsPrivate(source);
    }

    public static XDocument LoadFromSecurityLogs(this IEnumerable<XElement> source)
        {
        return LoadFromSecurityLogsPrivate(source);
    }

    private static XDocument LoadFromSecurityLogsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromSecurityLogs was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromSecurityLogs is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromSecurityLogs.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromSecurityLogs.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromSecurityLogs.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromSecurityLogs completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromSecurityLogs.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromSecurityLogs could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromSecurityLogs could not complete the requested XML operation.", exception);
        }
    }
}