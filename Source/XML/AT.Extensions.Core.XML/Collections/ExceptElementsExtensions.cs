using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ExceptElementsExtensions
    {
    public static IEnumerable<XElement> ExceptElements(this XDocument source)
        {
        return ExceptElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExceptElements(this XElement source)
        {
        return ExceptElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExceptElements(this XNode source)
        {
        return ExceptElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExceptElements(this XContainer source)
        {
        return ExceptElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExceptElements(this XmlDocument source)
        {
        return ExceptElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExceptElements(this XmlElement source)
        {
        return ExceptElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExceptElements(this XmlNode source)
        {
        return ExceptElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExceptElements(this string source)
        {
        return ExceptElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExceptElements(this StringBuilder source)
        {
        return ExceptElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExceptElements(this char[] source)
        {
        return ExceptElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExceptElements(this byte[] source)
        {
        return ExceptElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExceptElements(this Stream source)
        {
        return ExceptElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExceptElements(this MemoryStream source)
        {
        return ExceptElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExceptElements(this TextReader source)
        {
        return ExceptElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExceptElements(this FileInfo source)
        {
        return ExceptElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExceptElements(this Uri source)
        {
        return ExceptElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExceptElements(this HttpResponseMessage source)
        {
        return ExceptElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExceptElements(this HttpContent source)
        {
        return ExceptElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExceptElements(this DirectoryInfo source)
        {
        return ExceptElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExceptElements(this JsonDocument source)
        {
        return ExceptElementsPrivate(source);
    }

    public static IEnumerable<XElement> ExceptElements(this object source)
        {
        return ExceptElementsPrivate(source);
    }

    private static IEnumerable<XElement> ExceptElementsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ExceptElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExceptElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExceptElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExceptElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExceptElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExceptElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExceptElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExceptElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExceptElements could not complete the requested XML operation.", exception);
        }
    }
}