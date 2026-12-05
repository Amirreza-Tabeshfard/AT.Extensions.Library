using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class AggregateElementsExtensions
    {
    public static IEnumerable<XElement> AggregateElements(this XDocument source)
        {
        return AggregateElementsPrivate(source);
    }

    public static IEnumerable<XElement> AggregateElements(this XElement source)
        {
        return AggregateElementsPrivate(source);
    }

    public static IEnumerable<XElement> AggregateElements(this XNode source)
        {
        return AggregateElementsPrivate(source);
    }

    public static IEnumerable<XElement> AggregateElements(this XContainer source)
        {
        return AggregateElementsPrivate(source);
    }

    public static IEnumerable<XElement> AggregateElements(this XmlDocument source)
        {
        return AggregateElementsPrivate(source);
    }

    public static IEnumerable<XElement> AggregateElements(this XmlElement source)
        {
        return AggregateElementsPrivate(source);
    }

    public static IEnumerable<XElement> AggregateElements(this XmlNode source)
        {
        return AggregateElementsPrivate(source);
    }

    public static IEnumerable<XElement> AggregateElements(this string source)
        {
        return AggregateElementsPrivate(source);
    }

    public static IEnumerable<XElement> AggregateElements(this StringBuilder source)
        {
        return AggregateElementsPrivate(source);
    }

    public static IEnumerable<XElement> AggregateElements(this char[] source)
        {
        return AggregateElementsPrivate(source);
    }

    public static IEnumerable<XElement> AggregateElements(this byte[] source)
        {
        return AggregateElementsPrivate(source);
    }

    public static IEnumerable<XElement> AggregateElements(this Stream source)
        {
        return AggregateElementsPrivate(source);
    }

    public static IEnumerable<XElement> AggregateElements(this MemoryStream source)
        {
        return AggregateElementsPrivate(source);
    }

    public static IEnumerable<XElement> AggregateElements(this TextReader source)
        {
        return AggregateElementsPrivate(source);
    }

    public static IEnumerable<XElement> AggregateElements(this FileInfo source)
        {
        return AggregateElementsPrivate(source);
    }

    public static IEnumerable<XElement> AggregateElements(this Uri source)
        {
        return AggregateElementsPrivate(source);
    }

    public static IEnumerable<XElement> AggregateElements(this HttpResponseMessage source)
        {
        return AggregateElementsPrivate(source);
    }

    public static IEnumerable<XElement> AggregateElements(this HttpContent source)
        {
        return AggregateElementsPrivate(source);
    }

    public static IEnumerable<XElement> AggregateElements(this DirectoryInfo source)
        {
        return AggregateElementsPrivate(source);
    }

    public static IEnumerable<XElement> AggregateElements(this JsonDocument source)
        {
        return AggregateElementsPrivate(source);
    }

    public static IEnumerable<XElement> AggregateElements(this object source)
        {
        return AggregateElementsPrivate(source);
    }

    private static IEnumerable<XElement> AggregateElementsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for AggregateElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AggregateElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AggregateElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AggregateElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AggregateElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AggregateElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AggregateElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AggregateElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AggregateElements could not complete the requested XML operation.", exception);
        }
    }
}