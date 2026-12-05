using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ElementsFirstOrDefaultExtensions
    {
    public static XElement? ElementsFirstOrDefault(this XDocument source)
        {
        return ElementsFirstOrDefaultPrivate(source);
    }

    public static XElement? ElementsFirstOrDefault(this XElement source)
        {
        return ElementsFirstOrDefaultPrivate(source);
    }

    public static XElement? ElementsFirstOrDefault(this XNode source)
        {
        return ElementsFirstOrDefaultPrivate(source);
    }

    public static XElement? ElementsFirstOrDefault(this XContainer source)
        {
        return ElementsFirstOrDefaultPrivate(source);
    }

    public static XElement? ElementsFirstOrDefault(this XmlDocument source)
        {
        return ElementsFirstOrDefaultPrivate(source);
    }

    public static XElement? ElementsFirstOrDefault(this XmlElement source)
        {
        return ElementsFirstOrDefaultPrivate(source);
    }

    public static XElement? ElementsFirstOrDefault(this XmlNode source)
        {
        return ElementsFirstOrDefaultPrivate(source);
    }

    public static XElement? ElementsFirstOrDefault(this string source)
        {
        return ElementsFirstOrDefaultPrivate(source);
    }

    public static XElement? ElementsFirstOrDefault(this StringBuilder source)
        {
        return ElementsFirstOrDefaultPrivate(source);
    }

    public static XElement? ElementsFirstOrDefault(this char[] source)
        {
        return ElementsFirstOrDefaultPrivate(source);
    }

    public static XElement? ElementsFirstOrDefault(this byte[] source)
        {
        return ElementsFirstOrDefaultPrivate(source);
    }

    public static XElement? ElementsFirstOrDefault(this Stream source)
        {
        return ElementsFirstOrDefaultPrivate(source);
    }

    public static XElement? ElementsFirstOrDefault(this MemoryStream source)
        {
        return ElementsFirstOrDefaultPrivate(source);
    }

    public static XElement? ElementsFirstOrDefault(this TextReader source)
        {
        return ElementsFirstOrDefaultPrivate(source);
    }

    public static XElement? ElementsFirstOrDefault(this FileInfo source)
        {
        return ElementsFirstOrDefaultPrivate(source);
    }

    public static XElement? ElementsFirstOrDefault(this Uri source)
        {
        return ElementsFirstOrDefaultPrivate(source);
    }

    public static XElement? ElementsFirstOrDefault(this HttpResponseMessage source)
        {
        return ElementsFirstOrDefaultPrivate(source);
    }

    public static XElement? ElementsFirstOrDefault(this HttpContent source)
        {
        return ElementsFirstOrDefaultPrivate(source);
    }

    public static XElement? ElementsFirstOrDefault(this DirectoryInfo source)
        {
        return ElementsFirstOrDefaultPrivate(source);
    }

    public static XElement? ElementsFirstOrDefault(this JsonDocument source)
        {
        return ElementsFirstOrDefaultPrivate(source);
    }

    public static XElement? ElementsFirstOrDefault(this object source)
        {
        return ElementsFirstOrDefaultPrivate(source);
    }

    private static XElement? ElementsFirstOrDefaultPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ElementsFirstOrDefault was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ElementsFirstOrDefault is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ElementsFirstOrDefault.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ElementsFirstOrDefault.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ElementsFirstOrDefault.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ElementsFirstOrDefault completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ElementsFirstOrDefault.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ElementsFirstOrDefault could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ElementsFirstOrDefault could not complete the requested XML operation.", exception);
        }
    }
}