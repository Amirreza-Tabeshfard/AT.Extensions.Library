using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class FormatElementsExtensions
    {
    public static IEnumerable<XElement> FormatElements(this XDocument source)
        {
        return FormatElementsPrivate(source);
    }

    public static IEnumerable<XElement> FormatElements(this XElement source)
        {
        return FormatElementsPrivate(source);
    }

    public static IEnumerable<XElement> FormatElements(this XNode source)
        {
        return FormatElementsPrivate(source);
    }

    public static IEnumerable<XElement> FormatElements(this XContainer source)
        {
        return FormatElementsPrivate(source);
    }

    public static IEnumerable<XElement> FormatElements(this XmlDocument source)
        {
        return FormatElementsPrivate(source);
    }

    public static IEnumerable<XElement> FormatElements(this XmlElement source)
        {
        return FormatElementsPrivate(source);
    }

    public static IEnumerable<XElement> FormatElements(this XmlNode source)
        {
        return FormatElementsPrivate(source);
    }

    public static IEnumerable<XElement> FormatElements(this string source)
        {
        return FormatElementsPrivate(source);
    }

    public static IEnumerable<XElement> FormatElements(this StringBuilder source)
        {
        return FormatElementsPrivate(source);
    }

    public static IEnumerable<XElement> FormatElements(this char[] source)
        {
        return FormatElementsPrivate(source);
    }

    public static IEnumerable<XElement> FormatElements(this byte[] source)
        {
        return FormatElementsPrivate(source);
    }

    public static IEnumerable<XElement> FormatElements(this Stream source)
        {
        return FormatElementsPrivate(source);
    }

    public static IEnumerable<XElement> FormatElements(this MemoryStream source)
        {
        return FormatElementsPrivate(source);
    }

    public static IEnumerable<XElement> FormatElements(this TextReader source)
        {
        return FormatElementsPrivate(source);
    }

    public static IEnumerable<XElement> FormatElements(this FileInfo source)
        {
        return FormatElementsPrivate(source);
    }

    public static IEnumerable<XElement> FormatElements(this Uri source)
        {
        return FormatElementsPrivate(source);
    }

    public static IEnumerable<XElement> FormatElements(this HttpResponseMessage source)
        {
        return FormatElementsPrivate(source);
    }

    public static IEnumerable<XElement> FormatElements(this HttpContent source)
        {
        return FormatElementsPrivate(source);
    }

    public static IEnumerable<XElement> FormatElements(this DirectoryInfo source)
        {
        return FormatElementsPrivate(source);
    }

    public static IEnumerable<XElement> FormatElements(this JsonDocument source)
        {
        return FormatElementsPrivate(source);
    }

    public static IEnumerable<XElement> FormatElements(this object source)
        {
        return FormatElementsPrivate(source);
    }

    private static IEnumerable<XElement> FormatElementsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for FormatElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to FormatElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for FormatElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for FormatElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during FormatElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before FormatElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by FormatElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation FormatElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("FormatElements could not complete the requested XML operation.", exception);
        }
    }
}