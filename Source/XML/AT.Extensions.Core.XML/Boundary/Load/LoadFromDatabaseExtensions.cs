using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromDatabaseExtensions
    {
    public static XDocument LoadFromDatabase(this object source)
        {
        return LoadFromDatabasePrivate(source);
    }

    public static XDocument LoadFromDatabase(this XDocument source)
        {
        return LoadFromDatabasePrivate(source);
    }

    public static XDocument LoadFromDatabase(this XElement source)
        {
        return LoadFromDatabasePrivate(source);
    }

    public static XDocument LoadFromDatabase(this XNode source)
        {
        return LoadFromDatabasePrivate(source);
    }

    public static XDocument LoadFromDatabase(this XContainer source)
        {
        return LoadFromDatabasePrivate(source);
    }

    public static XDocument LoadFromDatabase(this XmlDocument source)
        {
        return LoadFromDatabasePrivate(source);
    }

    public static XDocument LoadFromDatabase(this XmlElement source)
        {
        return LoadFromDatabasePrivate(source);
    }

    public static XDocument LoadFromDatabase(this XmlNode source)
        {
        return LoadFromDatabasePrivate(source);
    }

    public static XDocument LoadFromDatabase(this string source)
        {
        return LoadFromDatabasePrivate(source);
    }

    public static XDocument LoadFromDatabase(this StringBuilder source)
        {
        return LoadFromDatabasePrivate(source);
    }

    public static XDocument LoadFromDatabase(this char[] source)
        {
        return LoadFromDatabasePrivate(source);
    }

    public static XDocument LoadFromDatabase(this byte[] source)
        {
        return LoadFromDatabasePrivate(source);
    }

    public static XDocument LoadFromDatabase(this Stream source)
        {
        return LoadFromDatabasePrivate(source);
    }

    public static XDocument LoadFromDatabase(this MemoryStream source)
        {
        return LoadFromDatabasePrivate(source);
    }

    public static XDocument LoadFromDatabase(this TextReader source)
        {
        return LoadFromDatabasePrivate(source);
    }

    public static XDocument LoadFromDatabase(this FileInfo source)
        {
        return LoadFromDatabasePrivate(source);
    }

    public static XDocument LoadFromDatabase(this DirectoryInfo source)
        {
        return LoadFromDatabasePrivate(source);
    }

    public static XDocument LoadFromDatabase(this Uri source)
        {
        return LoadFromDatabasePrivate(source);
    }

    public static XDocument LoadFromDatabase(this HttpResponseMessage source)
        {
        return LoadFromDatabasePrivate(source);
    }

    public static XDocument LoadFromDatabase(this HttpContent source)
        {
        return LoadFromDatabasePrivate(source);
    }

    public static XDocument LoadFromDatabase(this JsonDocument source)
        {
        return LoadFromDatabasePrivate(source);
    }

    public static XDocument LoadFromDatabase(this IEnumerable<XElement> source)
        {
        return LoadFromDatabasePrivate(source);
    }

    private static XDocument LoadFromDatabasePrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromDatabase was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromDatabase is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromDatabase.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromDatabase.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromDatabase.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromDatabase completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromDatabase.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromDatabase could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromDatabase could not complete the requested XML operation.", exception);
        }
    }
}