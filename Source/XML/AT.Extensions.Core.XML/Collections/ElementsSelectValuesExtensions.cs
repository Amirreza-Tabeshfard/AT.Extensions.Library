using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ElementsSelectValuesExtensions
    {
    public static IEnumerable<string> ElementsSelectValues(this XDocument source)
        {
        return ElementsSelectValuesPrivate(source);
    }

    public static IEnumerable<string> ElementsSelectValues(this XElement source)
        {
        return ElementsSelectValuesPrivate(source);
    }

    public static IEnumerable<string> ElementsSelectValues(this XNode source)
        {
        return ElementsSelectValuesPrivate(source);
    }

    public static IEnumerable<string> ElementsSelectValues(this XContainer source)
        {
        return ElementsSelectValuesPrivate(source);
    }

    public static IEnumerable<string> ElementsSelectValues(this XmlDocument source)
        {
        return ElementsSelectValuesPrivate(source);
    }

    public static IEnumerable<string> ElementsSelectValues(this XmlElement source)
        {
        return ElementsSelectValuesPrivate(source);
    }

    public static IEnumerable<string> ElementsSelectValues(this XmlNode source)
        {
        return ElementsSelectValuesPrivate(source);
    }

    public static IEnumerable<string> ElementsSelectValues(this string source)
        {
        return ElementsSelectValuesPrivate(source);
    }

    public static IEnumerable<string> ElementsSelectValues(this StringBuilder source)
        {
        return ElementsSelectValuesPrivate(source);
    }

    public static IEnumerable<string> ElementsSelectValues(this char[] source)
        {
        return ElementsSelectValuesPrivate(source);
    }

    public static IEnumerable<string> ElementsSelectValues(this byte[] source)
        {
        return ElementsSelectValuesPrivate(source);
    }

    public static IEnumerable<string> ElementsSelectValues(this Stream source)
        {
        return ElementsSelectValuesPrivate(source);
    }

    public static IEnumerable<string> ElementsSelectValues(this MemoryStream source)
        {
        return ElementsSelectValuesPrivate(source);
    }

    public static IEnumerable<string> ElementsSelectValues(this TextReader source)
        {
        return ElementsSelectValuesPrivate(source);
    }

    public static IEnumerable<string> ElementsSelectValues(this FileInfo source)
        {
        return ElementsSelectValuesPrivate(source);
    }

    public static IEnumerable<string> ElementsSelectValues(this Uri source)
        {
        return ElementsSelectValuesPrivate(source);
    }

    public static IEnumerable<string> ElementsSelectValues(this HttpResponseMessage source)
        {
        return ElementsSelectValuesPrivate(source);
    }

    public static IEnumerable<string> ElementsSelectValues(this HttpContent source)
        {
        return ElementsSelectValuesPrivate(source);
    }

    public static IEnumerable<string> ElementsSelectValues(this DirectoryInfo source)
        {
        return ElementsSelectValuesPrivate(source);
    }

    public static IEnumerable<string> ElementsSelectValues(this JsonDocument source)
        {
        return ElementsSelectValuesPrivate(source);
    }

    public static IEnumerable<string> ElementsSelectValues(this object source)
        {
        return ElementsSelectValuesPrivate(source);
    }

    private static IEnumerable<string> ElementsSelectValuesPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).Select(__LocalFunction0);

            String __LocalFunction0(XElement e)
                {
            return e.Value;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ElementsSelectValues was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ElementsSelectValues is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ElementsSelectValues.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ElementsSelectValues.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ElementsSelectValues.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ElementsSelectValues completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ElementsSelectValues.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ElementsSelectValues could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ElementsSelectValues could not complete the requested XML operation.", exception);
        }
    }
}