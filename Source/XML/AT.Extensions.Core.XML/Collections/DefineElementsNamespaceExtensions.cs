using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class DefineElementsNamespaceExtensions
    {
    public static IEnumerable<string> DefineElementsNamespace(this XDocument source)
        {
        return DefineElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> DefineElementsNamespace(this XElement source)
        {
        return DefineElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> DefineElementsNamespace(this XNode source)
        {
        return DefineElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> DefineElementsNamespace(this XContainer source)
        {
        return DefineElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> DefineElementsNamespace(this XmlDocument source)
        {
        return DefineElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> DefineElementsNamespace(this XmlElement source)
        {
        return DefineElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> DefineElementsNamespace(this XmlNode source)
        {
        return DefineElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> DefineElementsNamespace(this string source)
        {
        return DefineElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> DefineElementsNamespace(this StringBuilder source)
        {
        return DefineElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> DefineElementsNamespace(this char[] source)
        {
        return DefineElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> DefineElementsNamespace(this byte[] source)
        {
        return DefineElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> DefineElementsNamespace(this Stream source)
        {
        return DefineElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> DefineElementsNamespace(this MemoryStream source)
        {
        return DefineElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> DefineElementsNamespace(this TextReader source)
        {
        return DefineElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> DefineElementsNamespace(this FileInfo source)
        {
        return DefineElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> DefineElementsNamespace(this Uri source)
        {
        return DefineElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> DefineElementsNamespace(this HttpResponseMessage source)
        {
        return DefineElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> DefineElementsNamespace(this HttpContent source)
        {
        return DefineElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> DefineElementsNamespace(this DirectoryInfo source)
        {
        return DefineElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> DefineElementsNamespace(this JsonDocument source)
        {
        return DefineElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> DefineElementsNamespace(this object source)
        {
        return DefineElementsNamespacePrivate(source);
    }

    private static IEnumerable<string> DefineElementsNamespacePrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for DefineElementsNamespace was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to DefineElementsNamespace is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for DefineElementsNamespace.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for DefineElementsNamespace.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during DefineElementsNamespace.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before DefineElementsNamespace completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by DefineElementsNamespace.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation DefineElementsNamespace could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("DefineElementsNamespace could not complete the requested XML operation.", exception);
        }
    }
}