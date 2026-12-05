using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ElementsLastOrThrowExtensions
    {
    public static XElement ElementsLastOrThrow(this XDocument source)
        {
        return ElementsLastOrThrowPrivate(source);
    }

    public static XElement ElementsLastOrThrow(this XElement source)
        {
        return ElementsLastOrThrowPrivate(source);
    }

    public static XElement ElementsLastOrThrow(this XNode source)
        {
        return ElementsLastOrThrowPrivate(source);
    }

    public static XElement ElementsLastOrThrow(this XContainer source)
        {
        return ElementsLastOrThrowPrivate(source);
    }

    public static XElement ElementsLastOrThrow(this XmlDocument source)
        {
        return ElementsLastOrThrowPrivate(source);
    }

    public static XElement ElementsLastOrThrow(this XmlElement source)
        {
        return ElementsLastOrThrowPrivate(source);
    }

    public static XElement ElementsLastOrThrow(this XmlNode source)
        {
        return ElementsLastOrThrowPrivate(source);
    }

    public static XElement ElementsLastOrThrow(this string source)
        {
        return ElementsLastOrThrowPrivate(source);
    }

    public static XElement ElementsLastOrThrow(this StringBuilder source)
        {
        return ElementsLastOrThrowPrivate(source);
    }

    public static XElement ElementsLastOrThrow(this char[] source)
        {
        return ElementsLastOrThrowPrivate(source);
    }

    public static XElement ElementsLastOrThrow(this byte[] source)
        {
        return ElementsLastOrThrowPrivate(source);
    }

    public static XElement ElementsLastOrThrow(this Stream source)
        {
        return ElementsLastOrThrowPrivate(source);
    }

    public static XElement ElementsLastOrThrow(this MemoryStream source)
        {
        return ElementsLastOrThrowPrivate(source);
    }

    public static XElement ElementsLastOrThrow(this TextReader source)
        {
        return ElementsLastOrThrowPrivate(source);
    }

    public static XElement ElementsLastOrThrow(this FileInfo source)
        {
        return ElementsLastOrThrowPrivate(source);
    }

    public static XElement ElementsLastOrThrow(this Uri source)
        {
        return ElementsLastOrThrowPrivate(source);
    }

    public static XElement ElementsLastOrThrow(this HttpResponseMessage source)
        {
        return ElementsLastOrThrowPrivate(source);
    }

    public static XElement ElementsLastOrThrow(this HttpContent source)
        {
        return ElementsLastOrThrowPrivate(source);
    }

    public static XElement ElementsLastOrThrow(this DirectoryInfo source)
        {
        return ElementsLastOrThrowPrivate(source);
    }

    public static XElement ElementsLastOrThrow(this JsonDocument source)
        {
        return ElementsLastOrThrowPrivate(source);
    }

    public static XElement ElementsLastOrThrow(this object source)
        {
        return ElementsLastOrThrowPrivate(source);
    }

    private static XElement ElementsLastOrThrowPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).LastOrDefault() ?? throw new InvalidOperationException("No matching XML element was found.");

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ElementsLastOrThrow was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ElementsLastOrThrow is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ElementsLastOrThrow.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ElementsLastOrThrow.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ElementsLastOrThrow.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ElementsLastOrThrow completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ElementsLastOrThrow.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ElementsLastOrThrow could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ElementsLastOrThrow could not complete the requested XML operation.", exception);
        }
    }
}