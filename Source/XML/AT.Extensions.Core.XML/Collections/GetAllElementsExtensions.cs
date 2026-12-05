using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class GetAllElementsExtensions
    {
    public static IEnumerable<XElement> GetAllElements(this XDocument source)
        {
        return GetAllElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllElements(this XElement source)
        {
        return GetAllElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllElements(this XNode source)
        {
        return GetAllElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllElements(this XContainer source)
        {
        return GetAllElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllElements(this XmlDocument source)
        {
        return GetAllElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllElements(this XmlElement source)
        {
        return GetAllElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllElements(this XmlNode source)
        {
        return GetAllElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllElements(this string source)
        {
        return GetAllElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllElements(this StringBuilder source)
        {
        return GetAllElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllElements(this char[] source)
        {
        return GetAllElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllElements(this byte[] source)
        {
        return GetAllElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllElements(this Stream source)
        {
        return GetAllElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllElements(this MemoryStream source)
        {
        return GetAllElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllElements(this TextReader source)
        {
        return GetAllElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllElements(this FileInfo source)
        {
        return GetAllElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllElements(this Uri source)
        {
        return GetAllElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllElements(this HttpResponseMessage source)
        {
        return GetAllElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllElements(this HttpContent source)
        {
        return GetAllElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllElements(this DirectoryInfo source)
        {
        return GetAllElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllElements(this JsonDocument source)
        {
        return GetAllElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllElements(this object source)
        {
        return GetAllElementsPrivate(source);
    }

    private static IEnumerable<XElement> GetAllElementsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for GetAllElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetAllElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetAllElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetAllElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetAllElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetAllElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetAllElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetAllElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetAllElements could not complete the requested XML operation.", exception);
        }
    }
}