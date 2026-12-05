using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ElementAtOrThrowExtensions
    {
    public static XElement ElementAtOrThrow(this XDocument source, int index)
        {
        return ElementAtOrThrowPrivate(source, index);
    }

    public static XElement ElementAtOrThrow(this XElement source, int index)
        {
        return ElementAtOrThrowPrivate(source, index);
    }

    public static XElement ElementAtOrThrow(this XNode source, int index)
        {
        return ElementAtOrThrowPrivate(source, index);
    }

    public static XElement ElementAtOrThrow(this XContainer source, int index)
        {
        return ElementAtOrThrowPrivate(source, index);
    }

    public static XElement ElementAtOrThrow(this XmlDocument source, int index)
        {
        return ElementAtOrThrowPrivate(source, index);
    }

    public static XElement ElementAtOrThrow(this XmlElement source, int index)
        {
        return ElementAtOrThrowPrivate(source, index);
    }

    public static XElement ElementAtOrThrow(this XmlNode source, int index)
        {
        return ElementAtOrThrowPrivate(source, index);
    }

    public static XElement ElementAtOrThrow(this string source, int index)
        {
        return ElementAtOrThrowPrivate(source, index);
    }

    public static XElement ElementAtOrThrow(this StringBuilder source, int index)
        {
        return ElementAtOrThrowPrivate(source, index);
    }

    public static XElement ElementAtOrThrow(this char[] source, int index)
        {
        return ElementAtOrThrowPrivate(source, index);
    }

    public static XElement ElementAtOrThrow(this byte[] source, int index)
        {
        return ElementAtOrThrowPrivate(source, index);
    }

    public static XElement ElementAtOrThrow(this Stream source, int index)
        {
        return ElementAtOrThrowPrivate(source, index);
    }

    public static XElement ElementAtOrThrow(this MemoryStream source, int index)
        {
        return ElementAtOrThrowPrivate(source, index);
    }

    public static XElement ElementAtOrThrow(this TextReader source, int index)
        {
        return ElementAtOrThrowPrivate(source, index);
    }

    public static XElement ElementAtOrThrow(this FileInfo source, int index)
        {
        return ElementAtOrThrowPrivate(source, index);
    }

    public static XElement ElementAtOrThrow(this Uri source, int index)
        {
        return ElementAtOrThrowPrivate(source, index);
    }

    public static XElement ElementAtOrThrow(this HttpResponseMessage source, int index)
        {
        return ElementAtOrThrowPrivate(source, index);
    }

    public static XElement ElementAtOrThrow(this HttpContent source, int index)
        {
        return ElementAtOrThrowPrivate(source, index);
    }

    public static XElement ElementAtOrThrow(this DirectoryInfo source, int index)
        {
        return ElementAtOrThrowPrivate(source, index);
    }

    public static XElement ElementAtOrThrow(this JsonDocument source, int index)
        {
        return ElementAtOrThrowPrivate(source, index);
    }

    public static XElement ElementAtOrThrow(this object source, int index)
        {
        return ElementAtOrThrowPrivate(source, index);
    }

    private static XElement ElementAtOrThrowPrivate(object? __xmlSource, int index)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).ElementAtOrDefault(index) ?? throw new InvalidOperationException("No matching XML element was found.");

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ElementAtOrThrow was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ElementAtOrThrow is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ElementAtOrThrow.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ElementAtOrThrow.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ElementAtOrThrow.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ElementAtOrThrow completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ElementAtOrThrow.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ElementAtOrThrow could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ElementAtOrThrow could not complete the requested XML operation.", exception);
        }
    }
}