using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Get;

public static class GetElementValueAsBooleanExtensions
    {
    public static bool? GetElementValueAsBoolean(this XDocument source, string? elementName = null)
        {
        return GetElementValueAsBooleanPrivate(source, elementName);
    }

    public static bool? GetElementValueAsBoolean(this XElement source, string? elementName = null)
        {
        return GetElementValueAsBooleanPrivate(source, elementName);
    }

    public static bool? GetElementValueAsBoolean(this XNode source, string? elementName = null)
        {
        return GetElementValueAsBooleanPrivate(source, elementName);
    }

    public static bool? GetElementValueAsBoolean(this XContainer source, string? elementName = null)
        {
        return GetElementValueAsBooleanPrivate(source, elementName);
    }

    public static bool? GetElementValueAsBoolean(this XmlDocument source, string? elementName = null)
        {
        return GetElementValueAsBooleanPrivate(source, elementName);
    }

    public static bool? GetElementValueAsBoolean(this XmlElement source, string? elementName = null)
        {
        return GetElementValueAsBooleanPrivate(source, elementName);
    }

    public static bool? GetElementValueAsBoolean(this XmlNode source, string? elementName = null)
        {
        return GetElementValueAsBooleanPrivate(source, elementName);
    }

    public static bool? GetElementValueAsBoolean(this string source, string? elementName = null)
        {
        return GetElementValueAsBooleanPrivate(source, elementName);
    }

    public static bool? GetElementValueAsBoolean(this StringBuilder source, string? elementName = null)
        {
        return GetElementValueAsBooleanPrivate(source, elementName);
    }

    public static bool? GetElementValueAsBoolean(this char[] source, string? elementName = null)
        {
        return GetElementValueAsBooleanPrivate(source, elementName);
    }

    public static bool? GetElementValueAsBoolean(this byte[] source, string? elementName = null)
        {
        return GetElementValueAsBooleanPrivate(source, elementName);
    }

    public static bool? GetElementValueAsBoolean(this Stream source, string? elementName = null)
        {
        return GetElementValueAsBooleanPrivate(source, elementName);
    }

    public static bool? GetElementValueAsBoolean(this MemoryStream source, string? elementName = null)
        {
        return GetElementValueAsBooleanPrivate(source, elementName);
    }

    public static bool? GetElementValueAsBoolean(this TextReader source, string? elementName = null)
        {
        return GetElementValueAsBooleanPrivate(source, elementName);
    }

    public static bool? GetElementValueAsBoolean(this FileInfo source, string? elementName = null)
        {
        return GetElementValueAsBooleanPrivate(source, elementName);
    }

    public static bool? GetElementValueAsBoolean(this Uri source, string? elementName = null)
        {
        return GetElementValueAsBooleanPrivate(source, elementName);
    }

    public static bool? GetElementValueAsBoolean(this HttpResponseMessage source, string? elementName = null)
        {
        return GetElementValueAsBooleanPrivate(source, elementName);
    }

    public static bool? GetElementValueAsBoolean(this HttpContent source, string? elementName = null)
        {
        return GetElementValueAsBooleanPrivate(source, elementName);
    }

    public static bool? GetElementValueAsBoolean(this DirectoryInfo source, string? elementName = null)
        {
        return GetElementValueAsBooleanPrivate(source, elementName);
    }

    public static bool? GetElementValueAsBoolean(this JsonDocument source, string? elementName = null)
        {
        return GetElementValueAsBooleanPrivate(source, elementName);
    }

    public static bool? GetElementValueAsBoolean(this object source, string? elementName = null)
        {
        return GetElementValueAsBooleanPrivate(source, elementName);
    }

    private static bool? GetElementValueAsBooleanPrivate(object? __xmlSource, string? elementName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); var element = string.IsNullOrWhiteSpace(elementName) ? XmlExtensionRuntime.AllElements(source).FirstOrDefault() : XmlExtensionRuntime.FindElement(source, elementName); return element is not null && bool.TryParse(element.Value, out var value) ? value : null;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for GetElementValueAsBoolean was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetElementValueAsBoolean is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetElementValueAsBoolean.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetElementValueAsBoolean.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetElementValueAsBoolean.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetElementValueAsBoolean completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetElementValueAsBoolean.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetElementValueAsBoolean could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetElementValueAsBoolean could not complete the requested XML operation.", exception);
        }
    }
}