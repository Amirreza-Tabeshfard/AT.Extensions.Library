using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ElementsSingleOrThrowExtensions
    {
    public static XElement ElementsSingleOrThrow(this XDocument source)
        {
        return ElementsSingleOrThrowPrivate(source);
    }

    public static XElement ElementsSingleOrThrow(this XElement source)
        {
        return ElementsSingleOrThrowPrivate(source);
    }

    public static XElement ElementsSingleOrThrow(this XNode source)
        {
        return ElementsSingleOrThrowPrivate(source);
    }

    public static XElement ElementsSingleOrThrow(this XContainer source)
        {
        return ElementsSingleOrThrowPrivate(source);
    }

    public static XElement ElementsSingleOrThrow(this XmlDocument source)
        {
        return ElementsSingleOrThrowPrivate(source);
    }

    public static XElement ElementsSingleOrThrow(this XmlElement source)
        {
        return ElementsSingleOrThrowPrivate(source);
    }

    public static XElement ElementsSingleOrThrow(this XmlNode source)
        {
        return ElementsSingleOrThrowPrivate(source);
    }

    public static XElement ElementsSingleOrThrow(this string source)
        {
        return ElementsSingleOrThrowPrivate(source);
    }

    public static XElement ElementsSingleOrThrow(this StringBuilder source)
        {
        return ElementsSingleOrThrowPrivate(source);
    }

    public static XElement ElementsSingleOrThrow(this char[] source)
        {
        return ElementsSingleOrThrowPrivate(source);
    }

    public static XElement ElementsSingleOrThrow(this byte[] source)
        {
        return ElementsSingleOrThrowPrivate(source);
    }

    public static XElement ElementsSingleOrThrow(this Stream source)
        {
        return ElementsSingleOrThrowPrivate(source);
    }

    public static XElement ElementsSingleOrThrow(this MemoryStream source)
        {
        return ElementsSingleOrThrowPrivate(source);
    }

    public static XElement ElementsSingleOrThrow(this TextReader source)
        {
        return ElementsSingleOrThrowPrivate(source);
    }

    public static XElement ElementsSingleOrThrow(this FileInfo source)
        {
        return ElementsSingleOrThrowPrivate(source);
    }

    public static XElement ElementsSingleOrThrow(this Uri source)
        {
        return ElementsSingleOrThrowPrivate(source);
    }

    public static XElement ElementsSingleOrThrow(this HttpResponseMessage source)
        {
        return ElementsSingleOrThrowPrivate(source);
    }

    public static XElement ElementsSingleOrThrow(this HttpContent source)
        {
        return ElementsSingleOrThrowPrivate(source);
    }

    public static XElement ElementsSingleOrThrow(this DirectoryInfo source)
        {
        return ElementsSingleOrThrowPrivate(source);
    }

    public static XElement ElementsSingleOrThrow(this JsonDocument source)
        {
        return ElementsSingleOrThrowPrivate(source);
    }

    public static XElement ElementsSingleOrThrow(this object source)
        {
        return ElementsSingleOrThrowPrivate(source);
    }

    private static XElement ElementsSingleOrThrowPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).FirstOrDefault() ?? throw new InvalidOperationException("No matching XML element was found.");

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ElementsSingleOrThrow was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ElementsSingleOrThrow is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ElementsSingleOrThrow.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ElementsSingleOrThrow.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ElementsSingleOrThrow.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ElementsSingleOrThrow completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ElementsSingleOrThrow.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ElementsSingleOrThrow could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ElementsSingleOrThrow could not complete the requested XML operation.", exception);
        }
    }
}