using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromExcelExtensions
    {
    public static XDocument LoadFromExcel(this object source)
        {
        return LoadFromExcelPrivate(source);
    }

    public static XDocument LoadFromExcel(this XDocument source)
        {
        return LoadFromExcelPrivate(source);
    }

    public static XDocument LoadFromExcel(this XElement source)
        {
        return LoadFromExcelPrivate(source);
    }

    public static XDocument LoadFromExcel(this XNode source)
        {
        return LoadFromExcelPrivate(source);
    }

    public static XDocument LoadFromExcel(this XContainer source)
        {
        return LoadFromExcelPrivate(source);
    }

    public static XDocument LoadFromExcel(this XmlDocument source)
        {
        return LoadFromExcelPrivate(source);
    }

    public static XDocument LoadFromExcel(this XmlElement source)
        {
        return LoadFromExcelPrivate(source);
    }

    public static XDocument LoadFromExcel(this XmlNode source)
        {
        return LoadFromExcelPrivate(source);
    }

    public static XDocument LoadFromExcel(this string source)
        {
        return LoadFromExcelPrivate(source);
    }

    public static XDocument LoadFromExcel(this StringBuilder source)
        {
        return LoadFromExcelPrivate(source);
    }

    public static XDocument LoadFromExcel(this char[] source)
        {
        return LoadFromExcelPrivate(source);
    }

    public static XDocument LoadFromExcel(this byte[] source)
        {
        return LoadFromExcelPrivate(source);
    }

    public static XDocument LoadFromExcel(this Stream source)
        {
        return LoadFromExcelPrivate(source);
    }

    public static XDocument LoadFromExcel(this MemoryStream source)
        {
        return LoadFromExcelPrivate(source);
    }

    public static XDocument LoadFromExcel(this TextReader source)
        {
        return LoadFromExcelPrivate(source);
    }

    public static XDocument LoadFromExcel(this FileInfo source)
        {
        return LoadFromExcelPrivate(source);
    }

    public static XDocument LoadFromExcel(this DirectoryInfo source)
        {
        return LoadFromExcelPrivate(source);
    }

    public static XDocument LoadFromExcel(this Uri source)
        {
        return LoadFromExcelPrivate(source);
    }

    public static XDocument LoadFromExcel(this HttpResponseMessage source)
        {
        return LoadFromExcelPrivate(source);
    }

    public static XDocument LoadFromExcel(this HttpContent source)
        {
        return LoadFromExcelPrivate(source);
    }

    public static XDocument LoadFromExcel(this JsonDocument source)
        {
        return LoadFromExcelPrivate(source);
    }

    public static XDocument LoadFromExcel(this IEnumerable<XElement> source)
        {
        return LoadFromExcelPrivate(source);
    }

    private static XDocument LoadFromExcelPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromExcel was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromExcel is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromExcel.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromExcel.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromExcel.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromExcel completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromExcel.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromExcel could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromExcel could not complete the requested XML operation.", exception);
        }
    }
}