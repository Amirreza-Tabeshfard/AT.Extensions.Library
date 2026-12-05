using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Get;

public static class GetElementValueOrEmptyExtensions
    {
    public static string GetElementValueOrEmpty(this XDocument source, string? elementName = null)
        {
        return GetElementValueOrEmptyPrivate(source, elementName);
    }

    public static string GetElementValueOrEmpty(this XElement source, string? elementName = null)
        {
        return GetElementValueOrEmptyPrivate(source, elementName);
    }

    public static string GetElementValueOrEmpty(this XNode source, string? elementName = null)
        {
        return GetElementValueOrEmptyPrivate(source, elementName);
    }

    public static string GetElementValueOrEmpty(this XContainer source, string? elementName = null)
        {
        return GetElementValueOrEmptyPrivate(source, elementName);
    }

    public static string GetElementValueOrEmpty(this XmlDocument source, string? elementName = null)
        {
        return GetElementValueOrEmptyPrivate(source, elementName);
    }

    public static string GetElementValueOrEmpty(this XmlElement source, string? elementName = null)
        {
        return GetElementValueOrEmptyPrivate(source, elementName);
    }

    public static string GetElementValueOrEmpty(this XmlNode source, string? elementName = null)
        {
        return GetElementValueOrEmptyPrivate(source, elementName);
    }

    public static string GetElementValueOrEmpty(this string source, string? elementName = null)
        {
        return GetElementValueOrEmptyPrivate(source, elementName);
    }

    public static string GetElementValueOrEmpty(this StringBuilder source, string? elementName = null)
        {
        return GetElementValueOrEmptyPrivate(source, elementName);
    }

    public static string GetElementValueOrEmpty(this char[] source, string? elementName = null)
        {
        return GetElementValueOrEmptyPrivate(source, elementName);
    }

    public static string GetElementValueOrEmpty(this byte[] source, string? elementName = null)
        {
        return GetElementValueOrEmptyPrivate(source, elementName);
    }

    public static string GetElementValueOrEmpty(this Stream source, string? elementName = null)
        {
        return GetElementValueOrEmptyPrivate(source, elementName);
    }

    public static string GetElementValueOrEmpty(this MemoryStream source, string? elementName = null)
        {
        return GetElementValueOrEmptyPrivate(source, elementName);
    }

    public static string GetElementValueOrEmpty(this TextReader source, string? elementName = null)
        {
        return GetElementValueOrEmptyPrivate(source, elementName);
    }

    public static string GetElementValueOrEmpty(this FileInfo source, string? elementName = null)
        {
        return GetElementValueOrEmptyPrivate(source, elementName);
    }

    public static string GetElementValueOrEmpty(this Uri source, string? elementName = null)
        {
        return GetElementValueOrEmptyPrivate(source, elementName);
    }

    public static string GetElementValueOrEmpty(this HttpResponseMessage source, string? elementName = null)
        {
        return GetElementValueOrEmptyPrivate(source, elementName);
    }

    public static string GetElementValueOrEmpty(this HttpContent source, string? elementName = null)
        {
        return GetElementValueOrEmptyPrivate(source, elementName);
    }

    public static string GetElementValueOrEmpty(this DirectoryInfo source, string? elementName = null)
        {
        return GetElementValueOrEmptyPrivate(source, elementName);
    }

    public static string GetElementValueOrEmpty(this JsonDocument source, string? elementName = null)
        {
        return GetElementValueOrEmptyPrivate(source, elementName);
    }

    public static string GetElementValueOrEmpty(this object source, string? elementName = null)
        {
        return GetElementValueOrEmptyPrivate(source, elementName);
    }

    private static string GetElementValueOrEmptyPrivate(object? __xmlSource, string? elementName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); var element = string.IsNullOrWhiteSpace(elementName) ? XmlExtensionRuntime.AllElements(source).FirstOrDefault() : XmlExtensionRuntime.FindElement(source, elementName); return element?.Value ?? string.Empty;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for GetElementValueOrEmpty was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetElementValueOrEmpty is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetElementValueOrEmpty.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetElementValueOrEmpty.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetElementValueOrEmpty.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetElementValueOrEmpty completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetElementValueOrEmpty.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetElementValueOrEmpty could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetElementValueOrEmpty could not complete the requested XML operation.", exception);
        }
    }
}