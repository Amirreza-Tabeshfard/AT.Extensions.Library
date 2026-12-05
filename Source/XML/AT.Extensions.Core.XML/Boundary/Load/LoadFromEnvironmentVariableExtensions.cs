using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromEnvironmentVariableExtensions
    {
    public static XDocument LoadFromEnvironmentVariable(this object source)
        {
        return LoadFromEnvironmentVariablePrivate(source);
    }

    public static XDocument LoadFromEnvironmentVariable(this XDocument source)
        {
        return LoadFromEnvironmentVariablePrivate(source);
    }

    public static XDocument LoadFromEnvironmentVariable(this XElement source)
        {
        return LoadFromEnvironmentVariablePrivate(source);
    }

    public static XDocument LoadFromEnvironmentVariable(this XNode source)
        {
        return LoadFromEnvironmentVariablePrivate(source);
    }

    public static XDocument LoadFromEnvironmentVariable(this XContainer source)
        {
        return LoadFromEnvironmentVariablePrivate(source);
    }

    public static XDocument LoadFromEnvironmentVariable(this XmlDocument source)
        {
        return LoadFromEnvironmentVariablePrivate(source);
    }

    public static XDocument LoadFromEnvironmentVariable(this XmlElement source)
        {
        return LoadFromEnvironmentVariablePrivate(source);
    }

    public static XDocument LoadFromEnvironmentVariable(this XmlNode source)
        {
        return LoadFromEnvironmentVariablePrivate(source);
    }

    public static XDocument LoadFromEnvironmentVariable(this string source)
        {
        return LoadFromEnvironmentVariablePrivate(source);
    }

    public static XDocument LoadFromEnvironmentVariable(this StringBuilder source)
        {
        return LoadFromEnvironmentVariablePrivate(source);
    }

    public static XDocument LoadFromEnvironmentVariable(this char[] source)
        {
        return LoadFromEnvironmentVariablePrivate(source);
    }

    public static XDocument LoadFromEnvironmentVariable(this byte[] source)
        {
        return LoadFromEnvironmentVariablePrivate(source);
    }

    public static XDocument LoadFromEnvironmentVariable(this Stream source)
        {
        return LoadFromEnvironmentVariablePrivate(source);
    }

    public static XDocument LoadFromEnvironmentVariable(this MemoryStream source)
        {
        return LoadFromEnvironmentVariablePrivate(source);
    }

    public static XDocument LoadFromEnvironmentVariable(this TextReader source)
        {
        return LoadFromEnvironmentVariablePrivate(source);
    }

    public static XDocument LoadFromEnvironmentVariable(this FileInfo source)
        {
        return LoadFromEnvironmentVariablePrivate(source);
    }

    public static XDocument LoadFromEnvironmentVariable(this DirectoryInfo source)
        {
        return LoadFromEnvironmentVariablePrivate(source);
    }

    public static XDocument LoadFromEnvironmentVariable(this Uri source)
        {
        return LoadFromEnvironmentVariablePrivate(source);
    }

    public static XDocument LoadFromEnvironmentVariable(this HttpResponseMessage source)
        {
        return LoadFromEnvironmentVariablePrivate(source);
    }

    public static XDocument LoadFromEnvironmentVariable(this HttpContent source)
        {
        return LoadFromEnvironmentVariablePrivate(source);
    }

    public static XDocument LoadFromEnvironmentVariable(this JsonDocument source)
        {
        return LoadFromEnvironmentVariablePrivate(source);
    }

    public static XDocument LoadFromEnvironmentVariable(this IEnumerable<XElement> source)
        {
        return LoadFromEnvironmentVariablePrivate(source);
    }

    private static XDocument LoadFromEnvironmentVariablePrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromEnvironmentVariable was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromEnvironmentVariable is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromEnvironmentVariable.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromEnvironmentVariable.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromEnvironmentVariable.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromEnvironmentVariable completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromEnvironmentVariable.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromEnvironmentVariable could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromEnvironmentVariable could not complete the requested XML operation.", exception);
        }
    }
}