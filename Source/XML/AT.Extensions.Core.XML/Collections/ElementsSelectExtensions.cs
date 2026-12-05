using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ElementsSelectExtensions
    {
    public static IEnumerable<XElement> ElementsSelect(this XDocument source)
        {
        return ElementsSelectPrivate(source);
    }

    public static IEnumerable<XElement> ElementsSelect(this XElement source)
        {
        return ElementsSelectPrivate(source);
    }

    public static IEnumerable<XElement> ElementsSelect(this XNode source)
        {
        return ElementsSelectPrivate(source);
    }

    public static IEnumerable<XElement> ElementsSelect(this XContainer source)
        {
        return ElementsSelectPrivate(source);
    }

    public static IEnumerable<XElement> ElementsSelect(this XmlDocument source)
        {
        return ElementsSelectPrivate(source);
    }

    public static IEnumerable<XElement> ElementsSelect(this XmlElement source)
        {
        return ElementsSelectPrivate(source);
    }

    public static IEnumerable<XElement> ElementsSelect(this XmlNode source)
        {
        return ElementsSelectPrivate(source);
    }

    public static IEnumerable<XElement> ElementsSelect(this string source)
        {
        return ElementsSelectPrivate(source);
    }

    public static IEnumerable<XElement> ElementsSelect(this StringBuilder source)
        {
        return ElementsSelectPrivate(source);
    }

    public static IEnumerable<XElement> ElementsSelect(this char[] source)
        {
        return ElementsSelectPrivate(source);
    }

    public static IEnumerable<XElement> ElementsSelect(this byte[] source)
        {
        return ElementsSelectPrivate(source);
    }

    public static IEnumerable<XElement> ElementsSelect(this Stream source)
        {
        return ElementsSelectPrivate(source);
    }

    public static IEnumerable<XElement> ElementsSelect(this MemoryStream source)
        {
        return ElementsSelectPrivate(source);
    }

    public static IEnumerable<XElement> ElementsSelect(this TextReader source)
        {
        return ElementsSelectPrivate(source);
    }

    public static IEnumerable<XElement> ElementsSelect(this FileInfo source)
        {
        return ElementsSelectPrivate(source);
    }

    public static IEnumerable<XElement> ElementsSelect(this Uri source)
        {
        return ElementsSelectPrivate(source);
    }

    public static IEnumerable<XElement> ElementsSelect(this HttpResponseMessage source)
        {
        return ElementsSelectPrivate(source);
    }

    public static IEnumerable<XElement> ElementsSelect(this HttpContent source)
        {
        return ElementsSelectPrivate(source);
    }

    public static IEnumerable<XElement> ElementsSelect(this DirectoryInfo source)
        {
        return ElementsSelectPrivate(source);
    }

    public static IEnumerable<XElement> ElementsSelect(this JsonDocument source)
        {
        return ElementsSelectPrivate(source);
    }

    public static IEnumerable<XElement> ElementsSelect(this object source)
        {
        return ElementsSelectPrivate(source);
    }

    private static IEnumerable<XElement> ElementsSelectPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ElementsSelect was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ElementsSelect is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ElementsSelect.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ElementsSelect.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ElementsSelect.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ElementsSelect completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ElementsSelect.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ElementsSelect could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ElementsSelect could not complete the requested XML operation.", exception);
        }
    }
}