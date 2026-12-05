using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromForensicsReportExtensions
    {
    public static XDocument LoadFromForensicsReport(this object source)
        {
        return LoadFromForensicsReportPrivate(source);
    }

    public static XDocument LoadFromForensicsReport(this XDocument source)
        {
        return LoadFromForensicsReportPrivate(source);
    }

    public static XDocument LoadFromForensicsReport(this XElement source)
        {
        return LoadFromForensicsReportPrivate(source);
    }

    public static XDocument LoadFromForensicsReport(this XNode source)
        {
        return LoadFromForensicsReportPrivate(source);
    }

    public static XDocument LoadFromForensicsReport(this XContainer source)
        {
        return LoadFromForensicsReportPrivate(source);
    }

    public static XDocument LoadFromForensicsReport(this XmlDocument source)
        {
        return LoadFromForensicsReportPrivate(source);
    }

    public static XDocument LoadFromForensicsReport(this XmlElement source)
        {
        return LoadFromForensicsReportPrivate(source);
    }

    public static XDocument LoadFromForensicsReport(this XmlNode source)
        {
        return LoadFromForensicsReportPrivate(source);
    }

    public static XDocument LoadFromForensicsReport(this string source)
        {
        return LoadFromForensicsReportPrivate(source);
    }

    public static XDocument LoadFromForensicsReport(this StringBuilder source)
        {
        return LoadFromForensicsReportPrivate(source);
    }

    public static XDocument LoadFromForensicsReport(this char[] source)
        {
        return LoadFromForensicsReportPrivate(source);
    }

    public static XDocument LoadFromForensicsReport(this byte[] source)
        {
        return LoadFromForensicsReportPrivate(source);
    }

    public static XDocument LoadFromForensicsReport(this Stream source)
        {
        return LoadFromForensicsReportPrivate(source);
    }

    public static XDocument LoadFromForensicsReport(this MemoryStream source)
        {
        return LoadFromForensicsReportPrivate(source);
    }

    public static XDocument LoadFromForensicsReport(this TextReader source)
        {
        return LoadFromForensicsReportPrivate(source);
    }

    public static XDocument LoadFromForensicsReport(this FileInfo source)
        {
        return LoadFromForensicsReportPrivate(source);
    }

    public static XDocument LoadFromForensicsReport(this DirectoryInfo source)
        {
        return LoadFromForensicsReportPrivate(source);
    }

    public static XDocument LoadFromForensicsReport(this Uri source)
        {
        return LoadFromForensicsReportPrivate(source);
    }

    public static XDocument LoadFromForensicsReport(this HttpResponseMessage source)
        {
        return LoadFromForensicsReportPrivate(source);
    }

    public static XDocument LoadFromForensicsReport(this HttpContent source)
        {
        return LoadFromForensicsReportPrivate(source);
    }

    public static XDocument LoadFromForensicsReport(this JsonDocument source)
        {
        return LoadFromForensicsReportPrivate(source);
    }

    public static XDocument LoadFromForensicsReport(this IEnumerable<XElement> source)
        {
        return LoadFromForensicsReportPrivate(source);
    }

    private static XDocument LoadFromForensicsReportPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromForensicsReport was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromForensicsReport is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromForensicsReport.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromForensicsReport.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromForensicsReport.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromForensicsReport completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromForensicsReport.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromForensicsReport could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromForensicsReport could not complete the requested XML operation.", exception);
        }
    }
}