using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class PartitionElementsExtensions
    {
    public static IEnumerable<XElement> PartitionElements(this XDocument source)
        {
        return PartitionElementsPrivate(source);
    }

    public static IEnumerable<XElement> PartitionElements(this XElement source)
        {
        return PartitionElementsPrivate(source);
    }

    public static IEnumerable<XElement> PartitionElements(this XNode source)
        {
        return PartitionElementsPrivate(source);
    }

    public static IEnumerable<XElement> PartitionElements(this XContainer source)
        {
        return PartitionElementsPrivate(source);
    }

    public static IEnumerable<XElement> PartitionElements(this XmlDocument source)
        {
        return PartitionElementsPrivate(source);
    }

    public static IEnumerable<XElement> PartitionElements(this XmlElement source)
        {
        return PartitionElementsPrivate(source);
    }

    public static IEnumerable<XElement> PartitionElements(this XmlNode source)
        {
        return PartitionElementsPrivate(source);
    }

    public static IEnumerable<XElement> PartitionElements(this string source)
        {
        return PartitionElementsPrivate(source);
    }

    public static IEnumerable<XElement> PartitionElements(this StringBuilder source)
        {
        return PartitionElementsPrivate(source);
    }

    public static IEnumerable<XElement> PartitionElements(this char[] source)
        {
        return PartitionElementsPrivate(source);
    }

    public static IEnumerable<XElement> PartitionElements(this byte[] source)
        {
        return PartitionElementsPrivate(source);
    }

    public static IEnumerable<XElement> PartitionElements(this Stream source)
        {
        return PartitionElementsPrivate(source);
    }

    public static IEnumerable<XElement> PartitionElements(this MemoryStream source)
        {
        return PartitionElementsPrivate(source);
    }

    public static IEnumerable<XElement> PartitionElements(this TextReader source)
        {
        return PartitionElementsPrivate(source);
    }

    public static IEnumerable<XElement> PartitionElements(this FileInfo source)
        {
        return PartitionElementsPrivate(source);
    }

    public static IEnumerable<XElement> PartitionElements(this Uri source)
        {
        return PartitionElementsPrivate(source);
    }

    public static IEnumerable<XElement> PartitionElements(this HttpResponseMessage source)
        {
        return PartitionElementsPrivate(source);
    }

    public static IEnumerable<XElement> PartitionElements(this HttpContent source)
        {
        return PartitionElementsPrivate(source);
    }

    public static IEnumerable<XElement> PartitionElements(this DirectoryInfo source)
        {
        return PartitionElementsPrivate(source);
    }

    public static IEnumerable<XElement> PartitionElements(this JsonDocument source)
        {
        return PartitionElementsPrivate(source);
    }

    public static IEnumerable<XElement> PartitionElements(this object source)
        {
        return PartitionElementsPrivate(source);
    }

    private static IEnumerable<XElement> PartitionElementsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for PartitionElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to PartitionElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for PartitionElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for PartitionElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during PartitionElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before PartitionElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by PartitionElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation PartitionElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("PartitionElements could not complete the requested XML operation.", exception);
        }
    }
}