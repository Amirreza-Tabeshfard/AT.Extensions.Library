using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Get;

public static class GetElementValueAsStringExtensions
    {
    public static string? GetElementValueAsString(this XDocument source, string? elementName = null)
        {
        return GetElementValueAsStringPrivate(source, elementName);
    }

    public static string? GetElementValueAsString(this XElement source, string? elementName = null)
        {
        return GetElementValueAsStringPrivate(source, elementName);
    }

    public static string? GetElementValueAsString(this XNode source, string? elementName = null)
        {
        return GetElementValueAsStringPrivate(source, elementName);
    }

    public static string? GetElementValueAsString(this XContainer source, string? elementName = null)
        {
        return GetElementValueAsStringPrivate(source, elementName);
    }

    public static string? GetElementValueAsString(this XmlDocument source, string? elementName = null)
        {
        return GetElementValueAsStringPrivate(source, elementName);
    }

    public static string? GetElementValueAsString(this XmlElement source, string? elementName = null)
        {
        return GetElementValueAsStringPrivate(source, elementName);
    }

    public static string? GetElementValueAsString(this XmlNode source, string? elementName = null)
        {
        return GetElementValueAsStringPrivate(source, elementName);
    }

    public static string? GetElementValueAsString(this string source, string? elementName = null)
        {
        return GetElementValueAsStringPrivate(source, elementName);
    }

    public static string? GetElementValueAsString(this StringBuilder source, string? elementName = null)
        {
        return GetElementValueAsStringPrivate(source, elementName);
    }

    public static string? GetElementValueAsString(this char[] source, string? elementName = null)
        {
        return GetElementValueAsStringPrivate(source, elementName);
    }

    public static string? GetElementValueAsString(this byte[] source, string? elementName = null)
        {
        return GetElementValueAsStringPrivate(source, elementName);
    }

    public static string? GetElementValueAsString(this Stream source, string? elementName = null)
        {
        return GetElementValueAsStringPrivate(source, elementName);
    }

    public static string? GetElementValueAsString(this MemoryStream source, string? elementName = null)
        {
        return GetElementValueAsStringPrivate(source, elementName);
    }

    public static string? GetElementValueAsString(this TextReader source, string? elementName = null)
        {
        return GetElementValueAsStringPrivate(source, elementName);
    }

    public static string? GetElementValueAsString(this FileInfo source, string? elementName = null)
        {
        return GetElementValueAsStringPrivate(source, elementName);
    }

    public static string? GetElementValueAsString(this Uri source, string? elementName = null)
        {
        return GetElementValueAsStringPrivate(source, elementName);
    }

    public static string? GetElementValueAsString(this HttpResponseMessage source, string? elementName = null)
        {
        return GetElementValueAsStringPrivate(source, elementName);
    }

    public static string? GetElementValueAsString(this HttpContent source, string? elementName = null)
        {
        return GetElementValueAsStringPrivate(source, elementName);
    }

    public static string? GetElementValueAsString(this DirectoryInfo source, string? elementName = null)
        {
        return GetElementValueAsStringPrivate(source, elementName);
    }

    public static string? GetElementValueAsString(this JsonDocument source, string? elementName = null)
        {
        return GetElementValueAsStringPrivate(source, elementName);
    }

    public static string? GetElementValueAsString(this object source, string? elementName = null)
        {
        return GetElementValueAsStringPrivate(source, elementName);
    }

    private static string? GetElementValueAsStringPrivate(object? __xmlSource, string? elementName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); var element = string.IsNullOrWhiteSpace(elementName) ? XmlExtensionRuntime.AllElements(source).FirstOrDefault() : XmlExtensionRuntime.FindElement(source, elementName); return element?.Value;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for GetElementValueAsString was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetElementValueAsString is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetElementValueAsString.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetElementValueAsString.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetElementValueAsString.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetElementValueAsString completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetElementValueAsString.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetElementValueAsString could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetElementValueAsString could not complete the requested XML operation.", exception);
        }
    }
}