using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ShuffleElementsExtensions
    {
    public static IEnumerable<XElement> ShuffleElements(this XDocument source)
        {
        return ShuffleElementsPrivate(source);
    }

    public static IEnumerable<XElement> ShuffleElements(this XElement source)
        {
        return ShuffleElementsPrivate(source);
    }

    public static IEnumerable<XElement> ShuffleElements(this XNode source)
        {
        return ShuffleElementsPrivate(source);
    }

    public static IEnumerable<XElement> ShuffleElements(this XContainer source)
        {
        return ShuffleElementsPrivate(source);
    }

    public static IEnumerable<XElement> ShuffleElements(this XmlDocument source)
        {
        return ShuffleElementsPrivate(source);
    }

    public static IEnumerable<XElement> ShuffleElements(this XmlElement source)
        {
        return ShuffleElementsPrivate(source);
    }

    public static IEnumerable<XElement> ShuffleElements(this XmlNode source)
        {
        return ShuffleElementsPrivate(source);
    }

    public static IEnumerable<XElement> ShuffleElements(this string source)
        {
        return ShuffleElementsPrivate(source);
    }

    public static IEnumerable<XElement> ShuffleElements(this StringBuilder source)
        {
        return ShuffleElementsPrivate(source);
    }

    public static IEnumerable<XElement> ShuffleElements(this char[] source)
        {
        return ShuffleElementsPrivate(source);
    }

    public static IEnumerable<XElement> ShuffleElements(this byte[] source)
        {
        return ShuffleElementsPrivate(source);
    }

    public static IEnumerable<XElement> ShuffleElements(this Stream source)
        {
        return ShuffleElementsPrivate(source);
    }

    public static IEnumerable<XElement> ShuffleElements(this MemoryStream source)
        {
        return ShuffleElementsPrivate(source);
    }

    public static IEnumerable<XElement> ShuffleElements(this TextReader source)
        {
        return ShuffleElementsPrivate(source);
    }

    public static IEnumerable<XElement> ShuffleElements(this FileInfo source)
        {
        return ShuffleElementsPrivate(source);
    }

    public static IEnumerable<XElement> ShuffleElements(this Uri source)
        {
        return ShuffleElementsPrivate(source);
    }

    public static IEnumerable<XElement> ShuffleElements(this HttpResponseMessage source)
        {
        return ShuffleElementsPrivate(source);
    }

    public static IEnumerable<XElement> ShuffleElements(this HttpContent source)
        {
        return ShuffleElementsPrivate(source);
    }

    public static IEnumerable<XElement> ShuffleElements(this DirectoryInfo source)
        {
        return ShuffleElementsPrivate(source);
    }

    public static IEnumerable<XElement> ShuffleElements(this JsonDocument source)
        {
        return ShuffleElementsPrivate(source);
    }

    public static IEnumerable<XElement> ShuffleElements(this object source)
        {
        return ShuffleElementsPrivate(source);
    }

    private static IEnumerable<XElement> ShuffleElementsPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var items = XmlExtensionRuntime.AllElements(source).ToList();
            for (var i = items.Count - 1; i > 0; i--)
                    {
                var j = Random.Shared.Next(i + 1);
            (items[i], items[j]) = (items[j], items[i]);
            }
            return items;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ShuffleElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ShuffleElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ShuffleElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ShuffleElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ShuffleElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ShuffleElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ShuffleElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ShuffleElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ShuffleElements could not complete the requested XML operation.", exception);
        }
    }
}