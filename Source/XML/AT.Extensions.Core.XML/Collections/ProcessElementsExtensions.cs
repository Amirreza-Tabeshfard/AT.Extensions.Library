using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ProcessElementsExtensions
    {
    public static IEnumerable<XElement> ProcessElements(this XDocument source)
        {
        return ProcessElementsPrivate(source);
    }

    public static IEnumerable<XElement> ProcessElements(this XElement source)
        {
        return ProcessElementsPrivate(source);
    }

    public static IEnumerable<XElement> ProcessElements(this XNode source)
        {
        return ProcessElementsPrivate(source);
    }

    public static IEnumerable<XElement> ProcessElements(this XContainer source)
        {
        return ProcessElementsPrivate(source);
    }

    public static IEnumerable<XElement> ProcessElements(this XmlDocument source)
        {
        return ProcessElementsPrivate(source);
    }

    public static IEnumerable<XElement> ProcessElements(this XmlElement source)
        {
        return ProcessElementsPrivate(source);
    }

    public static IEnumerable<XElement> ProcessElements(this XmlNode source)
        {
        return ProcessElementsPrivate(source);
    }

    public static IEnumerable<XElement> ProcessElements(this string source)
        {
        return ProcessElementsPrivate(source);
    }

    public static IEnumerable<XElement> ProcessElements(this StringBuilder source)
        {
        return ProcessElementsPrivate(source);
    }

    public static IEnumerable<XElement> ProcessElements(this char[] source)
        {
        return ProcessElementsPrivate(source);
    }

    public static IEnumerable<XElement> ProcessElements(this byte[] source)
        {
        return ProcessElementsPrivate(source);
    }

    public static IEnumerable<XElement> ProcessElements(this Stream source)
        {
        return ProcessElementsPrivate(source);
    }

    public static IEnumerable<XElement> ProcessElements(this MemoryStream source)
        {
        return ProcessElementsPrivate(source);
    }

    public static IEnumerable<XElement> ProcessElements(this TextReader source)
        {
        return ProcessElementsPrivate(source);
    }

    public static IEnumerable<XElement> ProcessElements(this FileInfo source)
        {
        return ProcessElementsPrivate(source);
    }

    public static IEnumerable<XElement> ProcessElements(this Uri source)
        {
        return ProcessElementsPrivate(source);
    }

    public static IEnumerable<XElement> ProcessElements(this HttpResponseMessage source)
        {
        return ProcessElementsPrivate(source);
    }

    public static IEnumerable<XElement> ProcessElements(this HttpContent source)
        {
        return ProcessElementsPrivate(source);
    }

    public static IEnumerable<XElement> ProcessElements(this DirectoryInfo source)
        {
        return ProcessElementsPrivate(source);
    }

    public static IEnumerable<XElement> ProcessElements(this JsonDocument source)
        {
        return ProcessElementsPrivate(source);
    }

    public static IEnumerable<XElement> ProcessElements(this object source)
        {
        return ProcessElementsPrivate(source);
    }

    private static IEnumerable<XElement> ProcessElementsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ProcessElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ProcessElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ProcessElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ProcessElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ProcessElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ProcessElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ProcessElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ProcessElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ProcessElements could not complete the requested XML operation.", exception);
        }
    }
}