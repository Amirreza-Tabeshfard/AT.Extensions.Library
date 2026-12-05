using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ElementsSumByAttributeExtensions
    {
    public static IEnumerable<XElement> ElementsSumByAttribute(this XDocument source, string attributeName)
        {
        return ElementsSumByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> ElementsSumByAttribute(this XElement source, string attributeName)
        {
        return ElementsSumByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> ElementsSumByAttribute(this XNode source, string attributeName)
        {
        return ElementsSumByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> ElementsSumByAttribute(this XContainer source, string attributeName)
        {
        return ElementsSumByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> ElementsSumByAttribute(this XmlDocument source, string attributeName)
        {
        return ElementsSumByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> ElementsSumByAttribute(this XmlElement source, string attributeName)
        {
        return ElementsSumByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> ElementsSumByAttribute(this XmlNode source, string attributeName)
        {
        return ElementsSumByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> ElementsSumByAttribute(this string source, string attributeName)
        {
        return ElementsSumByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> ElementsSumByAttribute(this StringBuilder source, string attributeName)
        {
        return ElementsSumByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> ElementsSumByAttribute(this char[] source, string attributeName)
        {
        return ElementsSumByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> ElementsSumByAttribute(this byte[] source, string attributeName)
        {
        return ElementsSumByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> ElementsSumByAttribute(this Stream source, string attributeName)
        {
        return ElementsSumByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> ElementsSumByAttribute(this MemoryStream source, string attributeName)
        {
        return ElementsSumByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> ElementsSumByAttribute(this TextReader source, string attributeName)
        {
        return ElementsSumByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> ElementsSumByAttribute(this FileInfo source, string attributeName)
        {
        return ElementsSumByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> ElementsSumByAttribute(this Uri source, string attributeName)
        {
        return ElementsSumByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> ElementsSumByAttribute(this HttpResponseMessage source, string attributeName)
        {
        return ElementsSumByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> ElementsSumByAttribute(this HttpContent source, string attributeName)
        {
        return ElementsSumByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> ElementsSumByAttribute(this DirectoryInfo source, string attributeName)
        {
        return ElementsSumByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> ElementsSumByAttribute(this JsonDocument source, string attributeName)
        {
        return ElementsSumByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<XElement> ElementsSumByAttribute(this object source, string attributeName)
        {
        return ElementsSumByAttributePrivate(source, attributeName);
    }

    private static IEnumerable<XElement> ElementsSumByAttributePrivate(object? __xmlSource, string attributeName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source) .Where(__LocalFunction0);

            Boolean __LocalFunction0(XElement e)
                {
            return e.Attribute(attributeName) is not null;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ElementsSumByAttribute was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ElementsSumByAttribute is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ElementsSumByAttribute.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ElementsSumByAttribute.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ElementsSumByAttribute.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ElementsSumByAttribute completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ElementsSumByAttribute.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ElementsSumByAttribute could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ElementsSumByAttribute could not complete the requested XML operation.", exception);
        }
    }
}