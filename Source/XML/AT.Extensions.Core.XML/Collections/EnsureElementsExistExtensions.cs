using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class EnsureElementsExistExtensions
    {
    public static IEnumerable<XElement> EnsureElementsExist(this XDocument source)
        {
        return EnsureElementsExistPrivate(source);
    }

    public static IEnumerable<XElement> EnsureElementsExist(this XElement source)
        {
        return EnsureElementsExistPrivate(source);
    }

    public static IEnumerable<XElement> EnsureElementsExist(this XNode source)
        {
        return EnsureElementsExistPrivate(source);
    }

    public static IEnumerable<XElement> EnsureElementsExist(this XContainer source)
        {
        return EnsureElementsExistPrivate(source);
    }

    public static IEnumerable<XElement> EnsureElementsExist(this XmlDocument source)
        {
        return EnsureElementsExistPrivate(source);
    }

    public static IEnumerable<XElement> EnsureElementsExist(this XmlElement source)
        {
        return EnsureElementsExistPrivate(source);
    }

    public static IEnumerable<XElement> EnsureElementsExist(this XmlNode source)
        {
        return EnsureElementsExistPrivate(source);
    }

    public static IEnumerable<XElement> EnsureElementsExist(this string source)
        {
        return EnsureElementsExistPrivate(source);
    }

    public static IEnumerable<XElement> EnsureElementsExist(this StringBuilder source)
        {
        return EnsureElementsExistPrivate(source);
    }

    public static IEnumerable<XElement> EnsureElementsExist(this char[] source)
        {
        return EnsureElementsExistPrivate(source);
    }

    public static IEnumerable<XElement> EnsureElementsExist(this byte[] source)
        {
        return EnsureElementsExistPrivate(source);
    }

    public static IEnumerable<XElement> EnsureElementsExist(this Stream source)
        {
        return EnsureElementsExistPrivate(source);
    }

    public static IEnumerable<XElement> EnsureElementsExist(this MemoryStream source)
        {
        return EnsureElementsExistPrivate(source);
    }

    public static IEnumerable<XElement> EnsureElementsExist(this TextReader source)
        {
        return EnsureElementsExistPrivate(source);
    }

    public static IEnumerable<XElement> EnsureElementsExist(this FileInfo source)
        {
        return EnsureElementsExistPrivate(source);
    }

    public static IEnumerable<XElement> EnsureElementsExist(this Uri source)
        {
        return EnsureElementsExistPrivate(source);
    }

    public static IEnumerable<XElement> EnsureElementsExist(this HttpResponseMessage source)
        {
        return EnsureElementsExistPrivate(source);
    }

    public static IEnumerable<XElement> EnsureElementsExist(this HttpContent source)
        {
        return EnsureElementsExistPrivate(source);
    }

    public static IEnumerable<XElement> EnsureElementsExist(this DirectoryInfo source)
        {
        return EnsureElementsExistPrivate(source);
    }

    public static IEnumerable<XElement> EnsureElementsExist(this JsonDocument source)
        {
        return EnsureElementsExistPrivate(source);
    }

    public static IEnumerable<XElement> EnsureElementsExist(this object source)
        {
        return EnsureElementsExistPrivate(source);
    }

    private static IEnumerable<XElement> EnsureElementsExistPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for EnsureElementsExist was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EnsureElementsExist is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EnsureElementsExist.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EnsureElementsExist.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EnsureElementsExist.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EnsureElementsExist completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EnsureElementsExist.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EnsureElementsExist could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EnsureElementsExist could not complete the requested XML operation.", exception);
        }
    }
}