using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Get;

public static class GetLastChildElementValueExtensions
    {
    public static string? GetLastChildElementValue(this XDocument source, string? elementName = null)
        {
        return GetLastChildElementValuePrivate(source, elementName);
    }

    public static string? GetLastChildElementValue(this XElement source, string? elementName = null)
        {
        return GetLastChildElementValuePrivate(source, elementName);
    }

    public static string? GetLastChildElementValue(this XNode source, string? elementName = null)
        {
        return GetLastChildElementValuePrivate(source, elementName);
    }

    public static string? GetLastChildElementValue(this XContainer source, string? elementName = null)
        {
        return GetLastChildElementValuePrivate(source, elementName);
    }

    public static string? GetLastChildElementValue(this XmlDocument source, string? elementName = null)
        {
        return GetLastChildElementValuePrivate(source, elementName);
    }

    public static string? GetLastChildElementValue(this XmlElement source, string? elementName = null)
        {
        return GetLastChildElementValuePrivate(source, elementName);
    }

    public static string? GetLastChildElementValue(this XmlNode source, string? elementName = null)
        {
        return GetLastChildElementValuePrivate(source, elementName);
    }

    public static string? GetLastChildElementValue(this string source, string? elementName = null)
        {
        return GetLastChildElementValuePrivate(source, elementName);
    }

    public static string? GetLastChildElementValue(this StringBuilder source, string? elementName = null)
        {
        return GetLastChildElementValuePrivate(source, elementName);
    }

    public static string? GetLastChildElementValue(this char[] source, string? elementName = null)
        {
        return GetLastChildElementValuePrivate(source, elementName);
    }

    public static string? GetLastChildElementValue(this byte[] source, string? elementName = null)
        {
        return GetLastChildElementValuePrivate(source, elementName);
    }

    public static string? GetLastChildElementValue(this Stream source, string? elementName = null)
        {
        return GetLastChildElementValuePrivate(source, elementName);
    }

    public static string? GetLastChildElementValue(this MemoryStream source, string? elementName = null)
        {
        return GetLastChildElementValuePrivate(source, elementName);
    }

    public static string? GetLastChildElementValue(this TextReader source, string? elementName = null)
        {
        return GetLastChildElementValuePrivate(source, elementName);
    }

    public static string? GetLastChildElementValue(this FileInfo source, string? elementName = null)
        {
        return GetLastChildElementValuePrivate(source, elementName);
    }

    public static string? GetLastChildElementValue(this Uri source, string? elementName = null)
        {
        return GetLastChildElementValuePrivate(source, elementName);
    }

    public static string? GetLastChildElementValue(this HttpResponseMessage source, string? elementName = null)
        {
        return GetLastChildElementValuePrivate(source, elementName);
    }

    public static string? GetLastChildElementValue(this HttpContent source, string? elementName = null)
        {
        return GetLastChildElementValuePrivate(source, elementName);
    }

    public static string? GetLastChildElementValue(this DirectoryInfo source, string? elementName = null)
        {
        return GetLastChildElementValuePrivate(source, elementName);
    }

    public static string? GetLastChildElementValue(this JsonDocument source, string? elementName = null)
        {
        return GetLastChildElementValuePrivate(source, elementName);
    }

    public static string? GetLastChildElementValue(this object source, string? elementName = null)
        {
        return GetLastChildElementValuePrivate(source, elementName);
    }

    private static string? GetLastChildElementValuePrivate(object? __xmlSource, string? elementName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); var children = source.Elements(); return (string.IsNullOrWhiteSpace(elementName) ? children.LastOrDefault() : children.LastOrDefault(__LocalFunction0))?.Value;

            Boolean __LocalFunction0(XElement e)
                {
            return e.Name.LocalName == elementName;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for GetLastChildElementValue was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetLastChildElementValue is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetLastChildElementValue.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetLastChildElementValue.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetLastChildElementValue.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetLastChildElementValue completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetLastChildElementValue.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetLastChildElementValue could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetLastChildElementValue could not complete the requested XML operation.", exception);
        }
    }
}