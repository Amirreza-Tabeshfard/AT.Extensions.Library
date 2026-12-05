using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ElementsLastOrDefaultExtensions
    {
    public static XElement? ElementsLastOrDefault(this XDocument source)
        {
        return ElementsLastOrDefaultPrivate(source);
    }

    public static XElement? ElementsLastOrDefault(this XElement source)
        {
        return ElementsLastOrDefaultPrivate(source);
    }

    public static XElement? ElementsLastOrDefault(this XNode source)
        {
        return ElementsLastOrDefaultPrivate(source);
    }

    public static XElement? ElementsLastOrDefault(this XContainer source)
        {
        return ElementsLastOrDefaultPrivate(source);
    }

    public static XElement? ElementsLastOrDefault(this XmlDocument source)
        {
        return ElementsLastOrDefaultPrivate(source);
    }

    public static XElement? ElementsLastOrDefault(this XmlElement source)
        {
        return ElementsLastOrDefaultPrivate(source);
    }

    public static XElement? ElementsLastOrDefault(this XmlNode source)
        {
        return ElementsLastOrDefaultPrivate(source);
    }

    public static XElement? ElementsLastOrDefault(this string source)
        {
        return ElementsLastOrDefaultPrivate(source);
    }

    public static XElement? ElementsLastOrDefault(this StringBuilder source)
        {
        return ElementsLastOrDefaultPrivate(source);
    }

    public static XElement? ElementsLastOrDefault(this char[] source)
        {
        return ElementsLastOrDefaultPrivate(source);
    }

    public static XElement? ElementsLastOrDefault(this byte[] source)
        {
        return ElementsLastOrDefaultPrivate(source);
    }

    public static XElement? ElementsLastOrDefault(this Stream source)
        {
        return ElementsLastOrDefaultPrivate(source);
    }

    public static XElement? ElementsLastOrDefault(this MemoryStream source)
        {
        return ElementsLastOrDefaultPrivate(source);
    }

    public static XElement? ElementsLastOrDefault(this TextReader source)
        {
        return ElementsLastOrDefaultPrivate(source);
    }

    public static XElement? ElementsLastOrDefault(this FileInfo source)
        {
        return ElementsLastOrDefaultPrivate(source);
    }

    public static XElement? ElementsLastOrDefault(this Uri source)
        {
        return ElementsLastOrDefaultPrivate(source);
    }

    public static XElement? ElementsLastOrDefault(this HttpResponseMessage source)
        {
        return ElementsLastOrDefaultPrivate(source);
    }

    public static XElement? ElementsLastOrDefault(this HttpContent source)
        {
        return ElementsLastOrDefaultPrivate(source);
    }

    public static XElement? ElementsLastOrDefault(this DirectoryInfo source)
        {
        return ElementsLastOrDefaultPrivate(source);
    }

    public static XElement? ElementsLastOrDefault(this JsonDocument source)
        {
        return ElementsLastOrDefaultPrivate(source);
    }

    public static XElement? ElementsLastOrDefault(this object source)
        {
        return ElementsLastOrDefaultPrivate(source);
    }

    private static XElement? ElementsLastOrDefaultPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).LastOrDefault();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ElementsLastOrDefault was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ElementsLastOrDefault is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ElementsLastOrDefault.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ElementsLastOrDefault.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ElementsLastOrDefault.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ElementsLastOrDefault completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ElementsLastOrDefault.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ElementsLastOrDefault could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ElementsLastOrDefault could not complete the requested XML operation.", exception);
        }
    }
}