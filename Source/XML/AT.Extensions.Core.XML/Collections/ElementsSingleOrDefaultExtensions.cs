using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ElementsSingleOrDefaultExtensions
    {
    public static XElement? ElementsSingleOrDefault(this XDocument source)
        {
        return ElementsSingleOrDefaultPrivate(source);
    }

    public static XElement? ElementsSingleOrDefault(this XElement source)
        {
        return ElementsSingleOrDefaultPrivate(source);
    }

    public static XElement? ElementsSingleOrDefault(this XNode source)
        {
        return ElementsSingleOrDefaultPrivate(source);
    }

    public static XElement? ElementsSingleOrDefault(this XContainer source)
        {
        return ElementsSingleOrDefaultPrivate(source);
    }

    public static XElement? ElementsSingleOrDefault(this XmlDocument source)
        {
        return ElementsSingleOrDefaultPrivate(source);
    }

    public static XElement? ElementsSingleOrDefault(this XmlElement source)
        {
        return ElementsSingleOrDefaultPrivate(source);
    }

    public static XElement? ElementsSingleOrDefault(this XmlNode source)
        {
        return ElementsSingleOrDefaultPrivate(source);
    }

    public static XElement? ElementsSingleOrDefault(this string source)
        {
        return ElementsSingleOrDefaultPrivate(source);
    }

    public static XElement? ElementsSingleOrDefault(this StringBuilder source)
        {
        return ElementsSingleOrDefaultPrivate(source);
    }

    public static XElement? ElementsSingleOrDefault(this char[] source)
        {
        return ElementsSingleOrDefaultPrivate(source);
    }

    public static XElement? ElementsSingleOrDefault(this byte[] source)
        {
        return ElementsSingleOrDefaultPrivate(source);
    }

    public static XElement? ElementsSingleOrDefault(this Stream source)
        {
        return ElementsSingleOrDefaultPrivate(source);
    }

    public static XElement? ElementsSingleOrDefault(this MemoryStream source)
        {
        return ElementsSingleOrDefaultPrivate(source);
    }

    public static XElement? ElementsSingleOrDefault(this TextReader source)
        {
        return ElementsSingleOrDefaultPrivate(source);
    }

    public static XElement? ElementsSingleOrDefault(this FileInfo source)
        {
        return ElementsSingleOrDefaultPrivate(source);
    }

    public static XElement? ElementsSingleOrDefault(this Uri source)
        {
        return ElementsSingleOrDefaultPrivate(source);
    }

    public static XElement? ElementsSingleOrDefault(this HttpResponseMessage source)
        {
        return ElementsSingleOrDefaultPrivate(source);
    }

    public static XElement? ElementsSingleOrDefault(this HttpContent source)
        {
        return ElementsSingleOrDefaultPrivate(source);
    }

    public static XElement? ElementsSingleOrDefault(this DirectoryInfo source)
        {
        return ElementsSingleOrDefaultPrivate(source);
    }

    public static XElement? ElementsSingleOrDefault(this JsonDocument source)
        {
        return ElementsSingleOrDefaultPrivate(source);
    }

    public static XElement? ElementsSingleOrDefault(this object source)
        {
        return ElementsSingleOrDefaultPrivate(source);
    }

    private static XElement? ElementsSingleOrDefaultPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).FirstOrDefault();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ElementsSingleOrDefault was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ElementsSingleOrDefault is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ElementsSingleOrDefault.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ElementsSingleOrDefault.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ElementsSingleOrDefault.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ElementsSingleOrDefault completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ElementsSingleOrDefault.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ElementsSingleOrDefault could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ElementsSingleOrDefault could not complete the requested XML operation.", exception);
        }
    }
}