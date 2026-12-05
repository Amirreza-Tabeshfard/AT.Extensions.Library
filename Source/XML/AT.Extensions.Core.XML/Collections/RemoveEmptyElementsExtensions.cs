using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class RemoveEmptyElementsExtensions
    {
    public static IEnumerable<XElement> RemoveEmptyElements(this XDocument source)
        {
        return RemoveEmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> RemoveEmptyElements(this XElement source)
        {
        return RemoveEmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> RemoveEmptyElements(this XNode source)
        {
        return RemoveEmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> RemoveEmptyElements(this XContainer source)
        {
        return RemoveEmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> RemoveEmptyElements(this XmlDocument source)
        {
        return RemoveEmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> RemoveEmptyElements(this XmlElement source)
        {
        return RemoveEmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> RemoveEmptyElements(this XmlNode source)
        {
        return RemoveEmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> RemoveEmptyElements(this string source)
        {
        return RemoveEmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> RemoveEmptyElements(this StringBuilder source)
        {
        return RemoveEmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> RemoveEmptyElements(this char[] source)
        {
        return RemoveEmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> RemoveEmptyElements(this byte[] source)
        {
        return RemoveEmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> RemoveEmptyElements(this Stream source)
        {
        return RemoveEmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> RemoveEmptyElements(this MemoryStream source)
        {
        return RemoveEmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> RemoveEmptyElements(this TextReader source)
        {
        return RemoveEmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> RemoveEmptyElements(this FileInfo source)
        {
        return RemoveEmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> RemoveEmptyElements(this Uri source)
        {
        return RemoveEmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> RemoveEmptyElements(this HttpResponseMessage source)
        {
        return RemoveEmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> RemoveEmptyElements(this HttpContent source)
        {
        return RemoveEmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> RemoveEmptyElements(this DirectoryInfo source)
        {
        return RemoveEmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> RemoveEmptyElements(this JsonDocument source)
        {
        return RemoveEmptyElementsPrivate(source);
    }

    public static IEnumerable<XElement> RemoveEmptyElements(this object source)
        {
        return RemoveEmptyElementsPrivate(source);
    }

    private static IEnumerable<XElement> RemoveEmptyElementsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for RemoveEmptyElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveEmptyElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveEmptyElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveEmptyElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveEmptyElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveEmptyElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveEmptyElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveEmptyElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveEmptyElements could not complete the requested XML operation.", exception);
        }
    }
}