using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ConfigureElementsExtensions
    {
    public static IEnumerable<XElement> ConfigureElements(this XDocument source)
        {
        return ConfigureElementsPrivate(source);
    }

    public static IEnumerable<XElement> ConfigureElements(this XElement source)
        {
        return ConfigureElementsPrivate(source);
    }

    public static IEnumerable<XElement> ConfigureElements(this XNode source)
        {
        return ConfigureElementsPrivate(source);
    }

    public static IEnumerable<XElement> ConfigureElements(this XContainer source)
        {
        return ConfigureElementsPrivate(source);
    }

    public static IEnumerable<XElement> ConfigureElements(this XmlDocument source)
        {
        return ConfigureElementsPrivate(source);
    }

    public static IEnumerable<XElement> ConfigureElements(this XmlElement source)
        {
        return ConfigureElementsPrivate(source);
    }

    public static IEnumerable<XElement> ConfigureElements(this XmlNode source)
        {
        return ConfigureElementsPrivate(source);
    }

    public static IEnumerable<XElement> ConfigureElements(this string source)
        {
        return ConfigureElementsPrivate(source);
    }

    public static IEnumerable<XElement> ConfigureElements(this StringBuilder source)
        {
        return ConfigureElementsPrivate(source);
    }

    public static IEnumerable<XElement> ConfigureElements(this char[] source)
        {
        return ConfigureElementsPrivate(source);
    }

    public static IEnumerable<XElement> ConfigureElements(this byte[] source)
        {
        return ConfigureElementsPrivate(source);
    }

    public static IEnumerable<XElement> ConfigureElements(this Stream source)
        {
        return ConfigureElementsPrivate(source);
    }

    public static IEnumerable<XElement> ConfigureElements(this MemoryStream source)
        {
        return ConfigureElementsPrivate(source);
    }

    public static IEnumerable<XElement> ConfigureElements(this TextReader source)
        {
        return ConfigureElementsPrivate(source);
    }

    public static IEnumerable<XElement> ConfigureElements(this FileInfo source)
        {
        return ConfigureElementsPrivate(source);
    }

    public static IEnumerable<XElement> ConfigureElements(this Uri source)
        {
        return ConfigureElementsPrivate(source);
    }

    public static IEnumerable<XElement> ConfigureElements(this HttpResponseMessage source)
        {
        return ConfigureElementsPrivate(source);
    }

    public static IEnumerable<XElement> ConfigureElements(this HttpContent source)
        {
        return ConfigureElementsPrivate(source);
    }

    public static IEnumerable<XElement> ConfigureElements(this DirectoryInfo source)
        {
        return ConfigureElementsPrivate(source);
    }

    public static IEnumerable<XElement> ConfigureElements(this JsonDocument source)
        {
        return ConfigureElementsPrivate(source);
    }

    public static IEnumerable<XElement> ConfigureElements(this object source)
        {
        return ConfigureElementsPrivate(source);
    }

    private static IEnumerable<XElement> ConfigureElementsPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ConfigureElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConfigureElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConfigureElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConfigureElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConfigureElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConfigureElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConfigureElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConfigureElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConfigureElements could not complete the requested XML operation.", exception);
        }
    }
}