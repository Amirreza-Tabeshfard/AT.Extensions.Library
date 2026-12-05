using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ElementsCountLessThanExtensions
    {
    public static bool ElementsCountLessThan(this XDocument source, int threshold)
        {
        return ElementsCountLessThanPrivate(source, threshold);
    }

    public static bool ElementsCountLessThan(this XElement source, int threshold)
        {
        return ElementsCountLessThanPrivate(source, threshold);
    }

    public static bool ElementsCountLessThan(this XNode source, int threshold)
        {
        return ElementsCountLessThanPrivate(source, threshold);
    }

    public static bool ElementsCountLessThan(this XContainer source, int threshold)
        {
        return ElementsCountLessThanPrivate(source, threshold);
    }

    public static bool ElementsCountLessThan(this XmlDocument source, int threshold)
        {
        return ElementsCountLessThanPrivate(source, threshold);
    }

    public static bool ElementsCountLessThan(this XmlElement source, int threshold)
        {
        return ElementsCountLessThanPrivate(source, threshold);
    }

    public static bool ElementsCountLessThan(this XmlNode source, int threshold)
        {
        return ElementsCountLessThanPrivate(source, threshold);
    }

    public static bool ElementsCountLessThan(this string source, int threshold)
        {
        return ElementsCountLessThanPrivate(source, threshold);
    }

    public static bool ElementsCountLessThan(this StringBuilder source, int threshold)
        {
        return ElementsCountLessThanPrivate(source, threshold);
    }

    public static bool ElementsCountLessThan(this char[] source, int threshold)
        {
        return ElementsCountLessThanPrivate(source, threshold);
    }

    public static bool ElementsCountLessThan(this byte[] source, int threshold)
        {
        return ElementsCountLessThanPrivate(source, threshold);
    }

    public static bool ElementsCountLessThan(this Stream source, int threshold)
        {
        return ElementsCountLessThanPrivate(source, threshold);
    }

    public static bool ElementsCountLessThan(this MemoryStream source, int threshold)
        {
        return ElementsCountLessThanPrivate(source, threshold);
    }

    public static bool ElementsCountLessThan(this TextReader source, int threshold)
        {
        return ElementsCountLessThanPrivate(source, threshold);
    }

    public static bool ElementsCountLessThan(this FileInfo source, int threshold)
        {
        return ElementsCountLessThanPrivate(source, threshold);
    }

    public static bool ElementsCountLessThan(this Uri source, int threshold)
        {
        return ElementsCountLessThanPrivate(source, threshold);
    }

    public static bool ElementsCountLessThan(this HttpResponseMessage source, int threshold)
        {
        return ElementsCountLessThanPrivate(source, threshold);
    }

    public static bool ElementsCountLessThan(this HttpContent source, int threshold)
        {
        return ElementsCountLessThanPrivate(source, threshold);
    }

    public static bool ElementsCountLessThan(this DirectoryInfo source, int threshold)
        {
        return ElementsCountLessThanPrivate(source, threshold);
    }

    public static bool ElementsCountLessThan(this JsonDocument source, int threshold)
        {
        return ElementsCountLessThanPrivate(source, threshold);
    }

    public static bool ElementsCountLessThan(this object source, int threshold)
        {
        return ElementsCountLessThanPrivate(source, threshold);
    }

    private static bool ElementsCountLessThanPrivate(object? __xmlSource, int threshold)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).Count() < threshold;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ElementsCountLessThan was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ElementsCountLessThan is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ElementsCountLessThan.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ElementsCountLessThan.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ElementsCountLessThan.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ElementsCountLessThan completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ElementsCountLessThan.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ElementsCountLessThan could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ElementsCountLessThan could not complete the requested XML operation.", exception);
        }
    }
}