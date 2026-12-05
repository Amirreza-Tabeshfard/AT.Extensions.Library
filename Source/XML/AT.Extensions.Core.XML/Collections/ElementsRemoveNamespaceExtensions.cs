using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ElementsRemoveNamespaceExtensions
    {
    public static IEnumerable<string> ElementsRemoveNamespace(this XDocument source)
        {
        return ElementsRemoveNamespacePrivate(source);
    }

    public static IEnumerable<string> ElementsRemoveNamespace(this XElement source)
        {
        return ElementsRemoveNamespacePrivate(source);
    }

    public static IEnumerable<string> ElementsRemoveNamespace(this XNode source)
        {
        return ElementsRemoveNamespacePrivate(source);
    }

    public static IEnumerable<string> ElementsRemoveNamespace(this XContainer source)
        {
        return ElementsRemoveNamespacePrivate(source);
    }

    public static IEnumerable<string> ElementsRemoveNamespace(this XmlDocument source)
        {
        return ElementsRemoveNamespacePrivate(source);
    }

    public static IEnumerable<string> ElementsRemoveNamespace(this XmlElement source)
        {
        return ElementsRemoveNamespacePrivate(source);
    }

    public static IEnumerable<string> ElementsRemoveNamespace(this XmlNode source)
        {
        return ElementsRemoveNamespacePrivate(source);
    }

    public static IEnumerable<string> ElementsRemoveNamespace(this string source)
        {
        return ElementsRemoveNamespacePrivate(source);
    }

    public static IEnumerable<string> ElementsRemoveNamespace(this StringBuilder source)
        {
        return ElementsRemoveNamespacePrivate(source);
    }

    public static IEnumerable<string> ElementsRemoveNamespace(this char[] source)
        {
        return ElementsRemoveNamespacePrivate(source);
    }

    public static IEnumerable<string> ElementsRemoveNamespace(this byte[] source)
        {
        return ElementsRemoveNamespacePrivate(source);
    }

    public static IEnumerable<string> ElementsRemoveNamespace(this Stream source)
        {
        return ElementsRemoveNamespacePrivate(source);
    }

    public static IEnumerable<string> ElementsRemoveNamespace(this MemoryStream source)
        {
        return ElementsRemoveNamespacePrivate(source);
    }

    public static IEnumerable<string> ElementsRemoveNamespace(this TextReader source)
        {
        return ElementsRemoveNamespacePrivate(source);
    }

    public static IEnumerable<string> ElementsRemoveNamespace(this FileInfo source)
        {
        return ElementsRemoveNamespacePrivate(source);
    }

    public static IEnumerable<string> ElementsRemoveNamespace(this Uri source)
        {
        return ElementsRemoveNamespacePrivate(source);
    }

    public static IEnumerable<string> ElementsRemoveNamespace(this HttpResponseMessage source)
        {
        return ElementsRemoveNamespacePrivate(source);
    }

    public static IEnumerable<string> ElementsRemoveNamespace(this HttpContent source)
        {
        return ElementsRemoveNamespacePrivate(source);
    }

    public static IEnumerable<string> ElementsRemoveNamespace(this DirectoryInfo source)
        {
        return ElementsRemoveNamespacePrivate(source);
    }

    public static IEnumerable<string> ElementsRemoveNamespace(this JsonDocument source)
        {
        return ElementsRemoveNamespacePrivate(source);
    }

    public static IEnumerable<string> ElementsRemoveNamespace(this object source)
        {
        return ElementsRemoveNamespacePrivate(source);
    }

    private static IEnumerable<string> ElementsRemoveNamespacePrivate(object? __xmlSource)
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
            return e.Name.LocalName;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ElementsRemoveNamespace was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ElementsRemoveNamespace is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ElementsRemoveNamespace.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ElementsRemoveNamespace.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ElementsRemoveNamespace.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ElementsRemoveNamespace completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ElementsRemoveNamespace.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ElementsRemoveNamespace could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ElementsRemoveNamespace could not complete the requested XML operation.", exception);
        }
    }
}