using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class RestructureElementsExtensions
    {
    public static IEnumerable<XElement> RestructureElements(this XDocument source)
        {
        return RestructureElementsPrivate(source);
    }

    public static IEnumerable<XElement> RestructureElements(this XElement source)
        {
        return RestructureElementsPrivate(source);
    }

    public static IEnumerable<XElement> RestructureElements(this XNode source)
        {
        return RestructureElementsPrivate(source);
    }

    public static IEnumerable<XElement> RestructureElements(this XContainer source)
        {
        return RestructureElementsPrivate(source);
    }

    public static IEnumerable<XElement> RestructureElements(this XmlDocument source)
        {
        return RestructureElementsPrivate(source);
    }

    public static IEnumerable<XElement> RestructureElements(this XmlElement source)
        {
        return RestructureElementsPrivate(source);
    }

    public static IEnumerable<XElement> RestructureElements(this XmlNode source)
        {
        return RestructureElementsPrivate(source);
    }

    public static IEnumerable<XElement> RestructureElements(this string source)
        {
        return RestructureElementsPrivate(source);
    }

    public static IEnumerable<XElement> RestructureElements(this StringBuilder source)
        {
        return RestructureElementsPrivate(source);
    }

    public static IEnumerable<XElement> RestructureElements(this char[] source)
        {
        return RestructureElementsPrivate(source);
    }

    public static IEnumerable<XElement> RestructureElements(this byte[] source)
        {
        return RestructureElementsPrivate(source);
    }

    public static IEnumerable<XElement> RestructureElements(this Stream source)
        {
        return RestructureElementsPrivate(source);
    }

    public static IEnumerable<XElement> RestructureElements(this MemoryStream source)
        {
        return RestructureElementsPrivate(source);
    }

    public static IEnumerable<XElement> RestructureElements(this TextReader source)
        {
        return RestructureElementsPrivate(source);
    }

    public static IEnumerable<XElement> RestructureElements(this FileInfo source)
        {
        return RestructureElementsPrivate(source);
    }

    public static IEnumerable<XElement> RestructureElements(this Uri source)
        {
        return RestructureElementsPrivate(source);
    }

    public static IEnumerable<XElement> RestructureElements(this HttpResponseMessage source)
        {
        return RestructureElementsPrivate(source);
    }

    public static IEnumerable<XElement> RestructureElements(this HttpContent source)
        {
        return RestructureElementsPrivate(source);
    }

    public static IEnumerable<XElement> RestructureElements(this DirectoryInfo source)
        {
        return RestructureElementsPrivate(source);
    }

    public static IEnumerable<XElement> RestructureElements(this JsonDocument source)
        {
        return RestructureElementsPrivate(source);
    }

    public static IEnumerable<XElement> RestructureElements(this object source)
        {
        return RestructureElementsPrivate(source);
    }

    private static IEnumerable<XElement> RestructureElementsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for RestructureElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RestructureElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RestructureElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RestructureElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RestructureElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RestructureElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RestructureElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RestructureElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RestructureElements could not complete the requested XML operation.", exception);
        }
    }
}