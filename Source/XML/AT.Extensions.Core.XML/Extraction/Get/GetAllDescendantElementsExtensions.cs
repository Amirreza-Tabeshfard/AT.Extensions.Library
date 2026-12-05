using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Get;

public static class GetAllDescendantElementsExtensions
    {
    public static IEnumerable<XElement> GetAllDescendantElements(this XDocument source)
        {
        return GetAllDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllDescendantElements(this XElement source)
        {
        return GetAllDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllDescendantElements(this XNode source)
        {
        return GetAllDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllDescendantElements(this XContainer source)
        {
        return GetAllDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllDescendantElements(this XmlDocument source)
        {
        return GetAllDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllDescendantElements(this XmlElement source)
        {
        return GetAllDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllDescendantElements(this XmlNode source)
        {
        return GetAllDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllDescendantElements(this string source)
        {
        return GetAllDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllDescendantElements(this StringBuilder source)
        {
        return GetAllDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllDescendantElements(this char[] source)
        {
        return GetAllDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllDescendantElements(this byte[] source)
        {
        return GetAllDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllDescendantElements(this Stream source)
        {
        return GetAllDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllDescendantElements(this MemoryStream source)
        {
        return GetAllDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllDescendantElements(this TextReader source)
        {
        return GetAllDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllDescendantElements(this FileInfo source)
        {
        return GetAllDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllDescendantElements(this Uri source)
        {
        return GetAllDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllDescendantElements(this HttpResponseMessage source)
        {
        return GetAllDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllDescendantElements(this HttpContent source)
        {
        return GetAllDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllDescendantElements(this DirectoryInfo source)
        {
        return GetAllDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllDescendantElements(this JsonDocument source)
        {
        return GetAllDescendantElementsPrivate(source);
    }

    public static IEnumerable<XElement> GetAllDescendantElements(this object source)
        {
        return GetAllDescendantElementsPrivate(source);
    }

    private static IEnumerable<XElement> GetAllDescendantElementsPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); return source.Descendants();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for GetAllDescendantElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetAllDescendantElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetAllDescendantElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetAllDescendantElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetAllDescendantElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetAllDescendantElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetAllDescendantElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetAllDescendantElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetAllDescendantElements could not complete the requested XML operation.", exception);
        }
    }
}