using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class CountElementsExtensions
    {
    public static int CountElements(this XDocument source)
        {
        return CountElementsPrivate(source);
    }

    public static int CountElements(this XElement source)
        {
        return CountElementsPrivate(source);
    }

    public static int CountElements(this XNode source)
        {
        return CountElementsPrivate(source);
    }

    public static int CountElements(this XContainer source)
        {
        return CountElementsPrivate(source);
    }

    public static int CountElements(this XmlDocument source)
        {
        return CountElementsPrivate(source);
    }

    public static int CountElements(this XmlElement source)
        {
        return CountElementsPrivate(source);
    }

    public static int CountElements(this XmlNode source)
        {
        return CountElementsPrivate(source);
    }

    public static int CountElements(this string source)
        {
        return CountElementsPrivate(source);
    }

    public static int CountElements(this StringBuilder source)
        {
        return CountElementsPrivate(source);
    }

    public static int CountElements(this char[] source)
        {
        return CountElementsPrivate(source);
    }

    public static int CountElements(this byte[] source)
        {
        return CountElementsPrivate(source);
    }

    public static int CountElements(this Stream source)
        {
        return CountElementsPrivate(source);
    }

    public static int CountElements(this MemoryStream source)
        {
        return CountElementsPrivate(source);
    }

    public static int CountElements(this TextReader source)
        {
        return CountElementsPrivate(source);
    }

    public static int CountElements(this FileInfo source)
        {
        return CountElementsPrivate(source);
    }

    public static int CountElements(this Uri source)
        {
        return CountElementsPrivate(source);
    }

    public static int CountElements(this HttpResponseMessage source)
        {
        return CountElementsPrivate(source);
    }

    public static int CountElements(this HttpContent source)
        {
        return CountElementsPrivate(source);
    }

    public static int CountElements(this DirectoryInfo source)
        {
        return CountElementsPrivate(source);
    }

    public static int CountElements(this JsonDocument source)
        {
        return CountElementsPrivate(source);
    }

    public static int CountElements(this object source)
        {
        return CountElementsPrivate(source);
    }

    private static int CountElementsPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).Count();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for CountElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to CountElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for CountElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for CountElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during CountElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before CountElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by CountElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation CountElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("CountElements could not complete the requested XML operation.", exception);
        }
    }
}