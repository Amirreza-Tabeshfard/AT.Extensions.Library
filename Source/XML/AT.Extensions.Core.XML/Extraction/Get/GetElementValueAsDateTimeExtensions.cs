using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Get;

public static class GetElementValueAsDateTimeExtensions
    {
    public static DateTime? GetElementValueAsDateTime(this XDocument source, string? elementName = null)
        {
        return GetElementValueAsDateTimePrivate(source, elementName);
    }

    public static DateTime? GetElementValueAsDateTime(this XElement source, string? elementName = null)
        {
        return GetElementValueAsDateTimePrivate(source, elementName);
    }

    public static DateTime? GetElementValueAsDateTime(this XNode source, string? elementName = null)
        {
        return GetElementValueAsDateTimePrivate(source, elementName);
    }

    public static DateTime? GetElementValueAsDateTime(this XContainer source, string? elementName = null)
        {
        return GetElementValueAsDateTimePrivate(source, elementName);
    }

    public static DateTime? GetElementValueAsDateTime(this XmlDocument source, string? elementName = null)
        {
        return GetElementValueAsDateTimePrivate(source, elementName);
    }

    public static DateTime? GetElementValueAsDateTime(this XmlElement source, string? elementName = null)
        {
        return GetElementValueAsDateTimePrivate(source, elementName);
    }

    public static DateTime? GetElementValueAsDateTime(this XmlNode source, string? elementName = null)
        {
        return GetElementValueAsDateTimePrivate(source, elementName);
    }

    public static DateTime? GetElementValueAsDateTime(this string source, string? elementName = null)
        {
        return GetElementValueAsDateTimePrivate(source, elementName);
    }

    public static DateTime? GetElementValueAsDateTime(this StringBuilder source, string? elementName = null)
        {
        return GetElementValueAsDateTimePrivate(source, elementName);
    }

    public static DateTime? GetElementValueAsDateTime(this char[] source, string? elementName = null)
        {
        return GetElementValueAsDateTimePrivate(source, elementName);
    }

    public static DateTime? GetElementValueAsDateTime(this byte[] source, string? elementName = null)
        {
        return GetElementValueAsDateTimePrivate(source, elementName);
    }

    public static DateTime? GetElementValueAsDateTime(this Stream source, string? elementName = null)
        {
        return GetElementValueAsDateTimePrivate(source, elementName);
    }

    public static DateTime? GetElementValueAsDateTime(this MemoryStream source, string? elementName = null)
        {
        return GetElementValueAsDateTimePrivate(source, elementName);
    }

    public static DateTime? GetElementValueAsDateTime(this TextReader source, string? elementName = null)
        {
        return GetElementValueAsDateTimePrivate(source, elementName);
    }

    public static DateTime? GetElementValueAsDateTime(this FileInfo source, string? elementName = null)
        {
        return GetElementValueAsDateTimePrivate(source, elementName);
    }

    public static DateTime? GetElementValueAsDateTime(this Uri source, string? elementName = null)
        {
        return GetElementValueAsDateTimePrivate(source, elementName);
    }

    public static DateTime? GetElementValueAsDateTime(this HttpResponseMessage source, string? elementName = null)
        {
        return GetElementValueAsDateTimePrivate(source, elementName);
    }

    public static DateTime? GetElementValueAsDateTime(this HttpContent source, string? elementName = null)
        {
        return GetElementValueAsDateTimePrivate(source, elementName);
    }

    public static DateTime? GetElementValueAsDateTime(this DirectoryInfo source, string? elementName = null)
        {
        return GetElementValueAsDateTimePrivate(source, elementName);
    }

    public static DateTime? GetElementValueAsDateTime(this JsonDocument source, string? elementName = null)
        {
        return GetElementValueAsDateTimePrivate(source, elementName);
    }

    public static DateTime? GetElementValueAsDateTime(this object source, string? elementName = null)
        {
        return GetElementValueAsDateTimePrivate(source, elementName);
    }

    private static DateTime? GetElementValueAsDateTimePrivate(object? __xmlSource, string? elementName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); var element = string.IsNullOrWhiteSpace(elementName) ? XmlExtensionRuntime.AllElements(source).FirstOrDefault() : XmlExtensionRuntime.FindElement(source, elementName); return element is not null && DateTime.TryParse(element.Value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var value) ? value : null;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for GetElementValueAsDateTime was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetElementValueAsDateTime is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetElementValueAsDateTime.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetElementValueAsDateTime.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetElementValueAsDateTime.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetElementValueAsDateTime completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetElementValueAsDateTime.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetElementValueAsDateTime could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetElementValueAsDateTime could not complete the requested XML operation.", exception);
        }
    }
}