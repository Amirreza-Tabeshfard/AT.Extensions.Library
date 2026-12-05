using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ElementsHasAttributeExtensions
    {
    public static bool ElementsHasAttribute(this XDocument source)
        {
        return ElementsHasAttributePrivate(source);
    }

    public static bool ElementsHasAttribute(this XElement source)
        {
        return ElementsHasAttributePrivate(source);
    }

    public static bool ElementsHasAttribute(this XNode source)
        {
        return ElementsHasAttributePrivate(source);
    }

    public static bool ElementsHasAttribute(this XContainer source)
        {
        return ElementsHasAttributePrivate(source);
    }

    public static bool ElementsHasAttribute(this XmlDocument source)
        {
        return ElementsHasAttributePrivate(source);
    }

    public static bool ElementsHasAttribute(this XmlElement source)
        {
        return ElementsHasAttributePrivate(source);
    }

    public static bool ElementsHasAttribute(this XmlNode source)
        {
        return ElementsHasAttributePrivate(source);
    }

    public static bool ElementsHasAttribute(this string source)
        {
        return ElementsHasAttributePrivate(source);
    }

    public static bool ElementsHasAttribute(this StringBuilder source)
        {
        return ElementsHasAttributePrivate(source);
    }

    public static bool ElementsHasAttribute(this char[] source)
        {
        return ElementsHasAttributePrivate(source);
    }

    public static bool ElementsHasAttribute(this byte[] source)
        {
        return ElementsHasAttributePrivate(source);
    }

    public static bool ElementsHasAttribute(this Stream source)
        {
        return ElementsHasAttributePrivate(source);
    }

    public static bool ElementsHasAttribute(this MemoryStream source)
        {
        return ElementsHasAttributePrivate(source);
    }

    public static bool ElementsHasAttribute(this TextReader source)
        {
        return ElementsHasAttributePrivate(source);
    }

    public static bool ElementsHasAttribute(this FileInfo source)
        {
        return ElementsHasAttributePrivate(source);
    }

    public static bool ElementsHasAttribute(this Uri source)
        {
        return ElementsHasAttributePrivate(source);
    }

    public static bool ElementsHasAttribute(this HttpResponseMessage source)
        {
        return ElementsHasAttributePrivate(source);
    }

    public static bool ElementsHasAttribute(this HttpContent source)
        {
        return ElementsHasAttributePrivate(source);
    }

    public static bool ElementsHasAttribute(this DirectoryInfo source)
        {
        return ElementsHasAttributePrivate(source);
    }

    public static bool ElementsHasAttribute(this JsonDocument source)
        {
        return ElementsHasAttributePrivate(source);
    }

    public static bool ElementsHasAttribute(this object source)
        {
        return ElementsHasAttributePrivate(source);
    }

    private static bool ElementsHasAttributePrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).Any();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ElementsHasAttribute was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ElementsHasAttribute is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ElementsHasAttribute.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ElementsHasAttribute.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ElementsHasAttribute.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ElementsHasAttribute completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ElementsHasAttribute.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ElementsHasAttribute could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ElementsHasAttribute could not complete the requested XML operation.", exception);
        }
    }
}