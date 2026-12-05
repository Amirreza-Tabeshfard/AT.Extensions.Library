using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ElementsFirstOrThrowExtensions
    {
    public static XElement ElementsFirstOrThrow(this XDocument source)
        {
        return ElementsFirstOrThrowPrivate(source);
    }

    public static XElement ElementsFirstOrThrow(this XElement source)
        {
        return ElementsFirstOrThrowPrivate(source);
    }

    public static XElement ElementsFirstOrThrow(this XNode source)
        {
        return ElementsFirstOrThrowPrivate(source);
    }

    public static XElement ElementsFirstOrThrow(this XContainer source)
        {
        return ElementsFirstOrThrowPrivate(source);
    }

    public static XElement ElementsFirstOrThrow(this XmlDocument source)
        {
        return ElementsFirstOrThrowPrivate(source);
    }

    public static XElement ElementsFirstOrThrow(this XmlElement source)
        {
        return ElementsFirstOrThrowPrivate(source);
    }

    public static XElement ElementsFirstOrThrow(this XmlNode source)
        {
        return ElementsFirstOrThrowPrivate(source);
    }

    public static XElement ElementsFirstOrThrow(this string source)
        {
        return ElementsFirstOrThrowPrivate(source);
    }

    public static XElement ElementsFirstOrThrow(this StringBuilder source)
        {
        return ElementsFirstOrThrowPrivate(source);
    }

    public static XElement ElementsFirstOrThrow(this char[] source)
        {
        return ElementsFirstOrThrowPrivate(source);
    }

    public static XElement ElementsFirstOrThrow(this byte[] source)
        {
        return ElementsFirstOrThrowPrivate(source);
    }

    public static XElement ElementsFirstOrThrow(this Stream source)
        {
        return ElementsFirstOrThrowPrivate(source);
    }

    public static XElement ElementsFirstOrThrow(this MemoryStream source)
        {
        return ElementsFirstOrThrowPrivate(source);
    }

    public static XElement ElementsFirstOrThrow(this TextReader source)
        {
        return ElementsFirstOrThrowPrivate(source);
    }

    public static XElement ElementsFirstOrThrow(this FileInfo source)
        {
        return ElementsFirstOrThrowPrivate(source);
    }

    public static XElement ElementsFirstOrThrow(this Uri source)
        {
        return ElementsFirstOrThrowPrivate(source);
    }

    public static XElement ElementsFirstOrThrow(this HttpResponseMessage source)
        {
        return ElementsFirstOrThrowPrivate(source);
    }

    public static XElement ElementsFirstOrThrow(this HttpContent source)
        {
        return ElementsFirstOrThrowPrivate(source);
    }

    public static XElement ElementsFirstOrThrow(this DirectoryInfo source)
        {
        return ElementsFirstOrThrowPrivate(source);
    }

    public static XElement ElementsFirstOrThrow(this JsonDocument source)
        {
        return ElementsFirstOrThrowPrivate(source);
    }

    public static XElement ElementsFirstOrThrow(this object source)
        {
        return ElementsFirstOrThrowPrivate(source);
    }

    private static XElement ElementsFirstOrThrowPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ElementsFirstOrThrow was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ElementsFirstOrThrow is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ElementsFirstOrThrow.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ElementsFirstOrThrow.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ElementsFirstOrThrow.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ElementsFirstOrThrow completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ElementsFirstOrThrow.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ElementsFirstOrThrow could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ElementsFirstOrThrow could not complete the requested XML operation.", exception);
        }
    }
}