using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class GetAllSiblingsExtensions
    {
    public static IEnumerable<XElement> GetAllSiblings(this XDocument source)
        {
        return GetAllSiblingsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllSiblings(this XElement source)
        {
        return GetAllSiblingsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllSiblings(this XNode source)
        {
        return GetAllSiblingsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllSiblings(this XContainer source)
        {
        return GetAllSiblingsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllSiblings(this XmlDocument source)
        {
        return GetAllSiblingsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllSiblings(this XmlElement source)
        {
        return GetAllSiblingsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllSiblings(this XmlNode source)
        {
        return GetAllSiblingsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllSiblings(this string source)
        {
        return GetAllSiblingsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllSiblings(this StringBuilder source)
        {
        return GetAllSiblingsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllSiblings(this char[] source)
        {
        return GetAllSiblingsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllSiblings(this byte[] source)
        {
        return GetAllSiblingsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllSiblings(this Stream source)
        {
        return GetAllSiblingsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllSiblings(this MemoryStream source)
        {
        return GetAllSiblingsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllSiblings(this TextReader source)
        {
        return GetAllSiblingsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllSiblings(this FileInfo source)
        {
        return GetAllSiblingsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllSiblings(this Uri source)
        {
        return GetAllSiblingsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllSiblings(this HttpResponseMessage source)
        {
        return GetAllSiblingsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllSiblings(this HttpContent source)
        {
        return GetAllSiblingsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllSiblings(this DirectoryInfo source)
        {
        return GetAllSiblingsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllSiblings(this JsonDocument source)
        {
        return GetAllSiblingsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllSiblings(this object source)
        {
        return GetAllSiblingsPrivate(source);
    }

    private static IEnumerable<XElement> GetAllSiblingsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for GetAllSiblings was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetAllSiblings is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetAllSiblings.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetAllSiblings.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetAllSiblings.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetAllSiblings completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetAllSiblings.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetAllSiblings could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetAllSiblings could not complete the requested XML operation.", exception);
        }
    }
}