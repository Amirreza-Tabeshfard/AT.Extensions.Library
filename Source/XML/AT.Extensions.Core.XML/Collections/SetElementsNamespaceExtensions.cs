using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class SetElementsNamespaceExtensions
    {
    public static IEnumerable<string> SetElementsNamespace(this XDocument source)
        {
        return SetElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> SetElementsNamespace(this XElement source)
        {
        return SetElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> SetElementsNamespace(this XNode source)
        {
        return SetElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> SetElementsNamespace(this XContainer source)
        {
        return SetElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> SetElementsNamespace(this XmlDocument source)
        {
        return SetElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> SetElementsNamespace(this XmlElement source)
        {
        return SetElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> SetElementsNamespace(this XmlNode source)
        {
        return SetElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> SetElementsNamespace(this string source)
        {
        return SetElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> SetElementsNamespace(this StringBuilder source)
        {
        return SetElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> SetElementsNamespace(this char[] source)
        {
        return SetElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> SetElementsNamespace(this byte[] source)
        {
        return SetElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> SetElementsNamespace(this Stream source)
        {
        return SetElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> SetElementsNamespace(this MemoryStream source)
        {
        return SetElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> SetElementsNamespace(this TextReader source)
        {
        return SetElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> SetElementsNamespace(this FileInfo source)
        {
        return SetElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> SetElementsNamespace(this Uri source)
        {
        return SetElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> SetElementsNamespace(this HttpResponseMessage source)
        {
        return SetElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> SetElementsNamespace(this HttpContent source)
        {
        return SetElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> SetElementsNamespace(this DirectoryInfo source)
        {
        return SetElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> SetElementsNamespace(this JsonDocument source)
        {
        return SetElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> SetElementsNamespace(this object source)
        {
        return SetElementsNamespacePrivate(source);
    }

    private static IEnumerable<string> SetElementsNamespacePrivate(object? __xmlSource)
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
            return e.Name.NamespaceName;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for SetElementsNamespace was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to SetElementsNamespace is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for SetElementsNamespace.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for SetElementsNamespace.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during SetElementsNamespace.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before SetElementsNamespace completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by SetElementsNamespace.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation SetElementsNamespace could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("SetElementsNamespace could not complete the requested XML operation.", exception);
        }
    }
}