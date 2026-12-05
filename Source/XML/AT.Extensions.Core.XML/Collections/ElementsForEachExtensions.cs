using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ElementsForEachExtensions
    {
    public static IEnumerable<XElement> ElementsForEach(this XDocument source)
        {
        return ElementsForEachPrivate(source);
    }

    public static IEnumerable<XElement> ElementsForEach(this XElement source)
        {
        return ElementsForEachPrivate(source);
    }

    public static IEnumerable<XElement> ElementsForEach(this XNode source)
        {
        return ElementsForEachPrivate(source);
    }

    public static IEnumerable<XElement> ElementsForEach(this XContainer source)
        {
        return ElementsForEachPrivate(source);
    }

    public static IEnumerable<XElement> ElementsForEach(this XmlDocument source)
        {
        return ElementsForEachPrivate(source);
    }

    public static IEnumerable<XElement> ElementsForEach(this XmlElement source)
        {
        return ElementsForEachPrivate(source);
    }

    public static IEnumerable<XElement> ElementsForEach(this XmlNode source)
        {
        return ElementsForEachPrivate(source);
    }

    public static IEnumerable<XElement> ElementsForEach(this string source)
        {
        return ElementsForEachPrivate(source);
    }

    public static IEnumerable<XElement> ElementsForEach(this StringBuilder source)
        {
        return ElementsForEachPrivate(source);
    }

    public static IEnumerable<XElement> ElementsForEach(this char[] source)
        {
        return ElementsForEachPrivate(source);
    }

    public static IEnumerable<XElement> ElementsForEach(this byte[] source)
        {
        return ElementsForEachPrivate(source);
    }

    public static IEnumerable<XElement> ElementsForEach(this Stream source)
        {
        return ElementsForEachPrivate(source);
    }

    public static IEnumerable<XElement> ElementsForEach(this MemoryStream source)
        {
        return ElementsForEachPrivate(source);
    }

    public static IEnumerable<XElement> ElementsForEach(this TextReader source)
        {
        return ElementsForEachPrivate(source);
    }

    public static IEnumerable<XElement> ElementsForEach(this FileInfo source)
        {
        return ElementsForEachPrivate(source);
    }

    public static IEnumerable<XElement> ElementsForEach(this Uri source)
        {
        return ElementsForEachPrivate(source);
    }

    public static IEnumerable<XElement> ElementsForEach(this HttpResponseMessage source)
        {
        return ElementsForEachPrivate(source);
    }

    public static IEnumerable<XElement> ElementsForEach(this HttpContent source)
        {
        return ElementsForEachPrivate(source);
    }

    public static IEnumerable<XElement> ElementsForEach(this DirectoryInfo source)
        {
        return ElementsForEachPrivate(source);
    }

    public static IEnumerable<XElement> ElementsForEach(this JsonDocument source)
        {
        return ElementsForEachPrivate(source);
    }

    public static IEnumerable<XElement> ElementsForEach(this object source)
        {
        return ElementsForEachPrivate(source);
    }

    private static IEnumerable<XElement> ElementsForEachPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ElementsForEach was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ElementsForEach is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ElementsForEach.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ElementsForEach.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ElementsForEach.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ElementsForEach completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ElementsForEach.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ElementsForEach could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ElementsForEach could not complete the requested XML operation.", exception);
        }
    }
}