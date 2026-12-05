using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class CombineElementsExtensions
    {
    public static IEnumerable<XElement> CombineElements(this XDocument source)
        {
        return CombineElementsPrivate(source);
    }

    public static IEnumerable<XElement> CombineElements(this XElement source)
        {
        return CombineElementsPrivate(source);
    }

    public static IEnumerable<XElement> CombineElements(this XNode source)
        {
        return CombineElementsPrivate(source);
    }

    public static IEnumerable<XElement> CombineElements(this XContainer source)
        {
        return CombineElementsPrivate(source);
    }

    public static IEnumerable<XElement> CombineElements(this XmlDocument source)
        {
        return CombineElementsPrivate(source);
    }

    public static IEnumerable<XElement> CombineElements(this XmlElement source)
        {
        return CombineElementsPrivate(source);
    }

    public static IEnumerable<XElement> CombineElements(this XmlNode source)
        {
        return CombineElementsPrivate(source);
    }

    public static IEnumerable<XElement> CombineElements(this string source)
        {
        return CombineElementsPrivate(source);
    }

    public static IEnumerable<XElement> CombineElements(this StringBuilder source)
        {
        return CombineElementsPrivate(source);
    }

    public static IEnumerable<XElement> CombineElements(this char[] source)
        {
        return CombineElementsPrivate(source);
    }

    public static IEnumerable<XElement> CombineElements(this byte[] source)
        {
        return CombineElementsPrivate(source);
    }

    public static IEnumerable<XElement> CombineElements(this Stream source)
        {
        return CombineElementsPrivate(source);
    }

    public static IEnumerable<XElement> CombineElements(this MemoryStream source)
        {
        return CombineElementsPrivate(source);
    }

    public static IEnumerable<XElement> CombineElements(this TextReader source)
        {
        return CombineElementsPrivate(source);
    }

    public static IEnumerable<XElement> CombineElements(this FileInfo source)
        {
        return CombineElementsPrivate(source);
    }

    public static IEnumerable<XElement> CombineElements(this Uri source)
        {
        return CombineElementsPrivate(source);
    }

    public static IEnumerable<XElement> CombineElements(this HttpResponseMessage source)
        {
        return CombineElementsPrivate(source);
    }

    public static IEnumerable<XElement> CombineElements(this HttpContent source)
        {
        return CombineElementsPrivate(source);
    }

    public static IEnumerable<XElement> CombineElements(this DirectoryInfo source)
        {
        return CombineElementsPrivate(source);
    }

    public static IEnumerable<XElement> CombineElements(this JsonDocument source)
        {
        return CombineElementsPrivate(source);
    }

    public static IEnumerable<XElement> CombineElements(this object source)
        {
        return CombineElementsPrivate(source);
    }

    private static IEnumerable<XElement> CombineElementsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for CombineElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to CombineElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for CombineElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for CombineElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during CombineElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before CombineElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by CombineElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation CombineElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("CombineElements could not complete the requested XML operation.", exception);
        }
    }
}