using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class GetDescendantElementsExtensions
    {
    public static IEnumerable<XElement> GetDescendantElements(this XDocument source)
        {
        return GetDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetDescendantElements(this XElement source)
        {
        return GetDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetDescendantElements(this XNode source)
        {
        return GetDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetDescendantElements(this XContainer source)
        {
        return GetDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetDescendantElements(this XmlDocument source)
        {
        return GetDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetDescendantElements(this XmlElement source)
        {
        return GetDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetDescendantElements(this XmlNode source)
        {
        return GetDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetDescendantElements(this string source)
        {
        return GetDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetDescendantElements(this StringBuilder source)
        {
        return GetDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetDescendantElements(this char[] source)
        {
        return GetDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetDescendantElements(this byte[] source)
        {
        return GetDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetDescendantElements(this Stream source)
        {
        return GetDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetDescendantElements(this MemoryStream source)
        {
        return GetDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetDescendantElements(this TextReader source)
        {
        return GetDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetDescendantElements(this FileInfo source)
        {
        return GetDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetDescendantElements(this Uri source)
        {
        return GetDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetDescendantElements(this HttpResponseMessage source)
        {
        return GetDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetDescendantElements(this HttpContent source)
        {
        return GetDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetDescendantElements(this DirectoryInfo source)
        {
        return GetDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetDescendantElements(this JsonDocument source)
        {
        return GetDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetDescendantElements(this object source)
        {
        return GetDescendantElementsPrivate(source);
    }

    private static IEnumerable<XElement> GetDescendantElementsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for GetDescendantElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetDescendantElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetDescendantElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetDescendantElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetDescendantElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetDescendantElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetDescendantElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetDescendantElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetDescendantElements could not complete the requested XML operation.", exception);
        }
    }
}