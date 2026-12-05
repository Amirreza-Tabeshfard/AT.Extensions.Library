using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class CloneElementsExtensions
    {
    public static IEnumerable<XElement> CloneElements(this XDocument source)
        {
        return CloneElementsPrivate(source);
    }

    public static IEnumerable<XElement> CloneElements(this XElement source)
        {
        return CloneElementsPrivate(source);
    }

    public static IEnumerable<XElement> CloneElements(this XNode source)
        {
        return CloneElementsPrivate(source);
    }

    public static IEnumerable<XElement> CloneElements(this XContainer source)
        {
        return CloneElementsPrivate(source);
    }

    public static IEnumerable<XElement> CloneElements(this XmlDocument source)
        {
        return CloneElementsPrivate(source);
    }

    public static IEnumerable<XElement> CloneElements(this XmlElement source)
        {
        return CloneElementsPrivate(source);
    }

    public static IEnumerable<XElement> CloneElements(this XmlNode source)
        {
        return CloneElementsPrivate(source);
    }

    public static IEnumerable<XElement> CloneElements(this string source)
        {
        return CloneElementsPrivate(source);
    }

    public static IEnumerable<XElement> CloneElements(this StringBuilder source)
        {
        return CloneElementsPrivate(source);
    }

    public static IEnumerable<XElement> CloneElements(this char[] source)
        {
        return CloneElementsPrivate(source);
    }

    public static IEnumerable<XElement> CloneElements(this byte[] source)
        {
        return CloneElementsPrivate(source);
    }

    public static IEnumerable<XElement> CloneElements(this Stream source)
        {
        return CloneElementsPrivate(source);
    }

    public static IEnumerable<XElement> CloneElements(this MemoryStream source)
        {
        return CloneElementsPrivate(source);
    }

    public static IEnumerable<XElement> CloneElements(this TextReader source)
        {
        return CloneElementsPrivate(source);
    }

    public static IEnumerable<XElement> CloneElements(this FileInfo source)
        {
        return CloneElementsPrivate(source);
    }

    public static IEnumerable<XElement> CloneElements(this Uri source)
        {
        return CloneElementsPrivate(source);
    }

    public static IEnumerable<XElement> CloneElements(this HttpResponseMessage source)
        {
        return CloneElementsPrivate(source);
    }

    public static IEnumerable<XElement> CloneElements(this HttpContent source)
        {
        return CloneElementsPrivate(source);
    }

    public static IEnumerable<XElement> CloneElements(this DirectoryInfo source)
        {
        return CloneElementsPrivate(source);
    }

    public static IEnumerable<XElement> CloneElements(this JsonDocument source)
        {
        return CloneElementsPrivate(source);
    }

    public static IEnumerable<XElement> CloneElements(this object source)
        {
        return CloneElementsPrivate(source);
    }

    private static IEnumerable<XElement> CloneElementsPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).Select(__LocalFunction0).ToList();

            XElement __LocalFunction0(XElement e)
                {
            return new XElement(e);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for CloneElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to CloneElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for CloneElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for CloneElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during CloneElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before CloneElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by CloneElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation CloneElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("CloneElements could not complete the requested XML operation.", exception);
        }
    }
}