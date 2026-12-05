using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ElementsTakeWhileExtensions
    {
    public static IEnumerable<XElement> ElementsTakeWhile(this XDocument source)
        {
        return ElementsTakeWhilePrivate(source);
    }

    public static IEnumerable<XElement> ElementsTakeWhile(this XElement source)
        {
        return ElementsTakeWhilePrivate(source);
    }

    public static IEnumerable<XElement> ElementsTakeWhile(this XNode source)
        {
        return ElementsTakeWhilePrivate(source);
    }

    public static IEnumerable<XElement> ElementsTakeWhile(this XContainer source)
        {
        return ElementsTakeWhilePrivate(source);
    }

    public static IEnumerable<XElement> ElementsTakeWhile(this XmlDocument source)
        {
        return ElementsTakeWhilePrivate(source);
    }

    public static IEnumerable<XElement> ElementsTakeWhile(this XmlElement source)
        {
        return ElementsTakeWhilePrivate(source);
    }

    public static IEnumerable<XElement> ElementsTakeWhile(this XmlNode source)
        {
        return ElementsTakeWhilePrivate(source);
    }

    public static IEnumerable<XElement> ElementsTakeWhile(this string source)
        {
        return ElementsTakeWhilePrivate(source);
    }

    public static IEnumerable<XElement> ElementsTakeWhile(this StringBuilder source)
        {
        return ElementsTakeWhilePrivate(source);
    }

    public static IEnumerable<XElement> ElementsTakeWhile(this char[] source)
        {
        return ElementsTakeWhilePrivate(source);
    }

    public static IEnumerable<XElement> ElementsTakeWhile(this byte[] source)
        {
        return ElementsTakeWhilePrivate(source);
    }

    public static IEnumerable<XElement> ElementsTakeWhile(this Stream source)
        {
        return ElementsTakeWhilePrivate(source);
    }

    public static IEnumerable<XElement> ElementsTakeWhile(this MemoryStream source)
        {
        return ElementsTakeWhilePrivate(source);
    }

    public static IEnumerable<XElement> ElementsTakeWhile(this TextReader source)
        {
        return ElementsTakeWhilePrivate(source);
    }

    public static IEnumerable<XElement> ElementsTakeWhile(this FileInfo source)
        {
        return ElementsTakeWhilePrivate(source);
    }

    public static IEnumerable<XElement> ElementsTakeWhile(this Uri source)
        {
        return ElementsTakeWhilePrivate(source);
    }

    public static IEnumerable<XElement> ElementsTakeWhile(this HttpResponseMessage source)
        {
        return ElementsTakeWhilePrivate(source);
    }

    public static IEnumerable<XElement> ElementsTakeWhile(this HttpContent source)
        {
        return ElementsTakeWhilePrivate(source);
    }

    public static IEnumerable<XElement> ElementsTakeWhile(this DirectoryInfo source)
        {
        return ElementsTakeWhilePrivate(source);
    }

    public static IEnumerable<XElement> ElementsTakeWhile(this JsonDocument source)
        {
        return ElementsTakeWhilePrivate(source);
    }

    public static IEnumerable<XElement> ElementsTakeWhile(this object source)
        {
        return ElementsTakeWhilePrivate(source);
    }

    private static IEnumerable<XElement> ElementsTakeWhilePrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ElementsTakeWhile was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ElementsTakeWhile is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ElementsTakeWhile.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ElementsTakeWhile.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ElementsTakeWhile.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ElementsTakeWhile completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ElementsTakeWhile.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ElementsTakeWhile could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ElementsTakeWhile could not complete the requested XML operation.", exception);
        }
    }
}