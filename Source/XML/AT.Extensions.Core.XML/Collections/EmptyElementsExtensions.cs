using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class EmptyElementsExtensions
    {
    public static IEnumerable<XElement> EmptyElements(this XDocument source)
        {
        return EmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> EmptyElements(this XElement source)
        {
        return EmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> EmptyElements(this XNode source)
        {
        return EmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> EmptyElements(this XContainer source)
        {
        return EmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> EmptyElements(this XmlDocument source)
        {
        return EmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> EmptyElements(this XmlElement source)
        {
        return EmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> EmptyElements(this XmlNode source)
        {
        return EmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> EmptyElements(this string source)
        {
        return EmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> EmptyElements(this StringBuilder source)
        {
        return EmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> EmptyElements(this char[] source)
        {
        return EmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> EmptyElements(this byte[] source)
        {
        return EmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> EmptyElements(this Stream source)
        {
        return EmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> EmptyElements(this MemoryStream source)
        {
        return EmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> EmptyElements(this TextReader source)
        {
        return EmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> EmptyElements(this FileInfo source)
        {
        return EmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> EmptyElements(this Uri source)
        {
        return EmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> EmptyElements(this HttpResponseMessage source)
        {
        return EmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> EmptyElements(this HttpContent source)
        {
        return EmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> EmptyElements(this DirectoryInfo source)
        {
        return EmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> EmptyElements(this JsonDocument source)
        {
        return EmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> EmptyElements(this object source)
        {
        return EmptyElementsPrivate(source);
    }

    private static IEnumerable<XElement> EmptyElementsPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).Where(__LocalFunction0);

            Boolean __LocalFunction0(XElement e)
                {
            return !e.HasElements && string.IsNullOrWhiteSpace(e.Value);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for EmptyElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EmptyElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EmptyElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EmptyElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EmptyElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EmptyElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EmptyElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EmptyElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EmptyElements could not complete the requested XML operation.", exception);
        }
    }
}