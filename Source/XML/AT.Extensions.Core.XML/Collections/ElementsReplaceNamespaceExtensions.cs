using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ElementsReplaceNamespaceExtensions
    {
    public static IEnumerable<string> ElementsReplaceNamespace(this XDocument source)
        {
        return ElementsReplaceNamespacePrivate(source);
    }

    public static IEnumerable<string> ElementsReplaceNamespace(this XElement source)
        {
        return ElementsReplaceNamespacePrivate(source);
    }

    public static IEnumerable<string> ElementsReplaceNamespace(this XNode source)
        {
        return ElementsReplaceNamespacePrivate(source);
    }

    public static IEnumerable<string> ElementsReplaceNamespace(this XContainer source)
        {
        return ElementsReplaceNamespacePrivate(source);
    }

    public static IEnumerable<string> ElementsReplaceNamespace(this XmlDocument source)
        {
        return ElementsReplaceNamespacePrivate(source);
    }

    public static IEnumerable<string> ElementsReplaceNamespace(this XmlElement source)
        {
        return ElementsReplaceNamespacePrivate(source);
    }

    public static IEnumerable<string> ElementsReplaceNamespace(this XmlNode source)
        {
        return ElementsReplaceNamespacePrivate(source);
    }

    public static IEnumerable<string> ElementsReplaceNamespace(this string source)
        {
        return ElementsReplaceNamespacePrivate(source);
    }

    public static IEnumerable<string> ElementsReplaceNamespace(this StringBuilder source)
        {
        return ElementsReplaceNamespacePrivate(source);
    }

    public static IEnumerable<string> ElementsReplaceNamespace(this char[] source)
        {
        return ElementsReplaceNamespacePrivate(source);
    }

    public static IEnumerable<string> ElementsReplaceNamespace(this byte[] source)
        {
        return ElementsReplaceNamespacePrivate(source);
    }

    public static IEnumerable<string> ElementsReplaceNamespace(this Stream source)
        {
        return ElementsReplaceNamespacePrivate(source);
    }

    public static IEnumerable<string> ElementsReplaceNamespace(this MemoryStream source)
        {
        return ElementsReplaceNamespacePrivate(source);
    }

    public static IEnumerable<string> ElementsReplaceNamespace(this TextReader source)
        {
        return ElementsReplaceNamespacePrivate(source);
    }

    public static IEnumerable<string> ElementsReplaceNamespace(this FileInfo source)
        {
        return ElementsReplaceNamespacePrivate(source);
    }

    public static IEnumerable<string> ElementsReplaceNamespace(this Uri source)
        {
        return ElementsReplaceNamespacePrivate(source);
    }

    public static IEnumerable<string> ElementsReplaceNamespace(this HttpResponseMessage source)
        {
        return ElementsReplaceNamespacePrivate(source);
    }

    public static IEnumerable<string> ElementsReplaceNamespace(this HttpContent source)
        {
        return ElementsReplaceNamespacePrivate(source);
    }

    public static IEnumerable<string> ElementsReplaceNamespace(this DirectoryInfo source)
        {
        return ElementsReplaceNamespacePrivate(source);
    }

    public static IEnumerable<string> ElementsReplaceNamespace(this JsonDocument source)
        {
        return ElementsReplaceNamespacePrivate(source);
    }

    public static IEnumerable<string> ElementsReplaceNamespace(this object source)
        {
        return ElementsReplaceNamespacePrivate(source);
    }

    private static IEnumerable<string> ElementsReplaceNamespacePrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ElementsReplaceNamespace was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ElementsReplaceNamespace is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ElementsReplaceNamespace.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ElementsReplaceNamespace.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ElementsReplaceNamespace.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ElementsReplaceNamespace completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ElementsReplaceNamespace.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ElementsReplaceNamespace could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ElementsReplaceNamespace could not complete the requested XML operation.", exception);
        }
    }
}