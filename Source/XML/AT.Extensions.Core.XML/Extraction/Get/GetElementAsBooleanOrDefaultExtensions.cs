using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Get;

public static class GetElementAsBooleanOrDefaultExtensions
    {
    public static bool GetElementAsBooleanOrDefault(this XDocument source, string elementName, bool defaultValue = false)
        {
        return GetElementAsBooleanOrDefaultPrivate(source, elementName, defaultValue);
    }

    public static bool GetElementAsBooleanOrDefault(this XElement source, string elementName, bool defaultValue = false)
        {
        return GetElementAsBooleanOrDefaultPrivate(source, elementName, defaultValue);
    }

    public static bool GetElementAsBooleanOrDefault(this XNode source, string elementName, bool defaultValue = false)
        {
        return GetElementAsBooleanOrDefaultPrivate(source, elementName, defaultValue);
    }

    public static bool GetElementAsBooleanOrDefault(this XContainer source, string elementName, bool defaultValue = false)
        {
        return GetElementAsBooleanOrDefaultPrivate(source, elementName, defaultValue);
    }

    public static bool GetElementAsBooleanOrDefault(this XmlDocument source, string elementName, bool defaultValue = false)
        {
        return GetElementAsBooleanOrDefaultPrivate(source, elementName, defaultValue);
    }

    public static bool GetElementAsBooleanOrDefault(this XmlElement source, string elementName, bool defaultValue = false)
        {
        return GetElementAsBooleanOrDefaultPrivate(source, elementName, defaultValue);
    }

    public static bool GetElementAsBooleanOrDefault(this XmlNode source, string elementName, bool defaultValue = false)
        {
        return GetElementAsBooleanOrDefaultPrivate(source, elementName, defaultValue);
    }

    public static bool GetElementAsBooleanOrDefault(this string source, string elementName, bool defaultValue = false)
        {
        return GetElementAsBooleanOrDefaultPrivate(source, elementName, defaultValue);
    }

    public static bool GetElementAsBooleanOrDefault(this StringBuilder source, string elementName, bool defaultValue = false)
        {
        return GetElementAsBooleanOrDefaultPrivate(source, elementName, defaultValue);
    }

    public static bool GetElementAsBooleanOrDefault(this char[] source, string elementName, bool defaultValue = false)
        {
        return GetElementAsBooleanOrDefaultPrivate(source, elementName, defaultValue);
    }

    public static bool GetElementAsBooleanOrDefault(this byte[] source, string elementName, bool defaultValue = false)
        {
        return GetElementAsBooleanOrDefaultPrivate(source, elementName, defaultValue);
    }

    public static bool GetElementAsBooleanOrDefault(this Stream source, string elementName, bool defaultValue = false)
        {
        return GetElementAsBooleanOrDefaultPrivate(source, elementName, defaultValue);
    }

    public static bool GetElementAsBooleanOrDefault(this MemoryStream source, string elementName, bool defaultValue = false)
        {
        return GetElementAsBooleanOrDefaultPrivate(source, elementName, defaultValue);
    }

    public static bool GetElementAsBooleanOrDefault(this TextReader source, string elementName, bool defaultValue = false)
        {
        return GetElementAsBooleanOrDefaultPrivate(source, elementName, defaultValue);
    }

    public static bool GetElementAsBooleanOrDefault(this FileInfo source, string elementName, bool defaultValue = false)
        {
        return GetElementAsBooleanOrDefaultPrivate(source, elementName, defaultValue);
    }

    public static bool GetElementAsBooleanOrDefault(this Uri source, string elementName, bool defaultValue = false)
        {
        return GetElementAsBooleanOrDefaultPrivate(source, elementName, defaultValue);
    }

    public static bool GetElementAsBooleanOrDefault(this HttpResponseMessage source, string elementName, bool defaultValue = false)
        {
        return GetElementAsBooleanOrDefaultPrivate(source, elementName, defaultValue);
    }

    public static bool GetElementAsBooleanOrDefault(this HttpContent source, string elementName, bool defaultValue = false)
        {
        return GetElementAsBooleanOrDefaultPrivate(source, elementName, defaultValue);
    }

    public static bool GetElementAsBooleanOrDefault(this DirectoryInfo source, string elementName, bool defaultValue = false)
        {
        return GetElementAsBooleanOrDefaultPrivate(source, elementName, defaultValue);
    }

    public static bool GetElementAsBooleanOrDefault(this JsonDocument source, string elementName, bool defaultValue = false)
        {
        return GetElementAsBooleanOrDefaultPrivate(source, elementName, defaultValue);
    }

    public static bool GetElementAsBooleanOrDefault(this object source, string elementName, bool defaultValue = false)
        {
        return GetElementAsBooleanOrDefaultPrivate(source, elementName, defaultValue);
    }

    private static bool GetElementAsBooleanOrDefaultPrivate(object? __xmlSource, string elementName, bool defaultValue)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); var element = XmlExtensionRuntime.FindElement(source, elementName); return element is not null && bool.TryParse(element.Value, out var value) ? value : defaultValue;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for GetElementAsBooleanOrDefault was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetElementAsBooleanOrDefault is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetElementAsBooleanOrDefault.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetElementAsBooleanOrDefault.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetElementAsBooleanOrDefault.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetElementAsBooleanOrDefault completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetElementAsBooleanOrDefault.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetElementAsBooleanOrDefault could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetElementAsBooleanOrDefault could not complete the requested XML operation.", exception);
        }
    }
}