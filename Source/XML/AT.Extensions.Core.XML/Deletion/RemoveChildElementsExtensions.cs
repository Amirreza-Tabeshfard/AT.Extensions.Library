using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveChildElementsExtensions
    {
    public static XDocument RemoveChildElements(this XDocument source)
        {
        return RemoveChildElementsPrivate(source);
    }

    public static XDocument RemoveChildElements(this XElement source)
        {
        return RemoveChildElementsPrivate(source);
    }

    public static XDocument RemoveChildElements(this XNode source)
        {
        return RemoveChildElementsPrivate(source);
    }

    public static XDocument RemoveChildElements(this XContainer source)
        {
        return RemoveChildElementsPrivate(source);
    }

    public static XDocument RemoveChildElements(this XmlDocument source)
        {
        return RemoveChildElementsPrivate(source);
    }

    public static XDocument RemoveChildElements(this XmlElement source)
        {
        return RemoveChildElementsPrivate(source);
    }

    public static XDocument RemoveChildElements(this XmlNode source)
        {
        return RemoveChildElementsPrivate(source);
    }

    public static XDocument RemoveChildElements(this string source)
        {
        return RemoveChildElementsPrivate(source);
    }

    public static XDocument RemoveChildElements(this StringBuilder source)
        {
        return RemoveChildElementsPrivate(source);
    }

    public static XDocument RemoveChildElements(this char[] source)
        {
        return RemoveChildElementsPrivate(source);
    }

    public static XDocument RemoveChildElements(this byte[] source)
        {
        return RemoveChildElementsPrivate(source);
    }

    public static XDocument RemoveChildElements(this Stream source)
        {
        return RemoveChildElementsPrivate(source);
    }

    public static XDocument RemoveChildElements(this MemoryStream source)
        {
        return RemoveChildElementsPrivate(source);
    }

    public static XDocument RemoveChildElements(this TextReader source)
        {
        return RemoveChildElementsPrivate(source);
    }

    public static XDocument RemoveChildElements(this FileInfo source)
        {
        return RemoveChildElementsPrivate(source);
    }

    public static XDocument RemoveChildElements(this Uri source)
        {
        return RemoveChildElementsPrivate(source);
    }

    public static XDocument RemoveChildElements(this HttpResponseMessage source)
        {
        return RemoveChildElementsPrivate(source);
    }

    public static XDocument RemoveChildElements(this HttpContent source)
        {
        return RemoveChildElementsPrivate(source);
    }

    public static XDocument RemoveChildElements(this DirectoryInfo source)
        {
        return RemoveChildElementsPrivate(source);
    }

    public static XDocument RemoveChildElements(this JsonDocument source)
        {
        return RemoveChildElementsPrivate(source);
    }

    public static XDocument RemoveChildElements(this object source)
        {
        return RemoveChildElementsPrivate(source);
    }

    private static XDocument RemoveChildElementsPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XDocument;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            source.Root?.Elements().Remove();
            return source;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for RemoveChildElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveChildElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveChildElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveChildElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveChildElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveChildElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveChildElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveChildElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveChildElements could not complete the requested XML operation.", exception);
        }
    }
}