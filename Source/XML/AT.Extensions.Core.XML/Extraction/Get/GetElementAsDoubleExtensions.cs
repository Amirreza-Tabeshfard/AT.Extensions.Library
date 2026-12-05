using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Get;

public static class GetElementAsDoubleExtensions
    {
    public static double? GetElementAsDouble(this XDocument source, string elementName)
        {
        return GetElementAsDoublePrivate(source, elementName);
    }

    public static double? GetElementAsDouble(this XElement source, string elementName)
        {
        return GetElementAsDoublePrivate(source, elementName);
    }

    public static double? GetElementAsDouble(this XNode source, string elementName)
        {
        return GetElementAsDoublePrivate(source, elementName);
    }

    public static double? GetElementAsDouble(this XContainer source, string elementName)
        {
        return GetElementAsDoublePrivate(source, elementName);
    }

    public static double? GetElementAsDouble(this XmlDocument source, string elementName)
        {
        return GetElementAsDoublePrivate(source, elementName);
    }

    public static double? GetElementAsDouble(this XmlElement source, string elementName)
        {
        return GetElementAsDoublePrivate(source, elementName);
    }

    public static double? GetElementAsDouble(this XmlNode source, string elementName)
        {
        return GetElementAsDoublePrivate(source, elementName);
    }

    public static double? GetElementAsDouble(this string source, string elementName)
        {
        return GetElementAsDoublePrivate(source, elementName);
    }

    public static double? GetElementAsDouble(this StringBuilder source, string elementName)
        {
        return GetElementAsDoublePrivate(source, elementName);
    }

    public static double? GetElementAsDouble(this char[] source, string elementName)
        {
        return GetElementAsDoublePrivate(source, elementName);
    }

    public static double? GetElementAsDouble(this byte[] source, string elementName)
        {
        return GetElementAsDoublePrivate(source, elementName);
    }

    public static double? GetElementAsDouble(this Stream source, string elementName)
        {
        return GetElementAsDoublePrivate(source, elementName);
    }

    public static double? GetElementAsDouble(this MemoryStream source, string elementName)
        {
        return GetElementAsDoublePrivate(source, elementName);
    }

    public static double? GetElementAsDouble(this TextReader source, string elementName)
        {
        return GetElementAsDoublePrivate(source, elementName);
    }

    public static double? GetElementAsDouble(this FileInfo source, string elementName)
        {
        return GetElementAsDoublePrivate(source, elementName);
    }

    public static double? GetElementAsDouble(this Uri source, string elementName)
        {
        return GetElementAsDoublePrivate(source, elementName);
    }

    public static double? GetElementAsDouble(this HttpResponseMessage source, string elementName)
        {
        return GetElementAsDoublePrivate(source, elementName);
    }

    public static double? GetElementAsDouble(this HttpContent source, string elementName)
        {
        return GetElementAsDoublePrivate(source, elementName);
    }

    public static double? GetElementAsDouble(this DirectoryInfo source, string elementName)
        {
        return GetElementAsDoublePrivate(source, elementName);
    }

    public static double? GetElementAsDouble(this JsonDocument source, string elementName)
        {
        return GetElementAsDoublePrivate(source, elementName);
    }

    public static double? GetElementAsDouble(this object source, string elementName)
        {
        return GetElementAsDoublePrivate(source, elementName);
    }

    private static double? GetElementAsDoublePrivate(object? __xmlSource, string elementName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); var element = XmlExtensionRuntime.FindElement(source, elementName); return element is not null && double.TryParse(element.Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var value) ? value : null;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for GetElementAsDouble was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetElementAsDouble is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetElementAsDouble.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetElementAsDouble.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetElementAsDouble.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetElementAsDouble completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetElementAsDouble.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetElementAsDouble could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetElementAsDouble could not complete the requested XML operation.", exception);
        }
    }
}