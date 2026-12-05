using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromCsvExtensions
    {
    public static XDocument LoadFromCsv(this object source)
        {
        return LoadFromCsvPrivate(source);
    }

    public static XDocument LoadFromCsv(this XDocument source)
        {
        return LoadFromCsvPrivate(source);
    }

    public static XDocument LoadFromCsv(this XElement source)
        {
        return LoadFromCsvPrivate(source);
    }

    public static XDocument LoadFromCsv(this XNode source)
        {
        return LoadFromCsvPrivate(source);
    }

    public static XDocument LoadFromCsv(this XContainer source)
        {
        return LoadFromCsvPrivate(source);
    }

    public static XDocument LoadFromCsv(this XmlDocument source)
        {
        return LoadFromCsvPrivate(source);
    }

    public static XDocument LoadFromCsv(this XmlElement source)
        {
        return LoadFromCsvPrivate(source);
    }

    public static XDocument LoadFromCsv(this XmlNode source)
        {
        return LoadFromCsvPrivate(source);
    }

    public static XDocument LoadFromCsv(this string source)
        {
        return LoadFromCsvPrivate(source);
    }

    public static XDocument LoadFromCsv(this StringBuilder source)
        {
        return LoadFromCsvPrivate(source);
    }

    public static XDocument LoadFromCsv(this char[] source)
        {
        return LoadFromCsvPrivate(source);
    }

    public static XDocument LoadFromCsv(this byte[] source)
        {
        return LoadFromCsvPrivate(source);
    }

    public static XDocument LoadFromCsv(this Stream source)
        {
        return LoadFromCsvPrivate(source);
    }

    public static XDocument LoadFromCsv(this MemoryStream source)
        {
        return LoadFromCsvPrivate(source);
    }

    public static XDocument LoadFromCsv(this TextReader source)
        {
        return LoadFromCsvPrivate(source);
    }

    public static XDocument LoadFromCsv(this FileInfo source)
        {
        return LoadFromCsvPrivate(source);
    }

    public static XDocument LoadFromCsv(this DirectoryInfo source)
        {
        return LoadFromCsvPrivate(source);
    }

    public static XDocument LoadFromCsv(this Uri source)
        {
        return LoadFromCsvPrivate(source);
    }

    public static XDocument LoadFromCsv(this HttpResponseMessage source)
        {
        return LoadFromCsvPrivate(source);
    }

    public static XDocument LoadFromCsv(this HttpContent source)
        {
        return LoadFromCsvPrivate(source);
    }

    public static XDocument LoadFromCsv(this JsonDocument source)
        {
        return LoadFromCsvPrivate(source);
    }

    public static XDocument LoadFromCsv(this IEnumerable<XElement> source)
        {
        return LoadFromCsvPrivate(source);
    }

    private static XDocument LoadFromCsvPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromCsv was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromCsv is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromCsv.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromCsv.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromCsv.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromCsv completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromCsv.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromCsv could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromCsv could not complete the requested XML operation.", exception);
        }
    }
}