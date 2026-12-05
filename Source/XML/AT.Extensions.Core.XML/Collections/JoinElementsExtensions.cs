using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class JoinElementsExtensions
    {
    public static IEnumerable<XElement> JoinElements(this XDocument source)
        {
        return JoinElementsPrivate(source);
    }

    public static IEnumerable<XElement> JoinElements(this XElement source)
        {
        return JoinElementsPrivate(source);
    }

    public static IEnumerable<XElement> JoinElements(this XNode source)
        {
        return JoinElementsPrivate(source);
    }

    public static IEnumerable<XElement> JoinElements(this XContainer source)
        {
        return JoinElementsPrivate(source);
    }

    public static IEnumerable<XElement> JoinElements(this XmlDocument source)
        {
        return JoinElementsPrivate(source);
    }

    public static IEnumerable<XElement> JoinElements(this XmlElement source)
        {
        return JoinElementsPrivate(source);
    }

    public static IEnumerable<XElement> JoinElements(this XmlNode source)
        {
        return JoinElementsPrivate(source);
    }

    public static IEnumerable<XElement> JoinElements(this string source)
        {
        return JoinElementsPrivate(source);
    }

    public static IEnumerable<XElement> JoinElements(this StringBuilder source)
        {
        return JoinElementsPrivate(source);
    }

    public static IEnumerable<XElement> JoinElements(this char[] source)
        {
        return JoinElementsPrivate(source);
    }

    public static IEnumerable<XElement> JoinElements(this byte[] source)
        {
        return JoinElementsPrivate(source);
    }

    public static IEnumerable<XElement> JoinElements(this Stream source)
        {
        return JoinElementsPrivate(source);
    }

    public static IEnumerable<XElement> JoinElements(this MemoryStream source)
        {
        return JoinElementsPrivate(source);
    }

    public static IEnumerable<XElement> JoinElements(this TextReader source)
        {
        return JoinElementsPrivate(source);
    }

    public static IEnumerable<XElement> JoinElements(this FileInfo source)
        {
        return JoinElementsPrivate(source);
    }

    public static IEnumerable<XElement> JoinElements(this Uri source)
        {
        return JoinElementsPrivate(source);
    }

    public static IEnumerable<XElement> JoinElements(this HttpResponseMessage source)
        {
        return JoinElementsPrivate(source);
    }

    public static IEnumerable<XElement> JoinElements(this HttpContent source)
        {
        return JoinElementsPrivate(source);
    }

    public static IEnumerable<XElement> JoinElements(this DirectoryInfo source)
        {
        return JoinElementsPrivate(source);
    }

    public static IEnumerable<XElement> JoinElements(this JsonDocument source)
        {
        return JoinElementsPrivate(source);
    }

    public static IEnumerable<XElement> JoinElements(this object source)
        {
        return JoinElementsPrivate(source);
    }

    private static IEnumerable<XElement> JoinElementsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for JoinElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to JoinElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for JoinElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for JoinElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during JoinElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before JoinElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by JoinElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation JoinElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("JoinElements could not complete the requested XML operation.", exception);
        }
    }
}