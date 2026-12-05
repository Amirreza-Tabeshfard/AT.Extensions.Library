using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ContainsElementsExtensions
    {
    public static IEnumerable<XElement> ContainsElements(this XDocument source)
        {
        return ContainsElementsPrivate(source);
    }

    public static IEnumerable<XElement> ContainsElements(this XElement source)
        {
        return ContainsElementsPrivate(source);
    }

    public static IEnumerable<XElement> ContainsElements(this XNode source)
        {
        return ContainsElementsPrivate(source);
    }

    public static IEnumerable<XElement> ContainsElements(this XContainer source)
        {
        return ContainsElementsPrivate(source);
    }

    public static IEnumerable<XElement> ContainsElements(this XmlDocument source)
        {
        return ContainsElementsPrivate(source);
    }

    public static IEnumerable<XElement> ContainsElements(this XmlElement source)
        {
        return ContainsElementsPrivate(source);
    }

    public static IEnumerable<XElement> ContainsElements(this XmlNode source)
        {
        return ContainsElementsPrivate(source);
    }

    public static IEnumerable<XElement> ContainsElements(this string source)
        {
        return ContainsElementsPrivate(source);
    }

    public static IEnumerable<XElement> ContainsElements(this StringBuilder source)
        {
        return ContainsElementsPrivate(source);
    }

    public static IEnumerable<XElement> ContainsElements(this char[] source)
        {
        return ContainsElementsPrivate(source);
    }

    public static IEnumerable<XElement> ContainsElements(this byte[] source)
        {
        return ContainsElementsPrivate(source);
    }

    public static IEnumerable<XElement> ContainsElements(this Stream source)
        {
        return ContainsElementsPrivate(source);
    }

    public static IEnumerable<XElement> ContainsElements(this MemoryStream source)
        {
        return ContainsElementsPrivate(source);
    }

    public static IEnumerable<XElement> ContainsElements(this TextReader source)
        {
        return ContainsElementsPrivate(source);
    }

    public static IEnumerable<XElement> ContainsElements(this FileInfo source)
        {
        return ContainsElementsPrivate(source);
    }

    public static IEnumerable<XElement> ContainsElements(this Uri source)
        {
        return ContainsElementsPrivate(source);
    }

    public static IEnumerable<XElement> ContainsElements(this HttpResponseMessage source)
        {
        return ContainsElementsPrivate(source);
    }

    public static IEnumerable<XElement> ContainsElements(this HttpContent source)
        {
        return ContainsElementsPrivate(source);
    }

    public static IEnumerable<XElement> ContainsElements(this DirectoryInfo source)
        {
        return ContainsElementsPrivate(source);
    }

    public static IEnumerable<XElement> ContainsElements(this JsonDocument source)
        {
        return ContainsElementsPrivate(source);
    }

    public static IEnumerable<XElement> ContainsElements(this object source)
        {
        return ContainsElementsPrivate(source);
    }

    private static IEnumerable<XElement> ContainsElementsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ContainsElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ContainsElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ContainsElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ContainsElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ContainsElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ContainsElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ContainsElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ContainsElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ContainsElements could not complete the requested XML operation.", exception);
        }
    }
}