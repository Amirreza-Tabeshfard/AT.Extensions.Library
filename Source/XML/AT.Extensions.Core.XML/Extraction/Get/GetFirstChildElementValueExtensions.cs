using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Get;

public static class GetFirstChildElementValueExtensions
    {
    public static string? GetFirstChildElementValue(this XDocument source, string? elementName = null)
        {
        return GetFirstChildElementValuePrivate(source, elementName);
    }

    public static string? GetFirstChildElementValue(this XElement source, string? elementName = null)
        {
        return GetFirstChildElementValuePrivate(source, elementName);
    }

    public static string? GetFirstChildElementValue(this XNode source, string? elementName = null)
        {
        return GetFirstChildElementValuePrivate(source, elementName);
    }

    public static string? GetFirstChildElementValue(this XContainer source, string? elementName = null)
        {
        return GetFirstChildElementValuePrivate(source, elementName);
    }

    public static string? GetFirstChildElementValue(this XmlDocument source, string? elementName = null)
        {
        return GetFirstChildElementValuePrivate(source, elementName);
    }

    public static string? GetFirstChildElementValue(this XmlElement source, string? elementName = null)
        {
        return GetFirstChildElementValuePrivate(source, elementName);
    }

    public static string? GetFirstChildElementValue(this XmlNode source, string? elementName = null)
        {
        return GetFirstChildElementValuePrivate(source, elementName);
    }

    public static string? GetFirstChildElementValue(this string source, string? elementName = null)
        {
        return GetFirstChildElementValuePrivate(source, elementName);
    }

    public static string? GetFirstChildElementValue(this StringBuilder source, string? elementName = null)
        {
        return GetFirstChildElementValuePrivate(source, elementName);
    }

    public static string? GetFirstChildElementValue(this char[] source, string? elementName = null)
        {
        return GetFirstChildElementValuePrivate(source, elementName);
    }

    public static string? GetFirstChildElementValue(this byte[] source, string? elementName = null)
        {
        return GetFirstChildElementValuePrivate(source, elementName);
    }

    public static string? GetFirstChildElementValue(this Stream source, string? elementName = null)
        {
        return GetFirstChildElementValuePrivate(source, elementName);
    }

    public static string? GetFirstChildElementValue(this MemoryStream source, string? elementName = null)
        {
        return GetFirstChildElementValuePrivate(source, elementName);
    }

    public static string? GetFirstChildElementValue(this TextReader source, string? elementName = null)
        {
        return GetFirstChildElementValuePrivate(source, elementName);
    }

    public static string? GetFirstChildElementValue(this FileInfo source, string? elementName = null)
        {
        return GetFirstChildElementValuePrivate(source, elementName);
    }

    public static string? GetFirstChildElementValue(this Uri source, string? elementName = null)
        {
        return GetFirstChildElementValuePrivate(source, elementName);
    }

    public static string? GetFirstChildElementValue(this HttpResponseMessage source, string? elementName = null)
        {
        return GetFirstChildElementValuePrivate(source, elementName);
    }

    public static string? GetFirstChildElementValue(this HttpContent source, string? elementName = null)
        {
        return GetFirstChildElementValuePrivate(source, elementName);
    }

    public static string? GetFirstChildElementValue(this DirectoryInfo source, string? elementName = null)
        {
        return GetFirstChildElementValuePrivate(source, elementName);
    }

    public static string? GetFirstChildElementValue(this JsonDocument source, string? elementName = null)
        {
        return GetFirstChildElementValuePrivate(source, elementName);
    }

    public static string? GetFirstChildElementValue(this object source, string? elementName = null)
        {
        return GetFirstChildElementValuePrivate(source, elementName);
    }

    private static string? GetFirstChildElementValuePrivate(object? __xmlSource, string? elementName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); var children = source.Elements(); return (string.IsNullOrWhiteSpace(elementName) ? children.FirstOrDefault() : children.FirstOrDefault(__LocalFunction0))?.Value;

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
            throw new InvalidOperationException("A required argument for GetFirstChildElementValue was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetFirstChildElementValue is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetFirstChildElementValue.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetFirstChildElementValue.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetFirstChildElementValue.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetFirstChildElementValue completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetFirstChildElementValue.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetFirstChildElementValue could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetFirstChildElementValue could not complete the requested XML operation.", exception);
        }
    }
}