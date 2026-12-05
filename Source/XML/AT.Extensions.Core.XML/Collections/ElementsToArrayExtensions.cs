using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ElementsToArrayExtensions
    {
    public static XElement[] ElementsToArray(this XDocument source)
        {
        return ElementsToArrayPrivate(source);
    }

    public static XElement[] ElementsToArray(this XElement source)
        {
        return ElementsToArrayPrivate(source);
    }

    public static XElement[] ElementsToArray(this XNode source)
        {
        return ElementsToArrayPrivate(source);
    }

    public static XElement[] ElementsToArray(this XContainer source)
        {
        return ElementsToArrayPrivate(source);
    }

    public static XElement[] ElementsToArray(this XmlDocument source)
        {
        return ElementsToArrayPrivate(source);
    }

    public static XElement[] ElementsToArray(this XmlElement source)
        {
        return ElementsToArrayPrivate(source);
    }

    public static XElement[] ElementsToArray(this XmlNode source)
        {
        return ElementsToArrayPrivate(source);
    }

    public static XElement[] ElementsToArray(this string source)
        {
        return ElementsToArrayPrivate(source);
    }

    public static XElement[] ElementsToArray(this StringBuilder source)
        {
        return ElementsToArrayPrivate(source);
    }

    public static XElement[] ElementsToArray(this char[] source)
        {
        return ElementsToArrayPrivate(source);
    }

    public static XElement[] ElementsToArray(this byte[] source)
        {
        return ElementsToArrayPrivate(source);
    }

    public static XElement[] ElementsToArray(this Stream source)
        {
        return ElementsToArrayPrivate(source);
    }

    public static XElement[] ElementsToArray(this MemoryStream source)
        {
        return ElementsToArrayPrivate(source);
    }

    public static XElement[] ElementsToArray(this TextReader source)
        {
        return ElementsToArrayPrivate(source);
    }

    public static XElement[] ElementsToArray(this FileInfo source)
        {
        return ElementsToArrayPrivate(source);
    }

    public static XElement[] ElementsToArray(this Uri source)
        {
        return ElementsToArrayPrivate(source);
    }

    public static XElement[] ElementsToArray(this HttpResponseMessage source)
        {
        return ElementsToArrayPrivate(source);
    }

    public static XElement[] ElementsToArray(this HttpContent source)
        {
        return ElementsToArrayPrivate(source);
    }

    public static XElement[] ElementsToArray(this DirectoryInfo source)
        {
        return ElementsToArrayPrivate(source);
    }

    public static XElement[] ElementsToArray(this JsonDocument source)
        {
        return ElementsToArrayPrivate(source);
    }

    public static XElement[] ElementsToArray(this object source)
        {
        return ElementsToArrayPrivate(source);
    }

    private static XElement[] ElementsToArrayPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).ToArray();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ElementsToArray was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ElementsToArray is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ElementsToArray.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ElementsToArray.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ElementsToArray.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ElementsToArray completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ElementsToArray.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ElementsToArray could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ElementsToArray could not complete the requested XML operation.", exception);
        }
    }
}