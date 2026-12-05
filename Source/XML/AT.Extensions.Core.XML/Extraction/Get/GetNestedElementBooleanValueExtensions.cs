using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Get;

public static class GetNestedElementBooleanValueExtensions
    {
    public static bool? GetNestedElementBooleanValue(this XDocument source, string elementName)
        {
        return GetNestedElementBooleanValuePrivate(source, elementName);
    }

    public static bool? GetNestedElementBooleanValue(this XElement source, string elementName)
        {
        return GetNestedElementBooleanValuePrivate(source, elementName);
    }

    public static bool? GetNestedElementBooleanValue(this XNode source, string elementName)
        {
        return GetNestedElementBooleanValuePrivate(source, elementName);
    }

    public static bool? GetNestedElementBooleanValue(this XContainer source, string elementName)
        {
        return GetNestedElementBooleanValuePrivate(source, elementName);
    }

    public static bool? GetNestedElementBooleanValue(this XmlDocument source, string elementName)
        {
        return GetNestedElementBooleanValuePrivate(source, elementName);
    }

    public static bool? GetNestedElementBooleanValue(this XmlElement source, string elementName)
        {
        return GetNestedElementBooleanValuePrivate(source, elementName);
    }

    public static bool? GetNestedElementBooleanValue(this XmlNode source, string elementName)
        {
        return GetNestedElementBooleanValuePrivate(source, elementName);
    }

    public static bool? GetNestedElementBooleanValue(this string source, string elementName)
        {
        return GetNestedElementBooleanValuePrivate(source, elementName);
    }

    public static bool? GetNestedElementBooleanValue(this StringBuilder source, string elementName)
        {
        return GetNestedElementBooleanValuePrivate(source, elementName);
    }

    public static bool? GetNestedElementBooleanValue(this char[] source, string elementName)
        {
        return GetNestedElementBooleanValuePrivate(source, elementName);
    }

    public static bool? GetNestedElementBooleanValue(this byte[] source, string elementName)
        {
        return GetNestedElementBooleanValuePrivate(source, elementName);
    }

    public static bool? GetNestedElementBooleanValue(this Stream source, string elementName)
        {
        return GetNestedElementBooleanValuePrivate(source, elementName);
    }

    public static bool? GetNestedElementBooleanValue(this MemoryStream source, string elementName)
        {
        return GetNestedElementBooleanValuePrivate(source, elementName);
    }

    public static bool? GetNestedElementBooleanValue(this TextReader source, string elementName)
        {
        return GetNestedElementBooleanValuePrivate(source, elementName);
    }

    public static bool? GetNestedElementBooleanValue(this FileInfo source, string elementName)
        {
        return GetNestedElementBooleanValuePrivate(source, elementName);
    }

    public static bool? GetNestedElementBooleanValue(this Uri source, string elementName)
        {
        return GetNestedElementBooleanValuePrivate(source, elementName);
    }

    public static bool? GetNestedElementBooleanValue(this HttpResponseMessage source, string elementName)
        {
        return GetNestedElementBooleanValuePrivate(source, elementName);
    }

    public static bool? GetNestedElementBooleanValue(this HttpContent source, string elementName)
        {
        return GetNestedElementBooleanValuePrivate(source, elementName);
    }

    public static bool? GetNestedElementBooleanValue(this DirectoryInfo source, string elementName)
        {
        return GetNestedElementBooleanValuePrivate(source, elementName);
    }

    public static bool? GetNestedElementBooleanValue(this JsonDocument source, string elementName)
        {
        return GetNestedElementBooleanValuePrivate(source, elementName);
    }

    public static bool? GetNestedElementBooleanValue(this object source, string elementName)
        {
        return GetNestedElementBooleanValuePrivate(source, elementName);
    }

    private static bool? GetNestedElementBooleanValuePrivate(object? __xmlSource, string elementName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); var element = XmlExtensionRuntime.FindElement(source, elementName); return element is not null && bool.TryParse(element.Value, out var value) ? value : null;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for GetNestedElementBooleanValue was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetNestedElementBooleanValue is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetNestedElementBooleanValue.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetNestedElementBooleanValue.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetNestedElementBooleanValue.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetNestedElementBooleanValue completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetNestedElementBooleanValue.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetNestedElementBooleanValue could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetNestedElementBooleanValue could not complete the requested XML operation.", exception);
        }
    }
}