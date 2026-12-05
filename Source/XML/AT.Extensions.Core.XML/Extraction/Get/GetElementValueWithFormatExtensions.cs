using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Get;

public static class GetElementValueWithFormatExtensions
    {
    public static string? GetElementValueWithFormat(this XDocument source, string format, string? elementName = null)
        {
        return GetElementValueWithFormatPrivate(source, format, elementName);
    }

    public static string? GetElementValueWithFormat(this XElement source, string format, string? elementName = null)
        {
        return GetElementValueWithFormatPrivate(source, format, elementName);
    }

    public static string? GetElementValueWithFormat(this XNode source, string format, string? elementName = null)
        {
        return GetElementValueWithFormatPrivate(source, format, elementName);
    }

    public static string? GetElementValueWithFormat(this XContainer source, string format, string? elementName = null)
        {
        return GetElementValueWithFormatPrivate(source, format, elementName);
    }

    public static string? GetElementValueWithFormat(this XmlDocument source, string format, string? elementName = null)
        {
        return GetElementValueWithFormatPrivate(source, format, elementName);
    }

    public static string? GetElementValueWithFormat(this XmlElement source, string format, string? elementName = null)
        {
        return GetElementValueWithFormatPrivate(source, format, elementName);
    }

    public static string? GetElementValueWithFormat(this XmlNode source, string format, string? elementName = null)
        {
        return GetElementValueWithFormatPrivate(source, format, elementName);
    }

    public static string? GetElementValueWithFormat(this string source, string format, string? elementName = null)
        {
        return GetElementValueWithFormatPrivate(source, format, elementName);
    }

    public static string? GetElementValueWithFormat(this StringBuilder source, string format, string? elementName = null)
        {
        return GetElementValueWithFormatPrivate(source, format, elementName);
    }

    public static string? GetElementValueWithFormat(this char[] source, string format, string? elementName = null)
        {
        return GetElementValueWithFormatPrivate(source, format, elementName);
    }

    public static string? GetElementValueWithFormat(this byte[] source, string format, string? elementName = null)
        {
        return GetElementValueWithFormatPrivate(source, format, elementName);
    }

    public static string? GetElementValueWithFormat(this Stream source, string format, string? elementName = null)
        {
        return GetElementValueWithFormatPrivate(source, format, elementName);
    }

    public static string? GetElementValueWithFormat(this MemoryStream source, string format, string? elementName = null)
        {
        return GetElementValueWithFormatPrivate(source, format, elementName);
    }

    public static string? GetElementValueWithFormat(this TextReader source, string format, string? elementName = null)
        {
        return GetElementValueWithFormatPrivate(source, format, elementName);
    }

    public static string? GetElementValueWithFormat(this FileInfo source, string format, string? elementName = null)
        {
        return GetElementValueWithFormatPrivate(source, format, elementName);
    }

    public static string? GetElementValueWithFormat(this Uri source, string format, string? elementName = null)
        {
        return GetElementValueWithFormatPrivate(source, format, elementName);
    }

    public static string? GetElementValueWithFormat(this HttpResponseMessage source, string format, string? elementName = null)
        {
        return GetElementValueWithFormatPrivate(source, format, elementName);
    }

    public static string? GetElementValueWithFormat(this HttpContent source, string format, string? elementName = null)
        {
        return GetElementValueWithFormatPrivate(source, format, elementName);
    }

    public static string? GetElementValueWithFormat(this DirectoryInfo source, string format, string? elementName = null)
        {
        return GetElementValueWithFormatPrivate(source, format, elementName);
    }

    public static string? GetElementValueWithFormat(this JsonDocument source, string format, string? elementName = null)
        {
        return GetElementValueWithFormatPrivate(source, format, elementName);
    }

    public static string? GetElementValueWithFormat(this object source, string format, string? elementName = null)
        {
        return GetElementValueWithFormatPrivate(source, format, elementName);
    }

    private static string? GetElementValueWithFormatPrivate(object? __xmlSource, string format, string? elementName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); ArgumentNullException.ThrowIfNull(format); var element = string.IsNullOrWhiteSpace(elementName) ? XmlExtensionRuntime.AllElements(source).FirstOrDefault() : XmlExtensionRuntime.FindElement(source, elementName); return element is null ? null : string.Format(CultureInfo.InvariantCulture, format, element.Value);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for GetElementValueWithFormat was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetElementValueWithFormat is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetElementValueWithFormat.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetElementValueWithFormat.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetElementValueWithFormat.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetElementValueWithFormat completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetElementValueWithFormat.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetElementValueWithFormat could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetElementValueWithFormat could not complete the requested XML operation.", exception);
        }
    }
}