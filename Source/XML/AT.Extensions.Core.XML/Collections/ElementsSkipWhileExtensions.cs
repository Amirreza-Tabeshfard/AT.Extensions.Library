using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ElementsSkipWhileExtensions
    {
    public static IEnumerable<XElement> ElementsSkipWhile(this XDocument source)
        {
        return ElementsSkipWhilePrivate(source);
    }

    public static IEnumerable<XElement> ElementsSkipWhile(this XElement source)
        {
        return ElementsSkipWhilePrivate(source);
    }

    public static IEnumerable<XElement> ElementsSkipWhile(this XNode source)
        {
        return ElementsSkipWhilePrivate(source);
    }

    public static IEnumerable<XElement> ElementsSkipWhile(this XContainer source)
        {
        return ElementsSkipWhilePrivate(source);
    }

    public static IEnumerable<XElement> ElementsSkipWhile(this XmlDocument source)
        {
        return ElementsSkipWhilePrivate(source);
    }

    public static IEnumerable<XElement> ElementsSkipWhile(this XmlElement source)
        {
        return ElementsSkipWhilePrivate(source);
    }

    public static IEnumerable<XElement> ElementsSkipWhile(this XmlNode source)
        {
        return ElementsSkipWhilePrivate(source);
    }

    public static IEnumerable<XElement> ElementsSkipWhile(this string source)
        {
        return ElementsSkipWhilePrivate(source);
    }

    public static IEnumerable<XElement> ElementsSkipWhile(this StringBuilder source)
        {
        return ElementsSkipWhilePrivate(source);
    }

    public static IEnumerable<XElement> ElementsSkipWhile(this char[] source)
        {
        return ElementsSkipWhilePrivate(source);
    }

    public static IEnumerable<XElement> ElementsSkipWhile(this byte[] source)
        {
        return ElementsSkipWhilePrivate(source);
    }

    public static IEnumerable<XElement> ElementsSkipWhile(this Stream source)
        {
        return ElementsSkipWhilePrivate(source);
    }

    public static IEnumerable<XElement> ElementsSkipWhile(this MemoryStream source)
        {
        return ElementsSkipWhilePrivate(source);
    }

    public static IEnumerable<XElement> ElementsSkipWhile(this TextReader source)
        {
        return ElementsSkipWhilePrivate(source);
    }

    public static IEnumerable<XElement> ElementsSkipWhile(this FileInfo source)
        {
        return ElementsSkipWhilePrivate(source);
    }

    public static IEnumerable<XElement> ElementsSkipWhile(this Uri source)
        {
        return ElementsSkipWhilePrivate(source);
    }

    public static IEnumerable<XElement> ElementsSkipWhile(this HttpResponseMessage source)
        {
        return ElementsSkipWhilePrivate(source);
    }

    public static IEnumerable<XElement> ElementsSkipWhile(this HttpContent source)
        {
        return ElementsSkipWhilePrivate(source);
    }

    public static IEnumerable<XElement> ElementsSkipWhile(this DirectoryInfo source)
        {
        return ElementsSkipWhilePrivate(source);
    }

    public static IEnumerable<XElement> ElementsSkipWhile(this JsonDocument source)
        {
        return ElementsSkipWhilePrivate(source);
    }

    public static IEnumerable<XElement> ElementsSkipWhile(this object source)
        {
        return ElementsSkipWhilePrivate(source);
    }

    private static IEnumerable<XElement> ElementsSkipWhilePrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ElementsSkipWhile was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ElementsSkipWhile is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ElementsSkipWhile.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ElementsSkipWhile.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ElementsSkipWhile.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ElementsSkipWhile completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ElementsSkipWhile.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ElementsSkipWhile could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ElementsSkipWhile could not complete the requested XML operation.", exception);
        }
    }
}