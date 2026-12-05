using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class WhereElementsExtensions
    {
    public static IEnumerable<XElement> WhereElements(this XDocument source)
        {
        return WhereElementsPrivate(source);
    }

    public static IEnumerable<XElement> WhereElements(this XElement source)
        {
        return WhereElementsPrivate(source);
    }

    public static IEnumerable<XElement> WhereElements(this XNode source)
        {
        return WhereElementsPrivate(source);
    }

    public static IEnumerable<XElement> WhereElements(this XContainer source)
        {
        return WhereElementsPrivate(source);
    }

    public static IEnumerable<XElement> WhereElements(this XmlDocument source)
        {
        return WhereElementsPrivate(source);
    }

    public static IEnumerable<XElement> WhereElements(this XmlElement source)
        {
        return WhereElementsPrivate(source);
    }

    public static IEnumerable<XElement> WhereElements(this XmlNode source)
        {
        return WhereElementsPrivate(source);
    }

    public static IEnumerable<XElement> WhereElements(this string source)
        {
        return WhereElementsPrivate(source);
    }

    public static IEnumerable<XElement> WhereElements(this StringBuilder source)
        {
        return WhereElementsPrivate(source);
    }

    public static IEnumerable<XElement> WhereElements(this char[] source)
        {
        return WhereElementsPrivate(source);
    }

    public static IEnumerable<XElement> WhereElements(this byte[] source)
        {
        return WhereElementsPrivate(source);
    }

    public static IEnumerable<XElement> WhereElements(this Stream source)
        {
        return WhereElementsPrivate(source);
    }

    public static IEnumerable<XElement> WhereElements(this MemoryStream source)
        {
        return WhereElementsPrivate(source);
    }

    public static IEnumerable<XElement> WhereElements(this TextReader source)
        {
        return WhereElementsPrivate(source);
    }

    public static IEnumerable<XElement> WhereElements(this FileInfo source)
        {
        return WhereElementsPrivate(source);
    }

    public static IEnumerable<XElement> WhereElements(this Uri source)
        {
        return WhereElementsPrivate(source);
    }

    public static IEnumerable<XElement> WhereElements(this HttpResponseMessage source)
        {
        return WhereElementsPrivate(source);
    }

    public static IEnumerable<XElement> WhereElements(this HttpContent source)
        {
        return WhereElementsPrivate(source);
    }

    public static IEnumerable<XElement> WhereElements(this DirectoryInfo source)
        {
        return WhereElementsPrivate(source);
    }

    public static IEnumerable<XElement> WhereElements(this JsonDocument source)
        {
        return WhereElementsPrivate(source);
    }

    public static IEnumerable<XElement> WhereElements(this object source)
        {
        return WhereElementsPrivate(source);
    }

    private static IEnumerable<XElement> WhereElementsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for WhereElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to WhereElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for WhereElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for WhereElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during WhereElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before WhereElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by WhereElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation WhereElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("WhereElements could not complete the requested XML operation.", exception);
        }
    }
}