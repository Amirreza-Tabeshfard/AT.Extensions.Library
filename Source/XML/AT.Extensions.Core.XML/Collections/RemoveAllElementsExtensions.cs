using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Collections;

public static class RemoveAllElementsExtensions
    {
    public static IEnumerable<XElement> RemoveAllElements(this XDocument source)
        {
        return RemoveAllElementsPrivate(source);
    }

    public static IEnumerable<XElement> RemoveAllElements(this XElement source)
        {
        return RemoveAllElementsPrivate(source);
    }

    public static IEnumerable<XElement> RemoveAllElements(this XNode source)
        {
        return RemoveAllElementsPrivate(source);
    }

    public static IEnumerable<XElement> RemoveAllElements(this XContainer source)
        {
        return RemoveAllElementsPrivate(source);
    }

    public static IEnumerable<XElement> RemoveAllElements(this XmlDocument source)
        {
        return RemoveAllElementsPrivate(source);
    }

    public static IEnumerable<XElement> RemoveAllElements(this XmlElement source)
        {
        return RemoveAllElementsPrivate(source);
    }

    public static IEnumerable<XElement> RemoveAllElements(this XmlNode source)
        {
        return RemoveAllElementsPrivate(source);
    }

    public static IEnumerable<XElement> RemoveAllElements(this string source)
        {
        return RemoveAllElementsPrivate(source);
    }

    public static IEnumerable<XElement> RemoveAllElements(this StringBuilder source)
        {
        return RemoveAllElementsPrivate(source);
    }

    public static IEnumerable<XElement> RemoveAllElements(this char[] source)
        {
        return RemoveAllElementsPrivate(source);
    }

    public static IEnumerable<XElement> RemoveAllElements(this byte[] source)
        {
        return RemoveAllElementsPrivate(source);
    }

    public static IEnumerable<XElement> RemoveAllElements(this Stream source)
        {
        return RemoveAllElementsPrivate(source);
    }

    public static IEnumerable<XElement> RemoveAllElements(this MemoryStream source)
        {
        return RemoveAllElementsPrivate(source);
    }

    public static IEnumerable<XElement> RemoveAllElements(this TextReader source)
        {
        return RemoveAllElementsPrivate(source);
    }

    public static IEnumerable<XElement> RemoveAllElements(this FileInfo source)
        {
        return RemoveAllElementsPrivate(source);
    }

    public static IEnumerable<XElement> RemoveAllElements(this Uri source)
        {
        return RemoveAllElementsPrivate(source);
    }

    public static IEnumerable<XElement> RemoveAllElements(this HttpResponseMessage source)
        {
        return RemoveAllElementsPrivate(source);
    }

    public static IEnumerable<XElement> RemoveAllElements(this HttpContent source)
        {
        return RemoveAllElementsPrivate(source);
    }

    public static IEnumerable<XElement> RemoveAllElements(this DirectoryInfo source)
        {
        return RemoveAllElementsPrivate(source);
    }

    public static IEnumerable<XElement> RemoveAllElements(this JsonDocument source)
        {
        return RemoveAllElementsPrivate(source);
    }

    public static IEnumerable<XElement> RemoveAllElements(this object source)
        {
        return RemoveAllElementsPrivate(source);
    }

    private static IEnumerable<XElement> RemoveAllElementsPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var removed = source.Elements().ToList();
            foreach (var element in removed) element.Remove();
            return removed;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for RemoveAllElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveAllElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveAllElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveAllElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveAllElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveAllElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveAllElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveAllElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveAllElements could not complete the requested XML operation.", exception);
        }
    }
}