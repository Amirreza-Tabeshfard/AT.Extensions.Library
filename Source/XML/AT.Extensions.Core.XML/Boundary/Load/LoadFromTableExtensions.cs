using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromTableExtensions
    {
    public static XDocument LoadFromTable(this object source)
        {
        return LoadFromTablePrivate(source);
    }

    public static XDocument LoadFromTable(this XDocument source)
        {
        return LoadFromTablePrivate(source);
    }

    public static XDocument LoadFromTable(this XElement source)
        {
        return LoadFromTablePrivate(source);
    }

    public static XDocument LoadFromTable(this XNode source)
        {
        return LoadFromTablePrivate(source);
    }

    public static XDocument LoadFromTable(this XContainer source)
        {
        return LoadFromTablePrivate(source);
    }

    public static XDocument LoadFromTable(this XmlDocument source)
        {
        return LoadFromTablePrivate(source);
    }

    public static XDocument LoadFromTable(this XmlElement source)
        {
        return LoadFromTablePrivate(source);
    }

    public static XDocument LoadFromTable(this XmlNode source)
        {
        return LoadFromTablePrivate(source);
    }

    public static XDocument LoadFromTable(this string source)
        {
        return LoadFromTablePrivate(source);
    }

    public static XDocument LoadFromTable(this StringBuilder source)
        {
        return LoadFromTablePrivate(source);
    }

    public static XDocument LoadFromTable(this char[] source)
        {
        return LoadFromTablePrivate(source);
    }

    public static XDocument LoadFromTable(this byte[] source)
        {
        return LoadFromTablePrivate(source);
    }

    public static XDocument LoadFromTable(this Stream source)
        {
        return LoadFromTablePrivate(source);
    }

    public static XDocument LoadFromTable(this MemoryStream source)
        {
        return LoadFromTablePrivate(source);
    }

    public static XDocument LoadFromTable(this TextReader source)
        {
        return LoadFromTablePrivate(source);
    }

    public static XDocument LoadFromTable(this FileInfo source)
        {
        return LoadFromTablePrivate(source);
    }

    public static XDocument LoadFromTable(this DirectoryInfo source)
        {
        return LoadFromTablePrivate(source);
    }

    public static XDocument LoadFromTable(this Uri source)
        {
        return LoadFromTablePrivate(source);
    }

    public static XDocument LoadFromTable(this HttpResponseMessage source)
        {
        return LoadFromTablePrivate(source);
    }

    public static XDocument LoadFromTable(this HttpContent source)
        {
        return LoadFromTablePrivate(source);
    }

    public static XDocument LoadFromTable(this JsonDocument source)
        {
        return LoadFromTablePrivate(source);
    }

    public static XDocument LoadFromTable(this IEnumerable<XElement> source)
        {
        return LoadFromTablePrivate(source);
    }

    private static XDocument LoadFromTablePrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromTable was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromTable is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromTable.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromTable.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromTable.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromTable completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromTable.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromTable could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromTable could not complete the requested XML operation.", exception);
        }
    }
}